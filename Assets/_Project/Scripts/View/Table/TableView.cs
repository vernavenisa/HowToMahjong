using System.Collections.Generic;
using Mahjong.Model;
using UnityEngine;

namespace Mahjong.View
{
    public sealed class TableView : MonoBehaviour
    {
        [SerializeField] private TableSettings _settings;
        [SerializeField] private TileTheme _theme;
        [SerializeField] private TileView _tilePrefab;
        [SerializeField] private Transform _tileParent;
        [SerializeField] private bool _showLabels = true;

        private readonly List<TileView> _tiles = new List<TileView>();
        private TableArrangement _arrangement;
        private TileMeshes _meshes;

        internal void Configure(TableSettings settings, TileTheme theme, TileView tilePrefab, Transform tileParent)
        {
            _settings = settings;
            _theme = theme;
            _tilePrefab = tilePrefab;
            _tileParent = tileParent;
        }

        private void Awake()
        {
            _arrangement = new TableArrangement(new TableLayout(_settings.Measurements));
            _meshes = new TileMeshes(_theme);
        }

        private void OnDestroy() => _meshes.Clear();

        public void Show(SeatView view)
        {
            var placed = _arrangement.For(view);
            var materials = _theme.MaterialsFor(_showLabels);

            while (_tiles.Count < placed.Count) _tiles.Add(Instantiate(_tilePrefab, _tileParent));
            for (var index = 0; index < _tiles.Count; index++)
            {
                var isUsed = index < placed.Count;
                _tiles[index].gameObject.SetActive(isUsed);
                if (!isUsed) continue;

                _tiles[index].SetFace(_meshes.For(placed[index].Tile), materials);
                _tiles[index].PlaceAt(placed[index].Slot);
            }
        }
    }
}
