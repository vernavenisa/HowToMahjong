using System.Collections.Generic;
using System.Linq;
using Mahjong.Model;

namespace Mahjong.View
{
    public sealed class TableArrangement
    {
        private readonly TableLayout _layout;

        public TableArrangement(TableLayout layout)
        {
            _layout = layout;
        }

        public IReadOnlyList<PlacedTile> For(SeatView view)
        {
            var placed = new List<PlacedTile>();
            for (var seat = 0; seat < view.Players.Count; seat++) PlacePlayer(placed, view, seat);
            return placed;
        }

        public static IReadOnlyList<Tile> SortHand(IEnumerable<Tile> hand, Tile? drawn) =>
            hand.OrderBy(tile => tile == drawn)
                .ThenBy(tile => tile.Kind.Category)
                .ThenBy(tile => tile.Kind.Rank)
                .ThenBy(tile => tile.Id)
                .ToArray();

        private void PlacePlayer(List<PlacedTile> placed, SeatView view, int seat)
        {
            var player = view.Players[seat];
            var place = (seat - view.Seat + view.Players.Count) % view.Players.Count;
            var isViewer = seat == view.Seat;
            var hasDrawn = isViewer && view.Drawn.HasValue;
            var meldSizes = player.Melds.Select(meld => meld.Size).ToArray();

            var hand = _layout.Hand(place, player.ConcealedCount, hasDrawn, meldSizes);
            var ownTiles = isViewer ? SortHand(view.Hand, view.Drawn) : null;
            for (var index = 0; index < hand.Count; index++) placed.Add(new PlacedTile(hand[index], ownTiles?[index]));

            for (var index = 0; index < player.Melds.Count; index++)
            {
                var meld = player.Melds[index];
                var slots = _layout.Meld(place, player.ConcealedCount, hasDrawn, meldSizes, index);
                placed.AddRange(slots.Select((slot, tile) => PlaceMeldTile(meld, slot, tile)));
            }

            Pair(placed, _layout.Discards(place, player.Discards.Count), player.Discards);
            Pair(placed, _layout.Bonus(place, player.Bonus.Count), player.Bonus);
        }

        // The owner of a face-down kong sees its middle tiles.
        private static PlacedTile PlaceMeldTile(Meld meld, TileSlot slot, int index)
        {
            if (meld.Tiles.Count == 0) return new PlacedTile(slot.TurnedFaceDown(), null);

            var isEnd = index == 0 || index == meld.Size - 1;
            return new PlacedTile(meld.IsFaceDown && isEnd ? slot.TurnedFaceDown() : slot, meld.Tiles[index]);
        }

        private static void Pair(List<PlacedTile> placed, IReadOnlyList<TileSlot> slots, IReadOnlyList<Tile> tiles) =>
            placed.AddRange(slots.Select((slot, index) => new PlacedTile(slot, tiles[index])));
    }
}
