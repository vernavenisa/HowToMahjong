namespace Mahjong.Model
{
    public readonly struct MatchPosition
    {
        public int DealerSeat { get; }
        public Wind RoundWind { get; }
        public int DealersFinished { get; }

        public MatchPosition(int dealerSeat, Wind roundWind, int dealersFinished)
        {
            DealerSeat = dealerSeat;
            RoundWind = roundWind;
            DealersFinished = dealersFinished;
        }
    }
}
