using System.Collections.Generic;
using System.Linq;
using Mahjong.Model;

namespace Mahjong.View
{
    // One labelled part of a winning hand, such as a chow or the pair.
    public sealed class TileGroup
    {
        public string Label { get; }
        public IReadOnlyList<TileKind> Tiles { get; }

        public TileGroup(string label, IEnumerable<TileKind> tiles)
        {
            Label = label;
            Tiles = tiles.ToArray();
        }
    }
}
