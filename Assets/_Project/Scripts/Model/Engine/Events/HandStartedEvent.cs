namespace Mahjong.Model
{
    public sealed class HandStartedEvent : GameEvent
    {
        public int DealerSeat { get; }
        public Wind RoundWind { get; }

        public HandStartedEvent(int dealerSeat, Wind roundWind)
        {
            DealerSeat = dealerSeat;
            RoundWind = roundWind;
        }
    }
}
