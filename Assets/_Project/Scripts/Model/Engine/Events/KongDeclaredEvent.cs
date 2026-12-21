namespace Mahjong.Model
{
    public sealed class KongDeclaredEvent : GameEvent
    {
        public int Seat { get; }
        public Tile Tile { get; }

        public KongDeclaredEvent(int seat, Tile tile)
        {
            Seat = seat;
            Tile = tile;
        }
    }
}
