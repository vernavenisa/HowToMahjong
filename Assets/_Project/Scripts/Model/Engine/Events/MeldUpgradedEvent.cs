namespace Mahjong.Model
{
    public sealed class MeldUpgradedEvent : GameEvent
    {
        public int Seat { get; }
        public Meld Previous { get; }
        public Meld Upgraded { get; }

        public MeldUpgradedEvent(int seat, Meld previous, Meld upgraded)
        {
            Seat = seat;
            Previous = previous;
            Upgraded = upgraded;
        }
    }
}
