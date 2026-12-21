using System.Collections.Generic;
using System.Linq;

namespace Mahjong.Model
{
    public sealed class Meld
    {
        public MeldType Type { get; }
        public TileKind Kind { get; }
        public IReadOnlyList<Tile> Tiles { get; }
        public bool IsExposed { get; }
        public int? ClaimedFrom { get; }

        public Meld(MeldType type, TileKind kind, IReadOnlyList<Tile> tiles, bool isExposed, int? claimedFrom)
        {
            Type = type;
            Kind = kind;
            Tiles = tiles.ToArray();
            IsExposed = isExposed;
            ClaimedFrom = claimedFrom;
        }
    }
}
