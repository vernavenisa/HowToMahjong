using System.Collections.Generic;
using System.Linq;

namespace Mahjong.Model
{
    public sealed class HandOutcome
    {
        public IReadOnlyList<int> Winners { get; }
        public IReadOnlyList<int> Payments { get; }
        public bool IsDraw => Winners.Count == 0;

        public HandOutcome(IReadOnlyList<int> winners, IReadOnlyList<int> payments)
        {
            Winners = winners.ToArray();
            Payments = payments.ToArray();
        }
    }
}
