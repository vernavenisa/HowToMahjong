using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Mahjong.View
{
    // Places groups of tiles in a row, shrinking them when the row is full. The gap is a share of a tile's width.
    public sealed class TileStrip
    {
        public float TileWidth { get; }
        public float Length { get; }
        public IReadOnlyList<float> GroupLefts { get; }

        public TileStrip(IReadOnlyList<int> groupSizes, float width, float largestTile, float gap)
        {
            var length = groupSizes.Sum() + gap * Mathf.Max(0, groupSizes.Count - 1);
            TileWidth = length > 0 ? Mathf.Min(largestTile, width / length) : largestTile;
            Length = length * TileWidth;
            GroupLefts = groupSizes.Select((_, index) => (groupSizes.Take(index).Sum() + gap * index) * TileWidth).ToArray();
        }
    }
}
