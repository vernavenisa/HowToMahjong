namespace Mahjong.Model
{
    public sealed class MeldMadeEvent : GameEvent
    {
        public int Seat { get; }
        public Meld Meld { get; }

        public MeldMadeEvent(int seat, Meld meld)
        {
            Seat = seat;
            Meld = meld;
        }

        public override GameEvent ViewedBy(int seat) => new MeldMadeEvent(Seat, Meld.ViewedBy(seat == Seat));
    }
}
