using System.Collections.Generic;
using System.Linq;
using Mahjong.Model;
using UnityEngine;

namespace Mahjong.View
{
    // One mesh per face, shared by every tile that shows it.
    public sealed class TileMeshes
    {
        private readonly TileTheme _theme;
        private readonly Dictionary<int, Mesh> _meshes = new Dictionary<int, Mesh>();

        public TileMeshes(TileTheme theme)
        {
            _theme = theme;
        }

        public Mesh For(Tile? tile)
        {
            var cell = tile.HasValue ? TileFaces.IndexOf(tile.Value.Kind) : _theme.BlankCell;
            if (!_meshes.TryGetValue(cell, out var mesh))
            {
                mesh = Create(cell);
                _meshes.Add(cell, mesh);
            }

            return mesh;
        }

        public void Clear()
        {
            foreach (var mesh in _meshes.Values) Object.Destroy(mesh);
            _meshes.Clear();
        }

        private Mesh Create(int cell)
        {
            var area = _theme.AreaOf(cell);
            var mesh = Object.Instantiate(_theme.TileMesh);
            mesh.name = $"Tile face {cell}";
            mesh.uv = mesh.uv.Select(point => area.position + Vector2.Scale(point, area.size)).ToArray();
            return mesh;
        }
    }
}
