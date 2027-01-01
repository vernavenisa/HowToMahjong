using System;
using System.Collections.Generic;
using System.Linq;
using Mahjong.Model;
using Mahjong.Model.HongKong;

namespace Mahjong.AI.HongKong
{
    public sealed class HandAnalyzer
    {
        internal const int SetsPerHand = 4;

        private const int SelfDrawFaan = 1;
        private const int PlansToDetail = 6;

        private readonly HongKongOptions _options;
        private readonly HongKongPlans _plans;
        private readonly HandDistance _distance = new HandDistance();

        public HandAnalyzer(HongKongOptions options)
        {
            _options = options;
            _plans = new HongKongPlans(options);
        }

        public int PointsFor(int faan) => _options.PointsByFaan[Math.Min(faan, _options.LimitFaan)];

        public int FinishedSets(TileCounts hand) => _distance.FinishedSets(hand);

        // The hand is waiting for a tile, so it holds one fewer than a complete hand.
        public IReadOnlyList<PlanEstimate> Estimate(TileCounts hand, HandSituation situation)
        {
            var obtainable = situation.ObtainableWith(hand);
            return _plans.For(hand, situation)
                .Select(plan => Outline(plan, hand, obtainable, situation))
                .Where(outline => outline != null)
                .OrderByDescending(Value)
                .ThenBy(outline => outline.TilesAway)
                .Take(PlansToDetail)
                .Select(outline => Detail(outline, hand, obtainable, situation))
                .OrderByDescending(Value)
                .ThenBy(estimate => estimate.TilesAway)
                .ToArray();
        }

        private double Value(PlanEstimate estimate) => estimate.WinChance * PointsFor(estimate.Faan);

        private PlanEstimate Outline(HandPlan plan, TileCounts hand, TileCounts obtainable, HandSituation situation)
        {
            var needsSelfDraw = situation.RespectsMinimum && plan.Faan < _options.MinimumFaan;
            var faan = plan.Faan + (needsSelfDraw ? SelfDrawFaan : 0);
            if (situation.RespectsMinimum && faan < _options.MinimumFaan) return null;

            var tilesAway = TilesAway(plan, hand, obtainable, situation);
            if (tilesAway >= HandDistance.Impossible) return null;

            var width = WinChanceModel.TypicalWidth(Math.Max(1, tilesAway));
            var chance = WinChanceModel.Estimate(tilesAway, width, situation.UnseenTiles, situation.WallRemaining, needsSelfDraw);
            return new PlanEstimate(plan, tilesAway, faan, needsSelfDraw, Array.Empty<HelpfulTile>(), chance);
        }

        private PlanEstimate Detail(PlanEstimate outline, TileCounts hand, TileCounts obtainable, HandSituation situation)
        {
            var helpful = FindHelpfulTiles(outline, hand, obtainable, situation);
            var chance = WinChanceModel.Estimate(
                outline.TilesAway, helpful.Sum(tile => tile.Copies), situation.UnseenTiles, situation.WallRemaining, outline.NeedsSelfDraw);
            return new PlanEstimate(outline.Plan, outline.TilesAway, outline.Faan, outline.NeedsSelfDraw, helpful, chance);
        }

        private IReadOnlyList<HelpfulTile> FindHelpfulTiles(
            PlanEstimate outline, TileCounts hand, TileCounts obtainable, HandSituation situation)
        {
            var improves = FindImprovements(outline, hand, obtainable, situation);
            var helpful = new List<HelpfulTile>();
            for (var index = 0; index < TileCounts.KindCount; index++)
            {
                var copies = situation.CopiesLeft(index);
                if (improves[index] && copies > 0) helpful.Add(new HelpfulTile(TileCounts.KindAt(index), copies));
            }

            return helpful;
        }

        private bool[] FindImprovements(PlanEstimate outline, TileCounts hand, TileCounts obtainable, HandSituation situation)
        {
            var plan = outline.Plan;
            if (plan.Form == HandForm.Standard)
            {
                return _distance.FindImprovements(hand, obtainable, SetsPerHand - situation.Melds.Count, plan, outline.TilesAway);
            }

            var improves = new bool[TileCounts.KindCount];
            for (var index = 0; index < improves.Length; index++)
            {
                hand.Add(index);
                improves[index] = TilesAway(plan, hand, obtainable, situation) < outline.TilesAway;
                hand.Remove(index);
            }

            return improves;
        }

        private int TilesAway(HandPlan plan, TileCounts hand, TileCounts obtainable, HandSituation situation)
        {
            switch (plan.Form)
            {
                case HandForm.SevenPairs: return SpecialHands.PairsAway(hand, obtainable);
                case HandForm.ThirteenOrphans: return SpecialHands.OrphansAway(hand, obtainable);
                default: return _distance.TilesAway(hand, obtainable, SetsPerHand - situation.Melds.Count, plan);
            }
        }
    }
}
