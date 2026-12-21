using Mahjong.Model;

namespace Mahjong.AI.HongKong
{
    public readonly struct HelpfulTile
    {
        public TileKind Kind { get; }
        public int Copies { get; }

        public HelpfulTile(TileKind kind, int copies)
        {
            Kind = kind;
            Copies = copies;
        }
    }
}
