using System;
using System.Collections.Generic;

namespace Mahjong.AI.HongKong
{
    internal sealed class SuitCosts
    {
        private const int SetSize = 3;
        private const int PairSize = 2;
        private const int LastSequenceStart = TileCounts.RanksPerSuit - SetSize + 1;
        private const int CountBase = TileCounts.CopiesPerKind + 1;
        private const int SetOptions = SetCosts.MaximumSets + 1;
        private const int StateCount = SetOptions * SetOptions * SetOptions * PairSize;

        private readonly Dictionary<int, SetCosts> _cache = new Dictionary<int, SetCosts>();

        public SetCosts Get(TileCounts counts, int suit, SetShape shape)
        {
            var first = suit * TileCounts.RanksPerSuit;
            var key = (int)shape;
            for (var rank = 0; rank < TileCounts.RanksPerSuit; rank++) key = key * CountBase + counts[first + rank];

            if (!_cache.TryGetValue(key, out var costs))
            {
                costs = Calculate(counts, first, shape);
                _cache.Add(key, costs);
            }

            return costs;
        }

        // Walks up the ranks, tracking sequences begun one and two ranks ago.
        private static SetCosts Calculate(TileCounts counts, int first, SetShape shape)
        {
            var current = NewStates();
            current[Index(0, 0, 0, 0)] = 0;

            for (var rank = 1; rank <= TileCounts.RanksPerSuit; rank++)
            {
                var next = NewStates();
                for (var index = 0; index < StateCount; index++)
                {
                    if (current[index] < SetCosts.Impossible) Extend(current[index], index, counts[first + rank - 1], rank, shape, next);
                }

                current = next;
            }

            var costs = new SetCosts();
            for (var sets = 0; sets < SetOptions; sets++)
            {
                costs.Lower(sets, 0, current[Index(0, 0, sets, 0)]);
                costs.Lower(sets, 1, current[Index(0, 0, sets, 1)]);
            }

            return costs;
        }

        private static void Extend(int cost, int index, int held, int rank, SetShape shape, int[] next)
        {
            var pair = index % PairSize;
            var sets = index / PairSize % SetOptions;
            var oneAgo = index / (PairSize * SetOptions) % SetOptions;
            var twoAgo = index / (PairSize * SetOptions * SetOptions);

            var mostStarts = shape.HasFlag(SetShape.Sequences) && rank <= LastSequenceStart ? SetCosts.MaximumSets - sets : 0;
            var mostGroups = shape.HasFlag(SetShape.Groups) ? 1 : 0;

            for (var starts = 0; starts <= mostStarts; starts++)
            {
                for (var groups = 0; groups <= mostGroups && sets + starts + groups <= SetCosts.MaximumSets; groups++)
                {
                    for (var pairs = 0; pairs + pair <= 1; pairs++)
                    {
                        var needed = twoAgo + oneAgo + starts + groups * SetSize + pairs * PairSize;
                        if (needed > TileCounts.CopiesPerKind) continue;

                        var target = Index(oneAgo, starts, sets + starts + groups, pair + pairs);
                        next[target] = Math.Min(next[target], cost + Math.Max(0, needed - held));
                    }
                }
            }
        }

        private static int Index(int twoAgo, int oneAgo, int sets, int pair) =>
            ((twoAgo * SetOptions + oneAgo) * SetOptions + sets) * PairSize + pair;

        private static int[] NewStates()
        {
            var states = new int[StateCount];
            Array.Fill(states, SetCosts.Impossible);
            return states;
        }
    }
}
