namespace Mahjong.Model
{
    public sealed class TileDiscardedEvent : GameEvent
    {
        public int Seat { get; }
        public Tile Tile { get; }

        public TileDiscardedEvent(int seat, Tile tile)
        {
            Seat = seat;
            Tile = tile;
        }
    }
}
