using System.Collections.Generic;

namespace Mahjong.AI.HongKong
{
    // Every pattern's progress. Faan is what the hand would earn if it won as it stands.
    public sealed class HandProgress
    {
        public IReadOnlyList<PatternProgress> Patterns { get; }
        public int Faan { get; }
        public bool IsComplete { get; }

        public HandProgress(IReadOnlyList<PatternProgress> patterns, int faan, bool isComplete)
        {
            Patterns = patterns;
            Faan = faan;
            IsComplete = isComplete;
        }
    }
}
