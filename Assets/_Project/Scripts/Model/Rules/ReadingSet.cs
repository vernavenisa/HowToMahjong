namespace Mahjong.Model
{
    public readonly struct ReadingSet
    {
        public MeldType Type { get; }
        public TileKind Kind { get; }
        public int Size { get; }
        public bool IsExposed { get; }

        public ReadingSet(MeldType type, TileKind kind, int size, bool isExposed)
        {
            Type = type;
            Kind = kind;
            Size = size;
            IsExposed = isExposed;
        }
    }
}
