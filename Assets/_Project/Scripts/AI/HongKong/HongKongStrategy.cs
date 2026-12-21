using System;
using System.Collections.Generic;
using System.Linq;
using Mahjong.Model;
using Mahjong.Model.HongKong;

namespace Mahjong.AI.HongKong
{
    public sealed class HongKongStrategy : IHandStrategy
    {
        private const double WinScore = 1_000_000;
        private const double UnworkablePlanWeight = 0.05;
        private const double ClaimTieBreak = 0.0001;
        private const double Percent = 100;
        private const int LowestReportedRisk = 1;
        private const int KongSize = 4;
        private const int PungSize = 3;

        private readonly HongKongOptions _options;
        private readonly HandAnalyzer _analyzer;

        public HongKongStrategy(HongKongOptions options)
        {
            _options = options;
            _analyzer = new HandAnalyzer(options);
        }

        private double TypicalPoints => Math.Max(1, _analyzer.PointsFor(_options.MinimumFaan));

        public IReadOnlyList<ScoredAction> Rank(
            SeatView view, IReadOnlyList<PlayerAction> legalActions, AiProfile profile, HandMemory memory)
        {
            var position = new Position(view, profile, memory, IsLastRoundLeader(view));
            var discards = new Dictionary<TileKind, Judgement>();
            return legalActions.Select(action => Score(action, position, discards))
                .OrderByDescending(scored => scored.Score)
                .ThenBy(scored => scored.BreaksFinishedSet)
                .ThenBy(scored => scored.TilesAway)
                .ThenBy(scored => scored.Risk)
                .ToArray();
        }

        private bool IsLastRoundLeader(SeatView view) =>
            (int)view.RoundWind == _options.Rounds
            && view.Players.Where((_, seat) => seat != view.Seat).All(player => player.Score < view.Players[view.Seat].Score);

        private ScoredAction Score(PlayerAction action, Position position, Dictionary<TileKind, Judgement> discards)
        {
            switch (action)
            {
                case DeclareWinAction _:
                    return new ScoredAction(action, WinScore, new[] { new Reason(ReasonIds.Win) });
                case DiscardAction discard:
                    if (!discards.TryGetValue(discard.Tile.Kind, out var judgement))
                    {
                        judgement = JudgeDiscard(position.Hand, TileCounts.IndexOf(discard.Tile.Kind), position.Situation, position);
                        discards.Add(discard.Tile.Kind, judgement);
                    }

                    return judgement.For(action);
                case ClaimMeldAction claim:
                    return JudgeClaim(claim, position).For(action, -ClaimTieBreak);
                case DeclareKongAction kong:
                    return JudgeKong(kong, position).For(action);
                case PassAction _:
                    var waiting = JudgeWaiting(position.Hand, position.Situation, position);
                    return new ScoredAction(action, waiting.Score / position.Profile.ClaimEagerness, waiting.Reasons, waiting.PlanKey);
                default:
                    return new ScoredAction(action, 0);
            }
        }

        private Judgement JudgeClaim(ClaimMeldAction claim, Position position)
        {
            var tiles = claim.FromHand.Append(position.View.Offered.Value).ToArray();
            var hand = position.Hand.Clone();
            foreach (var tile in claim.FromHand) hand.Remove(TileCounts.IndexOf(tile.Kind));

            var kind = tiles.Select(tile => tile.Kind).OrderBy(tile => tile.Rank).First();
            var situation = position.Situation.WithMeld(new Meld(claim.Type, kind, tiles, true, position.View.OfferedBy));
            if (tiles.Length == KongSize) return JudgeWaiting(hand, situation, position);

            return Enumerable.Range(0, TileCounts.KindCount)
                .Where(index => hand[index] > 0)
                .Select(index => JudgeDiscard(hand, index, situation, position))
                .OrderByDescending(judgement => judgement.Score)
                .First();
        }

        private Judgement JudgeKong(DeclareKongAction action, Position position)
        {
            var hand = position.Hand.Clone();
            var index = TileCounts.IndexOf(action.Kind);
            var tiles = position.View.Hand.Where(tile => tile.Kind == action.Kind).ToArray();
            hand.Remove(index, tiles.Length);

            var isAddedToPung = tiles.Length < KongSize && position.Situation.Melds.Any(meld => meld.Kind == action.Kind && meld.Size == PungSize);
            var situation = isAddedToPung
                ? position.Situation
                : position.Situation.WithMeld(new Meld(MeldType.Group, action.Kind, tiles, false, null));
            var waiting = JudgeWaiting(hand, situation, position);
            return isAddedToPung ? WithRisk(waiting, action.Kind, false, position) : waiting;
        }

        private Judgement JudgeDiscard(TileCounts hand, int index, HandSituation situation, Position position)
        {
            var setsBefore = _analyzer.FinishedSets(hand);
            hand.Remove(index);
            var waiting = JudgeWaiting(hand, situation, position);
            var breaksSet = _analyzer.FinishedSets(hand) < setsBefore;
            hand.Add(index);

            return WithRisk(waiting, TileCounts.KindAt(index), breaksSet, position);
        }

        private Judgement WithRisk(Judgement waiting, TileKind kind, bool breaksSet, Position position)
        {
            var risk = position.Danger.Risk(kind);
            var cost = position.Danger.NoticedRisk(kind) * position.RiskWeight * TypicalPoints;
            var percent = Math.Max(LowestReportedRisk, (int)Math.Round(risk * Percent));
            var reasons = waiting.Reasons.Append(new Reason(ReasonIds.RiskPercent, percent)).ToArray();
            return new Judgement(waiting.Score - cost, reasons, waiting.PlanKey, breaksSet, waiting.TilesAway, risk);
        }

        private Judgement JudgeWaiting(TileCounts hand, HandSituation situation, Position position)
        {
            var weight = 1.0;
            var estimates = _analyzer.Estimate(hand, situation);
            if (estimates.Count == 0 && situation.RespectsMinimum)
            {
                weight = UnworkablePlanWeight;
                estimates = _analyzer.Estimate(hand, situation.IgnoringMinimum());
            }

            if (estimates.Count == 0) return new Judgement(0, Array.Empty<Reason>(), null, false, HandDistance.Impossible);

            var best = estimates
                .Select(estimate => (Estimate: estimate, Score: weight * Utility(estimate, position)))
                .OrderByDescending(option => option.Score)
                .ThenBy(option => option.Estimate.TilesAway)
                .First();
            var reasons = new[]
            {
                new Reason(ReasonIds.Plan, best.Estimate.Faan, best.Estimate.Plan.Id),
                new Reason(ReasonIds.TilesAway, best.Estimate.TilesAway),
                new Reason(ReasonIds.HelpfulTiles, best.Estimate.HelpfulTiles.Sum(tile => tile.Copies))
            };
            return new Judgement(best.Score, reasons, best.Estimate.Plan.Key, false, best.Estimate.TilesAway);
        }

        private double Utility(PlanEstimate estimate, Position position)
        {
            var points = TypicalPoints * Math.Pow(_analyzer.PointsFor(estimate.Faan) / TypicalPoints, position.Profile.ValueWeight);
            var loyalty = estimate.Plan.Key == position.Memory.CommittedPlan ? 1 + position.Profile.PlanLoyalty : 1;
            return estimate.WinChance * points * loyalty;
        }

        private sealed class Judgement
        {
            private readonly bool _breaksFinishedSet;
            private readonly double _risk;

            public double Score { get; }
            public IReadOnlyList<Reason> Reasons { get; }
            public string PlanKey { get; }
            public int TilesAway { get; }

            public Judgement(
                double score, IReadOnlyList<Reason> reasons, string planKey, bool breaksFinishedSet, int tilesAway, double risk = 0)
            {
                Score = score;
                Reasons = reasons;
                PlanKey = planKey;
                _breaksFinishedSet = breaksFinishedSet;
                TilesAway = tilesAway;
                _risk = risk;
            }

            public ScoredAction For(PlayerAction action, double adjustment = 0) =>
                new ScoredAction(action, Score + adjustment, Reasons, PlanKey, _breaksFinishedSet, TilesAway, _risk);
        }

        private sealed class Position
        {
            public SeatView View { get; }
            public AiProfile Profile { get; }
            public HandMemory Memory { get; }
            public TileCounts Hand { get; }
            public HandSituation Situation { get; }
            public DangerEstimator Danger { get; }
            public double RiskWeight { get; }

            public Position(SeatView view, AiProfile profile, HandMemory memory, bool isProtectingLead)
            {
                View = view;
                Profile = profile;
                Memory = memory;
                Hand = TileCounts.From(view.Hand.Select(tile => tile.Kind));

                var self = view.Players[view.Seat];
                var visible = CountVisible(view, profile.CountsVisibleTiles);
                Situation = new HandSituation(
                    self.Melds, self.Bonus.Select(tile => tile.Kind).ToArray(), self.SeatWind, view.RoundWind, visible,
                    view.WallRemaining, memory.RespectsMinimum);
                Danger = new DangerEstimator(view, visible, profile.DefenceThreshold);
                RiskWeight = profile.DefenceWeight * (isProtectingLead ? 1 + profile.ScoreCaution : 1);
            }

            private static TileCounts CountVisible(SeatView view, bool countsEveryone)
            {
                var players = countsEveryone ? view.Players : new[] { view.Players[view.Seat] };
                var tiles = view.Hand.Concat(players.SelectMany(player => player.Melds).SelectMany(meld => meld.Tiles));
                if (countsEveryone) tiles = tiles.Concat(players.SelectMany(player => player.Discards));
                return TileCounts.From(tiles.Select(tile => tile.Kind));
            }
        }
    }
}
