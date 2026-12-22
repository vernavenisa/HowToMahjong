using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Mahjong.View
{
    // Places groups of tiles in a row, shrinking them when the row is full. The gap is a share of a tile's width.
    public sealed class TileStrip
    {
        public float TileWidth { get; }
        public IReadOnlyList<float> Lefts { get; }

        public TileStrip(IEnumerable<int> groupSizes, float width, float largestTile, float gap)
        {
            var sizes = groupSizes.Where(size => size > 0).ToArray();
            var length = sizes.Sum() + gap * Mathf.Max(0, sizes.Length - 1);
            TileWidth = length > 0 ? Mathf.Min(largestTile, width / length) : largestTile;

            var lefts = new List<float>();
            for (var group = 0; group < sizes.Length; group++)
            {
                for (var tile = 0; tile < sizes[group]; tile++) lefts.Add((lefts.Count + gap * group) * TileWidth);
            }

            Lefts = lefts;
        }
    }
}
