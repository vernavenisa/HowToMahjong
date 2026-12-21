using System;
using System.Collections.Generic;
using System.Linq;

namespace Mahjong.Model.HongKong
{
    public sealed class HongKongHandEvaluator : IHandEvaluator
    {
        internal const int SetsPerHand = 4;
        internal const int SetSize = 3;
        internal const int PairSize = 2;
        internal const int KongSize = 4;

        private const int PairsInSevenPairs = 7;
        private const int OrphanKinds = 13;
        private const int CompleteHandSize = SetsPerHand * SetSize + PairSize;

        private readonly bool _allowSevenPairs;

        public HongKongHandEvaluator(bool allowSevenPairs)
        {
            _allowSevenPairs = allowSevenPairs;
        }

        public IReadOnlyList<HandReading> GetReadings(IReadOnlyList<TileKind> concealed, IReadOnlyList<Meld> melds)
        {
            var readings = new List<HandReading>();
            if (concealed.Count != CompleteHandSize - melds.Count * SetSize) return readings;

            var kinds = concealed.Concat(melds.SelectMany(meld => meld.Tiles).Select(tile => tile.Kind)).ToArray();
            var counts = concealed.GroupBy(kind => kind).ToDictionary(group => group.Key, group => group.Count());

            AddStandardReadings(readings, counts, melds, kinds);

            if (_allowSevenPairs && counts.Count == PairsInSevenPairs && counts.Values.All(count => count == PairSize))
            {
                readings.Add(new HandReading(HandForm.SevenPairs, Array.Empty<ReadingSet>(), null, kinds));
            }

            if (counts.Count == OrphanKinds && counts.Keys.All(kind => kind.IsTerminal || kind.IsHonor))
            {
                readings.Add(new HandReading(HandForm.ThirteenOrphans, Array.Empty<ReadingSet>(), null, kinds));
            }

            return readings;
        }

        private static void AddStandardReadings(
            List<HandReading> readings, Dictionary<TileKind, int> counts, IReadOnlyList<Meld> melds, IReadOnlyList<TileKind> kinds)
        {
            var sets = melds.Select(meld => new ReadingSet(meld.Type, meld.Kind, meld.Tiles.Count, meld.IsExposed)).ToList();

            foreach (var pair in counts.Where(entry => entry.Value >= PairSize).Select(entry => entry.Key).ToArray())
            {
                counts[pair] -= PairSize;
                FindSets(counts, sets, () => readings.Add(new HandReading(HandForm.Standard, sets, pair, kinds)));
                counts[pair] += PairSize;
            }
        }

        private static void FindSets(Dictionary<TileKind, int> counts, List<ReadingSet> sets, Action onComplete)
        {
            var remaining = counts.Where(entry => entry.Value > 0).Select(entry => entry.Key).ToArray();
            if (remaining.Length == 0)
            {
                onComplete();
                return;
            }

            var lowest = remaining.OrderBy(kind => kind.Category).ThenBy(kind => kind.Rank).First();
            TryGroup(counts, sets, onComplete, lowest);
            TrySequence(counts, sets, onComplete, lowest);
        }

        private static void TryGroup(Dictionary<TileKind, int> counts, List<ReadingSet> sets, Action onComplete, TileKind kind)
        {
            if (counts[kind] < SetSize) return;

            counts[kind] -= SetSize;
            Continue(counts, sets, onComplete, new ReadingSet(MeldType.Group, kind, SetSize, false));
            counts[kind] += SetSize;
        }

        private static void TrySequence(Dictionary<TileKind, int> counts, List<ReadingSet> sets, Action onComplete, TileKind lowest)
        {
            if (!lowest.IsSuited) return;

            var sequence = Enumerable.Range(lowest.Rank, SetSize).Select(rank => new TileKind(lowest.Category, rank)).ToArray();
            if (sequence.Any(kind => !counts.TryGetValue(kind, out var count) || count == 0)) return;

            foreach (var kind in sequence) counts[kind]--;
            Continue(counts, sets, onComplete, new ReadingSet(MeldType.Sequence, lowest, SetSize, false));
            foreach (var kind in sequence) counts[kind]++;
        }

        private static void Continue(Dictionary<TileKind, int> counts, List<ReadingSet> sets, Action onComplete, ReadingSet set)
        {
            sets.Add(set);
            FindSets(counts, sets, onComplete);
            sets.RemoveAt(sets.Count - 1);
        }
    }
}
