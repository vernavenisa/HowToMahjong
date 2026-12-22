using System.Collections.Generic;
using System.Linq;
using Mahjong.Model;

namespace Mahjong.View
{
    public sealed class TableArrangement
    {
        private const int UnknownKeysPerPlayer = 100;
        private const int FirstUnknownMeldKey = 50;
        private const int KeysPerMeld = 10;

        private readonly TableLayout _layout;

        public TableArrangement(TableLayout layout)
        {
            _layout = layout;
        }

        public IReadOnlyList<PlacedTile> For(TableState state)
        {
            var placed = new List<PlacedTile>();
            for (var seat = 0; seat < state.Players.Count; seat++) PlacePlayer(placed, state, seat);
            return placed;
        }

        public static IReadOnlyList<Tile> SortHand(IEnumerable<Tile> hand, Tile? drawn) =>
            hand.OrderBy(tile => tile == drawn)
                .ThenBy(tile => tile.Kind.Category)
                .ThenBy(tile => tile.Kind.Rank)
                .ThenBy(tile => tile.Id)
                .ToArray();

        private void PlacePlayer(List<PlacedTile> placed, TableState state, int seat)
        {
            var player = state.Players[seat];
            var place = state.PlaceOf(seat);
            var tiles = new PlayerTiles(
                player.HandCount, player.Drawn.HasValue, player.Melds.Select(meld => meld.Size).ToArray(), player.Bonus.Count);

            var isKnown = seat == state.Viewer || player.IsRevealed;
            var known = isKnown ? SortHand(player.KnownHand, player.Drawn) : null;
            var hand = _layout.Hand(place, tiles, player.IsRevealed);
            for (var index = 0; index < hand.Count; index++) placed.Add(Place(seat, hand[index], known?[index], index, state.WinningTile.HasValue && known?[index] == state.WinningTile));

            for (var index = 0; index < player.Melds.Count; index++)
            {
                var meld = player.Melds[index];
                var firstKey = FirstUnknownMeldKey + index * KeysPerMeld;
                var isLatest = meld == state.LatestMeld;
                placed.AddRange(_layout.Meld(place, tiles, index).Select((slot, tile) => PlaceMeldTile(seat, meld, slot, tile, firstKey + tile, isLatest)));
            }

            placed.AddRange(_layout.Discards(place, player.Discards.Count).Select((slot, index) =>
                Place(seat, slot, player.Discards[index], index, player.Discards[index] == state.HighlightedTile)));
            placed.AddRange(_layout.Bonus(place, tiles).Select((slot, index) => Place(seat, slot, player.Bonus[index], index, false)));
        }

        // The owner of a face-down kong sees its middle tiles.
        private static PlacedTile PlaceMeldTile(int seat, Meld meld, TileSlot slot, int index, int unknownKey, bool isLatest)
        {
            if (meld.Tiles.Count == 0) return Place(seat, slot.TurnedFaceDown(), null, unknownKey, isLatest);

            var isEnd = index == 0 || index == meld.Size - 1;
            return Place(seat, meld.IsFaceDown && isEnd ? slot.TurnedFaceDown() : slot, meld.Tiles[index], unknownKey, isLatest);
        }

        private static PlacedTile Place(int seat, TileSlot slot, Tile? tile, int unknownKey, bool isHighlighted) =>
            new PlacedTile(tile?.Id ?? -(seat * UnknownKeysPerPlayer + unknownKey + 1), seat, slot, tile, isHighlighted);
    }
}
