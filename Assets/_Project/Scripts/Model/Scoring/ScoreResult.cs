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
        public HandReading Reading { get; }
        public bool IsLimitHand { get; }

        public ScoreResult(
            int total,
            int uncappedTotal,
            IReadOnlyList<ScoredPattern> awarded,
            IReadOnlyList<SkippedPattern> skipped,
            HandReading reading = null,
            bool isLimitHand = false)
        {
            Total = total;
            UncappedTotal = uncappedTotal;
            Awarded = awarded.ToArray();
            Skipped = skipped.ToArray();
            Reading = reading;
            IsLimitHand = isLimitHand;
        }
    }
}
