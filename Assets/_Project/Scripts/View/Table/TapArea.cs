using UnityEngine;

namespace Mahjong.View
{
    // Where a tile can be tapped, measured from the tile itself. Its lower edge stays put when the tile rises.
    public readonly struct TapArea
    {
        public Vector3 Center { get; }
        public Vector3 Size { get; }

        public TapArea(Vector3 tileSize, float rise, float extraAbove, float extraBelow)
        {
            var top = tileSize.y / 2 + extraAbove;
            var bottom = -tileSize.y / 2 - extraBelow - rise;
            Center = new Vector3(0, (top + bottom) / 2, 0);
            Size = new Vector3(tileSize.x, top - bottom, tileSize.z);
        }
    }
}
