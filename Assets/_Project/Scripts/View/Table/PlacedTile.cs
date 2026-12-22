using Mahjong.Model;

namespace Mahjong.View
{
    // Tile is null when the viewer cannot know which tile this is.
    public readonly struct PlacedTile
    {
        public int Key { get; }
        public int Seat { get; }
        public TileSlot Slot { get; }
        public Tile? Tile { get; }
        public bool IsHighlighted { get; }

        public PlacedTile(int key, int seat, TileSlot slot, Tile? tile, bool isHighlighted)
        {
            Key = key;
            Seat = seat;
            Slot = slot;
            Tile = tile;
            IsHighlighted = isHighlighted;
        }
    }
}
