using System;
using System.Collections.Generic;
using System.Linq;
using Mahjong.Model;
using UnityEngine;

namespace Mahjong.View
{
    // A row of large tiles on the table, to look at or tap.
    public sealed class LessonTiles : MonoBehaviour
    {
        [SerializeField] private TableSettings _settings;
        [SerializeField] private TileTheme _theme;
        [SerializeField] private TileView _tilePrefab;

        [Header("The row, in table units")]
        [SerializeField, Tooltip("Smaller is closer to the player.")] private float _depth = -5.3f;
        [SerializeField, Min(1), Tooltip("Narrow enough to clear the buttons on a phone with a notch.")] private float _width = 20;
        [SerializeField, Min(0.1f)] private float _largestTile = 3.4f;

        [Header("Seconds")]
        [SerializeField, Min(0)] private float _arriveSeconds = 0.35f;
        [SerializeField, Min(0)] private float _turnSeconds = 0.7f;
        [SerializeField, Min(0), Tooltip("How long a wrong tap stays marked.")] private float _wrongSeconds = 0.8f;

        [Header("Marks")]
        [SerializeField] private Color _right = new Color(0.72f, 0.92f, 0.55f);
        [SerializeField] private Color _wrong = new Color(1f, 0.68f, 0.62f);

        private readonly List<TileView> _tiles = new List<TileView>();
        private TileMeshes _meshes;
        private int[] _groupSizes;
        private Action<int> _onTapped;
        private TileView _wrongTile;
        private float _wrongLeft;

        internal void Configure(TableSettings settings, TileTheme theme, TileView tilePrefab)
        {
            _settings = settings;
            _theme = theme;
            _tilePrefab = tilePrefab;
        }

        private void Awake() => _meshes = new TileMeshes(_theme);

        private void OnDestroy() => _meshes.Clear();

        public void Show(IReadOnlyList<IReadOnlyList<TileKind>> groups, bool isHidden, bool canTap, Action<int> onTapped)
        {
            ClearWrong();
            _onTapped = onTapped;
            _groupSizes = groups.Select(group => group.Count).ToArray();
            var kinds = groups.SelectMany(group => group).ToArray();
            var slots = Place(isHidden);
            var materials = _theme.MaterialsFor(true);
            while (_tiles.Count < kinds.Length) _tiles.Add(Create());

            for (var index = 0; index < _tiles.Count; index++)
            {
                var view = _tiles[index];
                view.gameObject.SetActive(index < kinds.Length);
                if (index >= kinds.Length) continue;

                var tile = new Tile(index, kinds[index]);
                view.SetFace(tile, _meshes.For(tile), materials);
                view.SetTint(null);
                view.StartFrom(new Vector3(0, slots[index].Position.y, slots[index].Position.z));
                view.MoveTo(slots[index], isHidden ? 0 : _arriveSeconds);
                view.CanBeChosen = canTap;
            }
        }

        public void Clear() => Show(Array.Empty<IReadOnlyList<TileKind>>(), false, false, null);

        public void StopTaps()
        {
            foreach (var tile in _tiles) tile.CanBeChosen = false;
        }

        public void TurnOver()
        {
            var slots = Place(false);
            for (var index = 0; index < slots.Count; index++) _tiles[index].MoveTo(slots[index], _turnSeconds);
        }

        public void Mark(int tile, LessonTap tap)
        {
            ClearWrong();
            _tiles[tile].SetTint(tap == LessonTap.Right ? _right : _wrong);
            if (tap == LessonTap.Right) return;

            _wrongTile = _tiles[tile];
            _wrongLeft = _wrongSeconds;
        }

        private void Update()
        {
            if (_wrongTile == null) return;

            _wrongLeft -= Time.deltaTime;
            if (_wrongLeft <= 0) ClearWrong();
        }

        private void ClearWrong()
        {
            if (_wrongTile != null) _wrongTile.SetTint(null);
            _wrongTile = null;
        }

        private IReadOnlyList<TileSlot> Place(bool isHidden) =>
            LessonTileRow.Place(_groupSizes, _settings.Measurements, _depth, _width, _largestTile, isHidden);

        private TileView Create()
        {
            var view = Instantiate(_tilePrefab, transform);
            view.Clicked += tapped => _onTapped?.Invoke(_tiles.IndexOf(tapped));
            return view;
        }
    }
}
