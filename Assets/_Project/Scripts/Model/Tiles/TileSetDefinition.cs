using System.Collections.Generic;
using System.Linq;

namespace Mahjong.Model
{
    public sealed class TileSetDefinition
    {
        public IReadOnlyList<TileCount> Counts { get; }

        public TileSetDefinition(IReadOnlyList<TileCount> counts)
        {
            Counts = counts.ToArray();
        }

        public IReadOnlyList<Tile> CreateTiles()
        {
            var tiles = new List<Tile>();
            foreach (var entry in Counts)
            {
                for (var copy = 0; copy < entry.Count; copy++)
                {
                    tiles.Add(new Tile(tiles.Count, entry.Kind, entry.Traits));
                }
            }

            return tiles;
        }
    }
}
