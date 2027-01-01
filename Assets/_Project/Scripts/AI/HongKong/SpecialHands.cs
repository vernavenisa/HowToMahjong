using System;

namespace Mahjong.AI.HongKong
{
    // Tiles needed for the hands that are not four sets and a pair.
    internal static class SpecialHands
    {
        private const int PairsPerHand = 7;
        private const int PairSize = 2;
        private const int OrphansPerHand = 14;
        private const int GateEnds = 3;

        public static int PairsAway(TileCounts hand, TileCounts obtainable)
        {
            var kinds = 0;
            var pairs = 0;
            for (var index = 0; index < TileCounts.KindCount; index++)
            {
                if (hand[index] > 0 && obtainable[index] >= PairSize) kinds++;
                if (hand[index] >= PairSize) pairs++;
            }

            return PairsPerHand - pairs + Math.Max(0, PairsPerHand - kinds);
        }

        public static int OrphansAway(TileCounts hand, TileCounts obtainable)
        {
            var kinds = 0;
            var hasPair = false;
            for (var index = 0; index < TileCounts.KindCount; index++)
            {
                var kind = TileCounts.KindAt(index);
                if (!kind.IsTerminal && !kind.IsHonor) continue;
                if (obtainable[index] == 0) return HandDistance.Impossible;

                kinds += hand[index] > 0 ? 1 : 0;
                hasPair |= hand[index] >= PairSize;
            }

            return OrphansPerHand - kinds - (hasPair ? 1 : 0);
        }

        // Three 1s, three 9s, one of each rank between, and any one more tile of the suit.
        public static int GatesAway(TileCounts hand, TileCounts obtainable)
        {
            var best = HandDistance.Impossible;
            for (var suit = 0; suit < TileCounts.SuitCount; suit++) best = Math.Min(best, GatesAway(hand, obtainable, suit * TileCounts.RanksPerSuit));
            return best;
        }

        private static int GatesAway(TileCounts hand, TileCounts obtainable, int first)
        {
            var missing = 0;
            var hasExtra = false;
            for (var offset = 0; offset < TileCounts.RanksPerSuit; offset++)
            {
                var isEnd = offset == 0 || offset == TileCounts.RanksPerSuit - 1;
                var wanted = isEnd ? GateEnds : 1;
                if (obtainable[first + offset] < wanted) return HandDistance.Impossible;

                missing += Math.Max(0, wanted - hand[first + offset]);
                hasExtra |= hand[first + offset] > wanted;
            }

            return missing + (hasExtra ? 0 : 1);
        }
    }
}
