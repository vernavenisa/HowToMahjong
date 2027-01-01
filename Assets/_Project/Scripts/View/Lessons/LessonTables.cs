using System.Collections.Generic;
using System.Linq;
using Mahjong.Model;

namespace Mahjong.View
{
    // Ready-made tables for lessons to talk about.
    public static class LessonTables
    {
        private const int Viewer = 0;
        private const int SeatCount = 4;
        private const int HandSize = 13;
        private const int WallSize = 144;
        private const string StartingHand = "23478d 556b 23c EEP";
        private const string FinishedHand = "234678d 555b 123c EE";

        // Each round of discards, starting with the viewer.
        private static readonly string[] DiscardRounds = { "N 9b W 1c", "1d 8c S 2b" };

        public static TableState For(LessonTable table)
        {
            var state = new TableState(Viewer, SeatCount, WallSize);
            if (table == LessonTable.Empty) return state;

            var ids = 0;
            Deal(state, Viewer, TileNotation.Parse(table == LessonTable.Finished ? FinishedHand : StartingHand).SelectMany(group => group), ref ids);
            for (var seat = Viewer + 1; seat < SeatCount; seat++)
            {
                Deal(state, seat, Enumerable.Repeat(new TileKind(TileCategory.Dots, 1), HandSize), ref ids);
            }

            if (table == LessonTable.Discards) PlayRounds(state, ref ids);
            return state;
        }

        public static IReadOnlyCollection<Tile> HandOf(LessonTable table) => For(table).Players[Viewer].KnownHand;

        private static void Deal(TableState state, int seat, IEnumerable<TileKind> kinds, ref int ids)
        {
            var first = ids;
            var tiles = kinds.Select((kind, index) => new Tile(first + index, kind)).ToArray();
            ids += tiles.Length;
            state.Apply(new TilesDealtEvent(seat, tiles).ViewedBy(Viewer));
        }

        private static void PlayRounds(TableState state, ref int ids)
        {
            foreach (var round in DiscardRounds)
            {
                for (var seat = 0; seat < SeatCount; seat++)
                {
                    var tile = new Tile(ids++, TileNotation.Parse(round)[seat].Single());
                    state.Apply(new TileDrawnEvent(seat, tile, DrawSource.Front).ViewedBy(Viewer));
                    state.Apply(new TileDiscardedEvent(seat, tile));
                }
            }
        }
    }
}
