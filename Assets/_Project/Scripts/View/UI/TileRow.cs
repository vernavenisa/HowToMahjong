using System.Collections.Generic;
using System.Linq;
using Mahjong.Model;
using UnityEngine;
using UnityEngine.UI;

namespace Mahjong.View
{
    // Shows a hand as flat tiles, with the last one highlighted.
    public sealed class TileRow : MonoBehaviour
    {
        [SerializeField] private TileTheme _theme;
        [SerializeField] private List<RawImage> _tiles = new List<RawImage>();
        [SerializeField, Tooltip("Space between groups, as a share of a tile's width.")] private float _groupGap = 0.4f;
        [SerializeField, Range(0.5f, 1), Tooltip("How much of its space each tile fills.")] private float _fill = 0.94f;
        [SerializeField] private Color _highlight = new Color(1f, 0.85f, 0.45f);

        internal void Configure(TileTheme theme, RawImage firstTile)
        {
            _theme = theme;
            _tiles = new List<RawImage> { firstTile };
        }

        public void Show(IReadOnlyList<IReadOnlyList<TileKind>> groups, bool showLabels)
        {
            var kinds = groups.SelectMany(group => group).ToArray();
            while (_tiles.Count < kinds.Length) _tiles.Add(Instantiate(_tiles[0], transform));

            var area = ((RectTransform)transform).rect;
            var strip = new TileStrip(groups.Select(group => group.Count), area.width, area.height * _theme.FaceAspect, _groupGap);
            var size = new Vector2(strip.TileWidth, strip.TileWidth / _theme.FaceAspect) * _fill;
            var sheet = _theme.FaceSheet(showLabels);

            for (var index = 0; index < _tiles.Count; index++)
            {
                var tile = _tiles[index];
                tile.gameObject.SetActive(index < kinds.Length);
                if (index >= kinds.Length) continue;

                tile.texture = sheet;
                tile.uvRect = _theme.AreaOf(TileFaces.IndexOf(kinds[index]));
                tile.color = index == kinds.Length - 1 ? _highlight : Color.white;
                tile.rectTransform.anchoredPosition = new Vector2(strip.Lefts[index], 0);
                tile.rectTransform.sizeDelta = size;
            }
        }
    }
}
