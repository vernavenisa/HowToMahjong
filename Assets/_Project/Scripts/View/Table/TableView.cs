using System;
using System.Collections.Generic;
using System.Linq;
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

        private readonly Dictionary<int, TileView> _tiles = new Dictionary<int, TileView>();
        private readonly Dictionary<int, int> _owners = new Dictionary<int, int>();
        private readonly Stack<TileView> _spares = new Stack<TileView>();
        private TableArrangement _arrangement;
        private TileMeshes _meshes;
        private Material[] _materials;

        public bool ShowLabels
        {
            get => _showLabels;
            set
            {
                if (_showLabels == value) return;

                _showLabels = value;
                _materials = _theme.MaterialsFor(value);
                foreach (var view in _tiles.Values) view.SetFace(view.Tile, _meshes.For(view.Tile), _materials);
            }
        }

        public event Action<Tile> TileClicked;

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
            _materials = _theme.MaterialsFor(_showLabels);
        }

        private void OnDestroy() => _meshes.Clear();

        public void Clear()
        {
            foreach (var key in _tiles.Keys.ToArray()) PutAway(key);
        }

        public void Show(TableState state, float moveSeconds)
        {
            var placed = _arrangement.For(state);
            var keys = new HashSet<int>(placed.Select(tile => tile.Key));
            var released = _tiles.Keys.Where(key => !keys.Contains(key)).ToList();

            foreach (var tile in placed)
            {
                if (!_tiles.TryGetValue(tile.Key, out var view)) view = Bring(tile, released);
                view.SetFace(tile.Tile, _meshes.For(tile.Tile), _materials);
                view.SetHighlighted(tile.IsHighlighted);
                view.MoveTo(tile.Slot, moveSeconds);
                _owners[tile.Key] = tile.Seat;
            }

            foreach (var key in released) PutAway(key);
        }

        public void SetChoosable(IReadOnlyCollection<Tile> tiles)
        {
            foreach (var view in _tiles.Values)
            {
                view.IsSelected = false;
                view.CanBeChosen = view.Tile.HasValue && tiles.Contains(view.Tile.Value);
            }
        }

        public void Select(Tile tile)
        {
            foreach (var view in _tiles.Values) view.IsSelected = view.Tile == tile;
        }

        // A tile that appears continues from one the same player just gave up, or comes from the center.
        private TileView Bring(PlacedTile tile, List<int> released)
        {
            TileView view;
            var index = released.FindIndex(key => _owners[key] == tile.Seat);
            if (index >= 0)
            {
                view = _tiles[released[index]];
                _tiles.Remove(released[index]);
                _owners.Remove(released[index]);
                released.RemoveAt(index);
            }
            else
            {
                view = _spares.Count > 0 ? _spares.Pop() : Create();
                view.gameObject.SetActive(true);
                view.StartFrom(Vector3.zero);
            }

            _tiles.Add(tile.Key, view);
            return view;
        }

        private TileView Create()
        {
            var view = Instantiate(_tilePrefab, _tileParent);
            view.CanBeChosen = false;
            view.Clicked += OnTileClicked;
            return view;
        }

        private void PutAway(int key)
        {
            var view = _tiles[key];
            _tiles.Remove(key);
            _owners.Remove(key);
            view.CanBeChosen = false;
            view.gameObject.SetActive(false);
            _spares.Push(view);
        }

        private void OnTileClicked(TileView view)
        {
            if (view.Tile.HasValue) TileClicked?.Invoke(view.Tile.Value);
        }
    }
}
