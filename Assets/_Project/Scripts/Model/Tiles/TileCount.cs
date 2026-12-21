namespace Mahjong.Model
{
    public readonly struct TileCount
    {
        public TileKind Kind { get; }
        public int Count { get; }
        public TileTraits Traits { get; }

        public TileCount(TileKind kind, int count, TileTraits traits = TileTraits.None)
        {
            Kind = kind;
            Count = count;
            Traits = traits;
        }
    }
}
