using System.Collections.Generic;

namespace Mahjong.Model
{
    public readonly struct HandSetup
    {
        public int DealerSeat { get; }
        public Wind RoundWind { get; }
        public IReadOnlyList<int> Scores { get; }

        public HandSetup(int dealerSeat, Wind roundWind, IReadOnlyList<int> scores = null)
        {
            DealerSeat = dealerSeat;
            RoundWind = roundWind;
            Scores = scores;
        }
    }
}
