using System.Collections.Generic;
using System.Linq;

namespace Mahjong.Model
{
    public sealed class ScoreResult
    {
        public int Total { get; }
        public int UncappedTotal { get; }
        public IReadOnlyList<ScoredPattern> Awarded { get; }
        public IReadOnlyList<SkippedPattern> Skipped { get; }

        public ScoreResult(int total, int uncappedTotal, IReadOnlyList<ScoredPattern> awarded, IReadOnlyList<SkippedPattern> skipped)
        {
            Total = total;
            UncappedTotal = uncappedTotal;
            Awarded = awarded.ToArray();
            Skipped = skipped.ToArray();
        }
    }
}
