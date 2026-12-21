namespace Mahjong.Model
{
    public readonly struct HandSetup
    {
        public int DealerSeat { get; }
        public Wind RoundWind { get; }

        public HandSetup(int dealerSeat, Wind roundWind)
        {
            DealerSeat = dealerSeat;
            RoundWind = roundWind;
        }
    }
}
