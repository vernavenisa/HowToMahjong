using UnityEngine;

namespace Mahjong.View
{
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public sealed class TileView : MonoBehaviour
    {
        [SerializeField] private MeshFilter _filter;
        [SerializeField] private MeshRenderer _renderer;

        internal void Configure(MeshFilter filter, MeshRenderer tileRenderer)
        {
            _filter = filter;
            _renderer = tileRenderer;
        }

        public void SetFace(Mesh mesh, Material[] materials)
        {
            _filter.sharedMesh = mesh;
            _renderer.sharedMaterials = materials;
        }

        public void PlaceAt(TileSlot slot)
        {
            transform.SetLocalPositionAndRotation(slot.Position, slot.Rotation);
            transform.localScale = Vector3.one * slot.Scale;
        }
    }
}
