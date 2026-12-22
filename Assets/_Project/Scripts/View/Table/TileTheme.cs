using UnityEngine;

namespace Mahjong.View
{
    [CreateAssetMenu(menuName = "Mahjong/Tile Theme")]
    public sealed class TileTheme : ScriptableObject
    {
        [SerializeField, Tooltip("A tile standing upright, face towards negative z. Its three materials are face, body and back.")]
        private Mesh _tileMesh;
        [SerializeField] private Material _plainFaces;
        [SerializeField] private Material _labelledFaces;
        [SerializeField] private Material _body;
        [SerializeField] private Material _back;

        [Header("Face sheet")]
        [SerializeField] private Vector2 _sheetSize = new Vector2(2048, 2048);
        [SerializeField] private Vector2 _cellSize = new Vector2(256, 340);
        [SerializeField] private int _blankCell = 47;

        public Mesh TileMesh => _tileMesh;
        public int BlankCell => _blankCell;

        internal void Configure(Mesh tileMesh, Material plainFaces, Material labelledFaces, Material body, Material back)
        {
            _tileMesh = tileMesh;
            _plainFaces = plainFaces;
            _labelledFaces = labelledFaces;
            _body = body;
            _back = back;
        }

        public float FaceAspect => _cellSize.x / _cellSize.y;

        public Texture FaceSheet(bool showLabels) => (showLabels ? _labelledFaces : _plainFaces).mainTexture;

        public Material[] MaterialsFor(bool showLabels) => new[] { showLabels ? _labelledFaces : _plainFaces, _body, _back };

        public Rect AreaOf(int cell)
        {
            var columns = Mathf.FloorToInt(_sheetSize.x / _cellSize.x);
            var scale = new Vector2(_cellSize.x / _sheetSize.x, _cellSize.y / _sheetSize.y);
            var row = cell / columns;
            return new Rect(cell % columns * scale.x, 1 - (row + 1) * scale.y, scale.x, scale.y);
        }
    }
}
