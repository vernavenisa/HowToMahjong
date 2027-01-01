using System;
using System.Collections.Generic;
using System.Linq;
using Mahjong.Model;
using UnityEngine;

namespace Mahjong.View
{
    // A centered row of large tiles to look at or tap.
    public sealed class LessonTiles : MonoBehaviour
    {
        [SerializeField] private TileTheme _theme;
        [SerializeField] private List<LessonTile> _tiles = new List<LessonTile>();
        [SerializeField, Tooltip("Space between groups, as a share of a tile's width.")] private float _groupGap = 0.4f;
        [SerializeField, Range(0.5f, 1), Tooltip("How much of its space each tile fills.")] private float _fill = 0.92f;

        internal void Configure(TileTheme theme, LessonTile firstTile)
        {
            _theme = theme;
            _tiles = new List<LessonTile> { firstTile };
        }

        public void Show(IReadOnlyList<IReadOnlyList<TileKind>> groups, bool isFaceDown, Action<int> onTapped)
        {
            var area = ((RectTransform)transform).rect;
            var strip = new TileStrip(groups.Select(group => group.Count).ToArray(), area.width, area.height * _theme.FaceAspect, _groupGap);
            var size = new Vector2(strip.TileWidth, strip.TileWidth / _theme.FaceAspect) * _fill;
            var start = (area.width - strip.Length) / 2;
            var count = groups.Sum(group => group.Count);
            while (_tiles.Count < count) _tiles.Add(Instantiate(_tiles[0], transform));
            for (var index = count; index < _tiles.Count; index++) _tiles[index].gameObject.SetActive(false);

            var next = 0;
            for (var group = 0; group < groups.Count; group++)
            {
                for (var place = 0; place < groups[group].Count; place++)
                {
                    var index = next++;
                    var left = start + strip.GroupLefts[group] + place * strip.TileWidth;
                    var face = _theme.AreaOf(TileFaces.IndexOf(groups[group][place]));
                    _tiles[index].Show(_theme.FaceSheet(true), face, left, size, isFaceDown, () => onTapped(index));
                }
            }
        }

        public void Mark(int tile, LessonTap tap) => _tiles[tile].Mark(tap);
    }
}
