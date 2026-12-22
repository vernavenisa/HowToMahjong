using System;
using System.Collections.Generic;
using System.Linq;
using Mahjong.Model;

namespace Mahjong.View
{
    // A winning hand split into the sets it was scored as, then the pair, then any flowers.
    public sealed class WinningHand
    {
        private const int PairSize = 2;

        public static WinningHand Empty { get; } = new WinningHand(Array.Empty<TileGroup>(), 0, 0);

        public IReadOnlyList<TileGroup> Groups { get; }
        public int WinningGroup { get; }
        public int WinningTile { get; }

        private WinningHand(IReadOnlyList<TileGroup> groups, int winningGroup, int winningTile)
        {
            Groups = groups;
            WinningGroup = winningGroup;
            WinningTile = winningTile;
        }

        public static WinningHand From(HandWonEvent win, IReadOnlyList<Tile> bonus)
        {
            var reading = win.Score.Reading;
            var groups = GroupsOf(reading);

            // Sets already on the table were complete before the winning tile arrived.
            var winningKind = win.WinningTile.Kind;
            var winningGroup = groups.FindIndex(win.Melds.Count, group => group.Tiles.Contains(winningKind));
            var winningTile = groups[winningGroup].Tiles.ToList().LastIndexOf(winningKind);

            if (bonus.Count > 0) groups.Add(new TileGroup(GameText.Flowers, bonus.Select(tile => tile.Kind).OrderBy(TileFaces.IndexOf)));
            return new WinningHand(groups, winningGroup, winningTile);
        }

        private static List<TileGroup> GroupsOf(HandReading reading)
        {
            switch (reading.Form)
            {
                case HandForm.Standard:
                    return reading.Sets
                        .Select(set => new TileGroup(GameText.NameOf(set), KindsOf(set)))
                        .Append(PairOf(reading.Pair.Value))
                        .ToList();
                case HandForm.SevenPairs:
                    return reading.Kinds.Distinct().OrderBy(TileFaces.IndexOf).Select(PairOf).ToList();
                default:
                    return new List<TileGroup> { new TileGroup(string.Empty, reading.Kinds.OrderBy(TileFaces.IndexOf)) };
            }
        }

        private static IEnumerable<TileKind> KindsOf(ReadingSet set) =>
            set.Type == MeldType.Sequence
                ? Enumerable.Range(set.Kind.Rank, set.Size).Select(rank => new TileKind(set.Kind.Category, rank))
                : Enumerable.Repeat(set.Kind, set.Size);

        private static TileGroup PairOf(TileKind kind) => new TileGroup(GameText.Pair, Enumerable.Repeat(kind, PairSize));
    }
}
