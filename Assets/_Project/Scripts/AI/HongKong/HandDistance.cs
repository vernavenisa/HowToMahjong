using System;

namespace Mahjong.AI.HongKong
{
    // Obtainable tiles are the copies held plus those that could still turn up.
    internal sealed class HandDistance
    {
        public const int Impossible = SetCosts.Impossible;

        private const int SetSize = 3;
        private const int PairSize = 2;
        private const int HonorGroup = TileCounts.SuitCount;
        private const int GroupCount = TileCounts.SuitCount + 1;

        private readonly SuitCosts _suitCosts = new SuitCosts();
        private readonly CostCache _honorCosts = new CostCache();

        public int TilesAway(TileCounts counts, TileCounts obtainable, int setsNeeded, HandPlan plan, bool needsPair = true)
        {
            var total = SetCosts.Nothing;
            for (var group = 0; group < GroupCount; group++)
            {
                if (Allows(plan, group)) total = total.CombinedWith(CostsOf(counts, obtainable, group, plan.Shape, plan.RequiredHonors));
            }

            return Math.Min(total[setsNeeded, needsPair ? 1 : 0], Impossible);
        }

        public bool[] FindImprovements(TileCounts counts, TileCounts obtainable, int setsNeeded, HandPlan plan, int tilesAway)
        {
            var improves = new bool[TileCounts.KindCount];
            for (var group = 0; group < GroupCount; group++)
            {
                if (!Allows(plan, group)) continue;

                var others = CombineOthers(counts, obtainable, group, plan);
                var first = group * TileCounts.RanksPerSuit;
                var size = group == HonorGroup ? TileCounts.HonorCount : TileCounts.RanksPerSuit;
                for (var index = first; index < first + size; index++)
                {
                    if (counts[index] >= obtainable[index]) continue;

                    counts.Add(index);
                    var costs = CostsOf(counts, obtainable, group, plan.Shape, plan.RequiredHonors);
                    improves[index] = others.CombinedCost(costs, setsNeeded) < tilesAway;
                    counts.Remove(index);
                }
            }

            return improves;
        }

        public int FinishedSets(TileCounts counts)
        {
            var total = SetCosts.Nothing;
            for (var group = 0; group < GroupCount; group++)
            {
                total = total.CombinedWith(CostsOf(counts, counts, group, SetShape.Any, 0));
            }

            var sets = SetCosts.MaximumSets;
            while (total[sets, 0] > 0) sets--;
            return sets;
        }

        private SetCosts CombineOthers(TileCounts counts, TileCounts obtainable, int excluded, HandPlan plan)
        {
            var others = SetCosts.Nothing;
            for (var group = 0; group < GroupCount; group++)
            {
                if (group == excluded || !Allows(plan, group)) continue;
                others = others.CombinedWith(CostsOf(counts, obtainable, group, plan.Shape, plan.RequiredHonors));
            }

            return others;
        }

        private static bool Allows(HandPlan plan, int group) =>
            group == HonorGroup ? plan.AllowsHonors : (plan.Suits & 1 << group) != 0;

        private SetCosts CostsOf(TileCounts counts, TileCounts obtainable, int group, SetShape shape, int requiredHonors)
        {
            if (group != HonorGroup) return _suitCosts.Get(counts, obtainable, group, shape);

            var allowsGroups = shape.HasFlag(SetShape.Groups);
            var prefix = (requiredHonors << 1) + (allowsGroups ? 1 : 0);
            var key = CostCache.KeyFor(counts, obtainable, TileCounts.FirstHonor, TileCounts.HonorCount, prefix);
            return _honorCosts.GetOrAdd(key, () => CalculateHonors(counts, obtainable, allowsGroups, requiredHonors));
        }

        private static SetCosts CalculateHonors(TileCounts counts, TileCounts obtainable, bool allowsGroups, int requiredHonors)
        {
            var total = SetCosts.Nothing;
            for (var honor = 0; honor < TileCounts.HonorCount; honor++)
            {
                var held = counts[TileCounts.FirstHonor + honor];
                var limit = obtainable[TileCounts.FirstHonor + honor];
                var options = new SetCosts();
                if ((requiredHonors & 1 << honor) == 0)
                {
                    options.Lower(0, 0, 0);
                    if (limit >= PairSize) options.Lower(0, 1, Math.Max(0, PairSize - held));
                }

                if (allowsGroups && limit >= SetSize) options.Lower(1, 0, Math.Max(0, SetSize - held));
                total = total.CombinedWith(options);
            }

            return total;
        }
    }
}
