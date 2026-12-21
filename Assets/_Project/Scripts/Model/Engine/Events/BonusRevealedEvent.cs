namespace Mahjong.Model
{
    public sealed class BonusRevealedEvent : GameEvent
    {
        public int Seat { get; }
        public Tile Tile { get; }

        public BonusRevealedEvent(int seat, Tile tile)
        {
            Seat = seat;
            Tile = tile;
        }
    }
}
