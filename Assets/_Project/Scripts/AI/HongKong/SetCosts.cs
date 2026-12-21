using System;

namespace Mahjong.AI.HongKong
{
    // Fewest missing tiles for each number of sets, with and without a pair.
    internal sealed class SetCosts
    {
        public const int MaximumSets = 4;
        public const int Impossible = 99;

        private const int PairOptions = 2;

        private readonly int[] _costs = new int[(MaximumSets + 1) * PairOptions];

        public int this[int sets, int pairs]
        {
            get => _costs[sets * PairOptions + pairs];
            private set => _costs[sets * PairOptions + pairs] = value;
        }

        public SetCosts()
        {
            Array.Fill(_costs, Impossible);
        }

        public static SetCosts Nothing { get; } = CreateNothing();

        public void Lower(int sets, int pairs, int cost)
        {
            if (cost < this[sets, pairs]) this[sets, pairs] = cost;
        }

        public int CombinedCost(SetCosts other, int sets)
        {
            var lowest = Impossible;
            for (var own = 0; own <= sets; own++)
            {
                lowest = Math.Min(lowest, Math.Min(this[own, 1] + other[sets - own, 0], this[own, 0] + other[sets - own, 1]));
            }

            return lowest;
        }

        public SetCosts CombinedWith(SetCosts other)
        {
            var combined = new SetCosts();
            for (var sets = 0; sets <= MaximumSets; sets++)
            {
                for (var pairs = 0; pairs < PairOptions; pairs++)
                {
                    var cost = this[sets, pairs];
                    if (cost < Impossible) combined.AddOnTop(other, sets, pairs, cost);
                }
            }

            return combined;
        }

        private static SetCosts CreateNothing()
        {
            var costs = new SetCosts();
            costs[0, 0] = 0;
            return costs;
        }

        private void AddOnTop(SetCosts other, int sets, int pairs, int cost)
        {
            for (var otherSets = 0; sets + otherSets <= MaximumSets; otherSets++)
            {
                for (var otherPairs = 0; pairs + otherPairs < PairOptions; otherPairs++)
                {
                    Lower(sets + otherSets, pairs + otherPairs, cost + other[otherSets, otherPairs]);
                }
            }
        }
    }
}
