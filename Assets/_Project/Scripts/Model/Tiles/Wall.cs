using System.Collections.Generic;
using System.Linq;

namespace Mahjong.Model
{
    internal sealed class Wall
    {
        private readonly Tile[] _tiles;
        private int _front;
        private int _back;

        public Wall(IReadOnlyList<Tile> tiles)
        {
            _tiles = tiles.ToArray();
            _back = _tiles.Length;
        }

        public int Remaining => _back - _front;
        public IEnumerable<Tile> Tiles => _tiles.Skip(_front).Take(Remaining);

        public static Wall Shuffled(TileSetDefinition set, IRandomSource random)
        {
            var tiles = set.CreateTiles().ToArray();
            for (var last = tiles.Length - 1; last > 0; last--)
            {
                var swap = random.Next(last + 1);
                (tiles[last], tiles[swap]) = (tiles[swap], tiles[last]);
            }

            return new Wall(tiles);
        }

        public bool TryDrawFront(out Tile tile)
        {
            tile = default;
            if (Remaining == 0) return false;
            tile = _tiles[_front++];
            return true;
        }

        public bool TryDrawBack(out Tile tile)
        {
            tile = default;
            if (Remaining == 0) return false;
            tile = _tiles[--_back];
            return true;
        }
    }
}
