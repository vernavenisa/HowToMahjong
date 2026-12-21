using System;

namespace Mahjong.AI.HongKong
{
    internal sealed class HandDistance
    {
        public const int Impossible = SetCosts.Impossible;

        private const int SetSize = 3;
        private const int PairSize = 2;

        private readonly SuitCosts _suitCosts = new SuitCosts();

        public int Standard(TileCounts counts, int setsNeeded, SetShape shape, int suits, bool allowHonors, int requiredHonors)
        {
            var total = allowHonors ? HonorCosts(counts, shape, requiredHonors) : SetCosts.Nothing();
            for (var suit = 0; suit < TileCounts.SuitCount; suit++)
            {
                if ((suits & (1 << suit)) != 0) total = total.CombinedWith(_suitCosts.Get(counts, suit, shape));
            }

            return Math.Min(total[setsNeeded, 1], Impossible);
        }

        public int FinishedSets(TileCounts counts)
        {
            var total = HonorCosts(counts, SetShape.Any, 0);
            for (var suit = 0; suit < TileCounts.SuitCount; suit++)
            {
                total = total.CombinedWith(_suitCosts.Get(counts, suit, SetShape.Any));
            }

            var sets = SetCosts.MaximumSets;
            while (total[sets, 0] > 0) sets--;
            return sets;
        }

        private static SetCosts HonorCosts(TileCounts counts, SetShape shape, int requiredHonors)
        {
            var total = SetCosts.Nothing();
            for (var honor = 0; honor < TileCounts.HonorCount; honor++)
            {
                var held = counts[TileCounts.FirstHonor + honor];
                var isRequired = (requiredHonors & (1 << honor)) != 0;
                var options = new SetCosts();
                if (!isRequired)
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
