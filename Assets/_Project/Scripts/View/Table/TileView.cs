using System;
using Mahjong.Model;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Mahjong.View
{
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer), typeof(BoxCollider))]
    public sealed class TileView : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
    {
        private const int FaceMaterial = 0;
        private const int BodyMaterial = 1;
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        [SerializeField] private MeshFilter _filter;
        [SerializeField] private MeshRenderer _renderer;
        [SerializeField] private BoxCollider _collider;
        [SerializeField, Tooltip("How high a tile rises while it moves.")] private float _moveHeight = 0.6f;
        [SerializeField, Tooltip("How far a chosen tile rises from the hand.")] private float _selectedRise = 0.45f;
        [SerializeField] private float _hoverRise = 0.12f;
        [SerializeField] private float _riseSpeed = 12f;
        [SerializeField, Min(0), Tooltip("Extra room to tap above the tile, in tile widths.")] private float _tapAbove = 0.35f;
        [SerializeField, Min(0), Tooltip("Extra room to tap below the tile, in tile widths.")] private float _tapBelow = 0.6f;
        [SerializeField] private Color _highlight = new Color(1f, 0.85f, 0.45f);

        private MaterialPropertyBlock _tint;
        private Vector3 _startPosition;
        private Quaternion _startRotation;
        private float _startScale;
        private TileSlot _target;
        private float _moveSeconds;
        private float _elapsed;
        private float _rise;
        private bool _isHovered;

        public event Action<TileView> Clicked;

        public Tile? Tile { get; private set; }
        public bool IsSelected { get; set; }

        public bool CanBeChosen
        {
            get => _collider.enabled;
            set => _collider.enabled = value;
        }

        internal void Configure(MeshFilter filter, MeshRenderer tileRenderer, BoxCollider tileCollider)
        {
            _filter = filter;
            _renderer = tileRenderer;
            _collider = tileCollider;
        }

        public void SetFace(Tile? tile, Mesh mesh, Material[] materials)
        {
            Tile = tile;
            _filter.sharedMesh = mesh;
            _renderer.sharedMaterials = materials;
        }

        public void SetHighlighted(bool isHighlighted) => SetTint(isHighlighted ? _highlight : (Color?)null);

        public void SetTint(Color? color)
        {
            _tint ??= new MaterialPropertyBlock();
            _tint.Clear();
            if (color.HasValue) _tint.SetColor(BaseColor, color.Value);
            _renderer.SetPropertyBlock(color.HasValue ? _tint : null, FaceMaterial);
            _renderer.SetPropertyBlock(color.HasValue ? _tint : null, BodyMaterial);
        }

        public void StartFrom(Vector3 position)
        {
            transform.localPosition = position;
            _target = default;
        }

        public void MoveTo(TileSlot slot, float seconds)
        {
            var isSameSlot = slot.Position == _target.Position && slot.Pose == _target.Pose && Mathf.Approximately(slot.Scale, _target.Scale);
            if (isSameSlot) return;

            _startPosition = transform.localPosition;
            _startRotation = transform.localRotation;
            _startScale = transform.localScale.x;
            _target = slot;
            _moveSeconds = seconds;
            _elapsed = 0;
            _rise = 0;
            if (seconds <= 0) Place(1);
        }

        public void OnPointerClick(PointerEventData eventData) => Clicked?.Invoke(this);

        public void OnPointerEnter(PointerEventData eventData) => _isHovered = true;

        public void OnPointerExit(PointerEventData eventData) => _isHovered = false;

        private void OnDisable()
        {
            _isHovered = false;
            IsSelected = false;
        }

        private void Update()
        {
            var isMoving = _elapsed < _moveSeconds;
            _elapsed = Mathf.Min(_elapsed + Time.deltaTime, _moveSeconds);

            var canRise = CanBeChosen && _target.Pose != TilePose.FaceDown;
            var wantedRise = !canRise ? 0 : IsSelected ? _selectedRise : _isHovered ? _hoverRise : 0;
            var isRising = !Mathf.Approximately(_rise, wantedRise);
            _rise = Mathf.MoveTowards(_rise, wantedRise, _riseSpeed * Time.deltaTime);

            if (isMoving || isRising) Place(_moveSeconds > 0 ? _elapsed / _moveSeconds : 1);
        }

        private void Place(float progress)
        {
            var eased = Mathf.SmoothStep(0, 1, progress);
            var rotation = Quaternion.Slerp(_startRotation, _target.Rotation, eased);
            var position = Vector3.Lerp(_startPosition, _target.Position, eased);
            position += Vector3.up * (Mathf.Sin(progress * Mathf.PI) * _moveHeight);
            position += rotation * Vector3.up * (_rise * _target.Scale);

            transform.SetLocalPositionAndRotation(position, rotation);
            transform.localScale = Vector3.one * Mathf.Lerp(_startScale, _target.Scale, eased);
            FitTapArea();
        }

        private void FitTapArea()
        {
            var area = new TapArea(_filter.sharedMesh.bounds.size, _rise, _tapAbove, _tapBelow);
            _collider.center = area.Center;
            _collider.size = area.Size;
        }
    }
}
