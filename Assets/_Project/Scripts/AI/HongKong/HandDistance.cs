using System;
using System.Collections.Generic;

namespace Mahjong.AI.HongKong
{
    internal sealed class HandDistance
    {
        public const int Impossible = SetCosts.Impossible;

        private const int SetSize = 3;
        private const int PairSize = 2;
        private const int HonorGroup = TileCounts.SuitCount;
        private const int GroupCount = TileCounts.SuitCount + 1;
        private const int CountBase = TileCounts.CopiesPerKind + 1;

        private readonly SuitCosts _suitCosts = new SuitCosts();
        private readonly Dictionary<int, SetCosts> _honorCache = new Dictionary<int, SetCosts>();

        public int Standard(TileCounts counts, int setsNeeded, SetShape shape, int suits, bool allowHonors, int requiredHonors)
        {
            var total = SetCosts.Nothing;
            for (var group = 0; group < GroupCount; group++)
            {
                if (Allows(group, suits, allowHonors)) total = total.CombinedWith(CostsOf(counts, group, shape, requiredHonors));
            }

            return Math.Min(total[setsNeeded, 1], Impossible);
        }

        public bool[] FindImprovements(
            TileCounts counts, int setsNeeded, SetShape shape, int suits, bool allowHonors, int requiredHonors, int tilesAway)
        {
            var improves = new bool[TileCounts.KindCount];
            for (var group = 0; group < GroupCount; group++)
            {
                if (!Allows(group, suits, allowHonors)) continue;

                var others = SetCosts.Nothing;
                for (var other = 0; other < GroupCount; other++)
                {
                    if (other != group && Allows(other, suits, allowHonors))
                    {
                        others = others.CombinedWith(CostsOf(counts, other, shape, requiredHonors));
                    }
                }

                var first = group * TileCounts.RanksPerSuit;
                var size = group == HonorGroup ? TileCounts.HonorCount : TileCounts.RanksPerSuit;
                for (var index = first; index < first + size; index++)
                {
                    if (counts[index] >= TileCounts.CopiesPerKind) continue;

                    counts.Add(index);
                    improves[index] = others.CombinedCost(CostsOf(counts, group, shape, requiredHonors), setsNeeded) < tilesAway;
                    counts.Remove(index);
                }
            }

            return improves;
        }

        public int FinishedSets(TileCounts counts)
        {
            var total = SetCosts.Nothing;
            for (var group = 0; group < GroupCount; group++) total = total.CombinedWith(CostsOf(counts, group, SetShape.Any, 0));

            var sets = SetCosts.MaximumSets;
            while (total[sets, 0] > 0) sets--;
            return sets;
        }

        private static bool Allows(int group, int suits, bool allowHonors) =>
            group == HonorGroup ? allowHonors : (suits & 1 << group) != 0;

        private SetCosts CostsOf(TileCounts counts, int group, SetShape shape, int requiredHonors) =>
            group == HonorGroup ? HonorCosts(counts, shape, requiredHonors) : _suitCosts.Get(counts, group, shape);

        private SetCosts HonorCosts(TileCounts counts, SetShape shape, int requiredHonors)
        {
            var key = (requiredHonors << 1) + (shape.HasFlag(SetShape.Groups) ? 1 : 0);
            for (var honor = 0; honor < TileCounts.HonorCount; honor++) key = key * CountBase + counts[TileCounts.FirstHonor + honor];

            if (!_honorCache.TryGetValue(key, out var costs))
            {
                costs = CalculateHonors(counts, shape, requiredHonors);
                _honorCache.Add(key, costs);
            }

            return costs;
        }

        private static SetCosts CalculateHonors(TileCounts counts, SetShape shape, int requiredHonors)
        {
            var total = SetCosts.Nothing;
            for (var honor = 0; honor < TileCounts.HonorCount; honor++)
            {
                var held = counts[TileCounts.FirstHonor + honor];
                var options = new SetCosts();
                if ((requiredHonors & 1 << honor) == 0)
                {
                    options.Lower(0, 0, 0);
                    options.Lower(0, 1, Math.Max(0, PairSize - held));
                }

                if (shape.HasFlag(SetShape.Groups)) options.Lower(1, 0, Math.Max(0, SetSize - held));
                total = total.CombinedWith(options);
            }

            return total;
        }
    }
}
