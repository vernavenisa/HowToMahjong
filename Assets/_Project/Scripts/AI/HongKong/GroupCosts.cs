using System;
using System.Collections.Generic;

namespace Mahjong.AI.HongKong
{
    // Tiles needed to finish matching sets, and perhaps a pair, from a few kinds of tile.
    internal static class GroupCosts
    {
        private const int PairSize = 2;

        public static int TilesNeeded(
            IEnumerable<int> kinds, TileCounts hand, TileCounts obtainable, int sets, bool needsPair, int setSize)
        {
            if (sets < 0) return HandDistance.Impossible;

            var best = new int[sets + 1, 2];
            for (var made = 0; made <= sets; made++)
            {
                for (var pairs = 0; pairs < 2; pairs++) best[made, pairs] = made + pairs == 0 ? 0 : HandDistance.Impossible;
            }

            foreach (var kind in kinds)
            {
                for (var made = sets; made >= 0; made--)
                {
                    for (var pairs = 1; pairs >= 0; pairs--)
                    {
                        if (made > 0 && obtainable[kind] >= setSize) Improve(ref best[made, pairs], best[made - 1, pairs] + Missing(setSize, hand[kind]));
                        if (pairs > 0 && obtainable[kind] >= PairSize) Improve(ref best[made, pairs], best[made, 0] + Missing(PairSize, hand[kind]));
                    }
                }
            }

            return Math.Min(best[sets, needsPair ? 1 : 0], HandDistance.Impossible);
        }

        private static void Improve(ref int best, int cost) => best = Math.Min(best, cost);

        private static int Missing(int wanted, int held) => Math.Max(0, wanted - held);
    }
}
