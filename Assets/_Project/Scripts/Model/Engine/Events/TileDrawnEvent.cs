namespace Mahjong.Model
{
    public sealed class TileDrawnEvent : GameEvent
    {
        public int Seat { get; }
        public Tile? Tile { get; }
        public DrawSource Source { get; }

        public TileDrawnEvent(int seat, Tile? tile, DrawSource source)
        {
            Seat = seat;
            Tile = tile;
            Source = source;
        }

        public override GameEvent ViewedBy(int seat) => seat == Seat ? this : new TileDrawnEvent(Seat, null, Source);
    }
}
