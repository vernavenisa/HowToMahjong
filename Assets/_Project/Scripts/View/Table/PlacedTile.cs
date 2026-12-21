using Mahjong.Model;

namespace Mahjong.View
{
    // Tile is null when the viewer cannot know which tile this is.
    public readonly struct PlacedTile
    {
        public TileSlot Slot { get; }
        public Tile? Tile { get; }

        public PlacedTile(TileSlot slot, Tile? tile)
        {
            Slot = slot;
            Tile = tile;
        }
    }
}
