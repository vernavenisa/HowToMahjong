using System;
using System.Collections.Generic;

namespace Mahjong.AI.HongKong
{
    internal sealed class CostCache
    {
        private const int MaximumEntries = 50_000;
        private const int CountBase = TileCounts.CopiesPerKind + 1;
        private const int PlentyObtainable = 3;

        private readonly Dictionary<long, SetCosts> _costs = new Dictionary<long, SetCosts>();

        // Three or more obtainable copies count as plenty, which keeps the number of cached hands small.
        public static int Limit(int obtainable) => obtainable >= PlentyObtainable ? TileCounts.CopiesPerKind : obtainable;

        public static long KeyFor(TileCounts counts, TileCounts obtainable, int first, int size, long prefix)
        {
            var key = prefix;
            for (var index = first; index < first + size; index++)
            {
                key = key * CountBase + counts[index];
                key = key * (PlentyObtainable + 1) + Math.Min(obtainable[index], PlentyObtainable);
            }

            return key;
        }

        public SetCosts GetOrAdd(long key, Func<SetCosts> calculate)
        {
            if (_costs.TryGetValue(key, out var costs)) return costs;

            if (_costs.Count >= MaximumEntries) _costs.Clear();
            costs = calculate();
            _costs.Add(key, costs);
            return costs;
        }
    }
}
