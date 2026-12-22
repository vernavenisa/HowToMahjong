using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Mahjong.View
{
    // Shows groups of tiles face on, with a label under each. One tile can be highlighted.
    public sealed class TileRow : MonoBehaviour
    {
        private const int None = -1;

        [SerializeField] private TileTheme _theme;
        [SerializeField] private List<RawImage> _tiles = new List<RawImage>();
        [SerializeField] private List<TMP_Text> _labels = new List<TMP_Text>();
        [SerializeField, Tooltip("Space between groups, as a share of a tile's width.")] private float _groupGap = 0.5f;
        [SerializeField, Range(0.5f, 1), Tooltip("How much of its space each tile fills.")] private float _fill = 0.94f;
        [SerializeField] private Color _highlight = new Color(1f, 0.85f, 0.45f);

        internal void Configure(TileTheme theme, RawImage firstTile, TMP_Text firstLabel)
        {
            _theme = theme;
            _tiles = new List<RawImage> { firstTile };
            _labels = new List<TMP_Text> { firstLabel };
        }

        public void Show(IReadOnlyList<TileGroup> groups, bool showLabels, int highlightedGroup = None, int highlightedTile = None)
        {
            var area = ((RectTransform)transform).rect;
            var sizes = groups.Select(group => group.Tiles.Count).ToArray();
            var strip = new TileStrip(sizes, area.width, area.height * _theme.FaceAspect, _groupGap);
            var tileSize = new Vector2(strip.TileWidth, strip.TileWidth / _theme.FaceAspect) * _fill;
            var sheet = _theme.FaceSheet(showLabels);
            ShowOnly(_tiles, sizes.Sum());
            ShowOnly(_labels, sizes.Length);

            var next = 0;
            for (var group = 0; group < sizes.Length; group++)
            {
                var left = strip.GroupLefts[group];
                for (var index = 0; index < sizes[group]; index++)
                {
                    var tile = _tiles[next++];
                    tile.texture = sheet;
                    tile.uvRect = _theme.AreaOf(TileFaces.IndexOf(groups[group].Tiles[index]));
                    tile.color = group == highlightedGroup && index == highlightedTile ? _highlight : Color.white;
                    tile.rectTransform.anchoredPosition = new Vector2(left + index * strip.TileWidth, 0);
                    tile.rectTransform.sizeDelta = tileSize;
                }

                var label = _labels[group];
                label.text = groups[group].Label;
                label.rectTransform.sizeDelta = new Vector2(sizes[group] * strip.TileWidth, label.rectTransform.sizeDelta.y);
                label.rectTransform.anchoredPosition = new Vector2(left + sizes[group] * strip.TileWidth / 2, 0);
            }
        }

        private void ShowOnly<T>(List<T> items, int count) where T : Component
        {
            while (items.Count < count) items.Add(Instantiate(items[0], transform));
            for (var index = 0; index < items.Count; index++) items[index].gameObject.SetActive(index < count);
        }
    }
}
