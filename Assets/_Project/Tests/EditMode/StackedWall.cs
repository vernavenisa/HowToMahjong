using System.Collections.Generic;
using System.Linq;

namespace Mahjong.Model.Tests
{
    internal static class StackedWall
    {
        public static Wall Create(TileSetDefinition set, string[] hands, string draws, string backDraws = "", bool includeRest = true)
        {
            var remaining = set.CreateTiles().ToList();
            var front = Take(remaining, string.Concat(hands) + draws);
            var back = Take(remaining, backDraws);
            back.Reverse();

            var rest = includeRest ? remaining : new List<Tile>();
            return new Wall(front.Concat(rest).Concat(back).ToArray());
        }

        private static List<Tile> Take(List<Tile> remaining, string notation)
        {
            var taken = new List<Tile>();
            foreach (var kind in TileNotation.Kinds(notation))
            {
                var tile = remaining.First(candidate => candidate.Kind == kind);
                remaining.Remove(tile);
                taken.Add(tile);
            }

            return taken;
        }
    }
}
