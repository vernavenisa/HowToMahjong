using System;
using System.Collections.Generic;
using System.Linq;
using Mahjong.Model;
using Mahjong.Model.HongKong;

namespace Mahjong.AI.HongKong
{
    internal sealed class HongKongPlans
    {
        private const int AllSequencesFaan = 1;
        private const int AllTripletsFaan = 3;
        private const int MixedOneSuitFaan = 3;
        private const int AllOneSuitFaan = 7;
        private const int SevenPairsFaan = 4;
        private const int ConcealedFaan = 1;
        private const int NoBonusFaan = 1;
        private const int OwnBonusFaan = 1;
        private const int FullBonusFaan = 2;
        private const int BonusPerCategory = 4;
        private const int DragonKinds = 3;
        private const int GreatDragonsExtraFaan = 5;
        private const int PairSize = 2;

        private static readonly SetShape[] Shapes = { SetShape.Any, SetShape.Sequences, SetShape.Groups };

        private readonly HongKongOptions _options;

        public HongKongPlans(HongKongOptions options)
        {
            _options = options;
        }

        public IEnumerable<HandPlan> For(TileCounts hand, HandSituation situation)
        {
            var melds = situation.Melds;
            var isConcealed = melds.All(meld => !meld.IsExposed);
            var sharedFaan = BonusFaan(situation) + (isConcealed ? ConcealedFaan : 0);
            var meldKinds = melds.Select(meld => meld.Kind.Value).ToArray();
            var hasHonorMeld = meldKinds.Any(kind => kind.IsHonor);
            var meldSuits = meldKinds.Where(kind => kind.IsSuited).Aggregate(0, (suits, kind) => suits | 1 << (int)kind.Category);
            var honorSets = HonorChoices(hand, situation).ToArray();

            foreach (var shape in Shapes.Where(shape => melds.All(meld => Fits(meld, shape))))
            {
                foreach (var honors in shape == SetShape.Sequences ? new[] { 0 } : honorSets)
                {
                    var faan = sharedFaan + ShapeFaan(shape) + HonorFaan(honors, meldKinds, situation);
                    yield return Standard(ShapeId(shape), shape, TileCounts.AllSuits, true, honors, faan);

                    for (var suit = 0; suit < TileCounts.SuitCount; suit++)
                    {
                        var suits = 1 << suit;
                        if ((meldSuits & ~suits) != 0) continue;

                        yield return Standard(HongKongPatterns.MixedOneSuit, shape, suits, true, honors, faan + MixedOneSuitFaan);
                        if (!hasHonorMeld && honors == 0)
                        {
                            yield return Standard(HongKongPatterns.AllOneSuit, shape, suits, false, 0, faan + AllOneSuitFaan);
                        }
                    }
                }
            }

            if (melds.Count > 0) yield break;

            yield return Special(HongKongPatterns.ThirteenOrphans, HandForm.ThirteenOrphans, _options.LimitFaan);
            if (_options.AllowSevenPairs)
            {
                yield return Special(HongKongPatterns.SevenPairs, HandForm.SevenPairs, SevenPairsFaan + BonusFaan(situation));
            }
        }

        private static HandPlan Standard(string id, SetShape shape, int suits, bool allowsHonors, int honors, int faan) =>
            new HandPlan(id, HandForm.Standard, shape, suits, allowsHonors, honors, faan);

        private static HandPlan Special(string id, HandForm form, int faan) =>
            new HandPlan(id, form, SetShape.Any, TileCounts.AllSuits, true, 0, faan);

        private static bool Fits(Meld meld, SetShape shape) =>
            shape.HasFlag(meld.Type == MeldType.Sequence ? SetShape.Sequences : SetShape.Groups);

        private static int ShapeFaan(SetShape shape)
        {
            if (shape == SetShape.Sequences) return AllSequencesFaan;
            return shape == SetShape.Groups ? AllTripletsFaan : 0;
        }

        private static string ShapeId(SetShape shape)
        {
            if (shape == SetShape.Sequences) return HongKongPatterns.AllSequences;
            return shape == SetShape.Groups ? HongKongPatterns.AllTriplets : HandPlan.AnyHand;
        }

        private static IEnumerable<int> HonorChoices(TileCounts hand, HandSituation situation)
        {
            var choices = new List<int> { 0 };
            for (var honor = 0; honor < TileCounts.HonorCount; honor++)
            {
                var index = TileCounts.FirstHonor + honor;
                if (hand[index] < PairSize || SetFaan(TileCounts.KindAt(index), situation) == 0) continue;
                choices.AddRange(choices.Select(choice => choice | 1 << honor).ToArray());
            }

            var openSets = HandAnalyzer.SetsPerHand - situation.Melds.Count;
            return choices.Where(choice => CountBits(choice) <= openSets);
        }

        private static int HonorFaan(int honors, IReadOnlyList<TileKind> meldKinds, HandSituation situation)
        {
            var kinds = Enumerable.Range(0, TileCounts.HonorCount)
                .Where(honor => (honors & 1 << honor) != 0)
                .Select(honor => TileCounts.KindAt(TileCounts.FirstHonor + honor))
                .Concat(meldKinds.Where(kind => kind.IsHonor))
                .ToArray();

            var hasAllDragons = kinds.Count(kind => kind.Category == TileCategory.Dragon) == DragonKinds;
            return kinds.Sum(kind => SetFaan(kind, situation)) + (hasAllDragons ? GreatDragonsExtraFaan : 0);
        }

        private static int SetFaan(TileKind kind, HandSituation situation)
        {
            if (kind.Category == TileCategory.Dragon) return 1;
            return (kind.Rank == (int)situation.SeatWind ? 1 : 0) + (kind.Rank == (int)situation.RoundWind ? 1 : 0);
        }

        private int BonusFaan(HandSituation situation)
        {
            if (!_options.UseBonusTiles) return 0;
            if (situation.Bonus.Count == 0) return NoBonusFaan;
            return CategoryFaan(TileCategory.Flower, situation) + CategoryFaan(TileCategory.Season, situation);
        }

        private static int CategoryFaan(TileCategory category, HandSituation situation)
        {
            if (situation.Bonus.Count(kind => kind.Category == category) == BonusPerCategory) return FullBonusFaan;
            return situation.Bonus.Contains(new TileKind(category, (int)situation.SeatWind)) ? OwnBonusFaan : 0;
        }

        private static int CountBits(int value)
        {
            var bits = 0;
            for (; value != 0; value &= value - 1) bits++;
            return bits;
        }
    }
}
