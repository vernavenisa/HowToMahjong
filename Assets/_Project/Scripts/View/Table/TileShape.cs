using System.Collections.Generic;
using UnityEngine;

namespace Mahjong.View
{
    // A rounded tile standing upright with its face towards negative z.
    public sealed class TileShape
    {
        private const int CornerSteps = 5;
        private const int EdgeSteps = 4;
        private const int Corners = 4;
        private const int OutlinePoints = Corners * (CornerSteps + 1);
        private const float QuarterTurn = Mathf.PI / 2;

        private readonly List<Vector3> _vertices = new List<Vector3>();
        private readonly List<Vector3> _normals = new List<Vector3>();
        private readonly List<Vector2> _coordinates = new List<Vector2>();
        private readonly Vector3 _size;
        private readonly float _cornerRadius;
        private readonly float _edgeRadius;

        public IReadOnlyList<Vector3> Vertices => _vertices;
        public IReadOnlyList<Vector3> Normals => _normals;
        public IReadOnlyList<Vector2> Coordinates => _coordinates;
        public IReadOnlyList<int> FaceTriangles { get; }
        public IReadOnlyList<int> BodyTriangles { get; }
        public IReadOnlyList<int> BackTriangles { get; }

        public TileShape(Vector3 size, float cornerRadius, float edgeRadius, float backThickness)
        {
            _size = size;
            _cornerRadius = cornerRadius;
            _edgeRadius = edgeRadius;

            var front = -size.z / 2;
            var back = size.z / 2;
            var seam = back - backThickness;

            FaceTriangles = AddCap(front, Vector3.back);
            BodyTriangles = AddEdge(front, 1, seam);

            var backTriangles = AddEdge(back, -1, seam);
            backTriangles.AddRange(AddCap(back, Vector3.forward));
            BackTriangles = backTriangles;
        }

        private List<int> AddCap(float depth, Vector3 normal)
        {
            var center = AddVertex(new Vector3(0, 0, depth), normal);
            var first = _vertices.Count;
            for (var point = 0; point < OutlinePoints; point++)
            {
                AddVertex(Outline(point, _edgeRadius) + Vector3.forward * depth, normal);
            }

            var triangles = new List<int>();
            for (var point = 0; point < OutlinePoints; point++)
            {
                AddTriangle(triangles, center, first + point, first + (point + 1) % OutlinePoints);
            }

            return triangles;
        }

        // Rounds from the flat end at depth to the straight side, then runs along it to the seam.
        private List<int> AddEdge(float depth, float inward, float seam)
        {
            var triangles = new List<int>();
            for (var step = 0; step <= EdgeSteps; step++)
            {
                var angle = QuarterTurn * step / EdgeSteps;
                var ringDepth = depth + inward * _edgeRadius * (1 - Mathf.Cos(angle));
                AddRing(ringDepth, _edgeRadius * (1 - Mathf.Sin(angle)), Mathf.Sin(angle), -inward * Mathf.Cos(angle));
                if (step > 0) JoinRings(triangles);
            }

            AddRing(seam, 0, 1, 0);
            JoinRings(triangles);
            return triangles;
        }

        private void AddRing(float depth, float inset, float sideways, float lengthways)
        {
            for (var point = 0; point < OutlinePoints; point++)
            {
                AddVertex(Outline(point, inset) + Vector3.forward * depth, Direction(point) * sideways + Vector3.forward * lengthways);
            }
        }

        private void JoinRings(List<int> triangles)
        {
            var second = _vertices.Count - OutlinePoints;
            var first = second - OutlinePoints;
            for (var point = 0; point < OutlinePoints; point++)
            {
                var next = (point + 1) % OutlinePoints;
                AddTriangle(triangles, first + point, second + point, second + next);
                AddTriangle(triangles, first + point, second + next, first + next);
            }
        }

        private void AddTriangle(List<int> triangles, int a, int b, int c)
        {
            var facing = Vector3.Cross(_vertices[b] - _vertices[a], _vertices[c] - _vertices[a]);
            var isOutwards = Vector3.Dot(facing, _normals[a] + _normals[b] + _normals[c]) > 0;
            triangles.Add(a);
            triangles.Add(isOutwards ? b : c);
            triangles.Add(isOutwards ? c : b);
        }

        private int AddVertex(Vector3 position, Vector3 normal)
        {
            _vertices.Add(position);
            _normals.Add(normal.normalized);
            _coordinates.Add(new Vector2(position.x / _size.x + 0.5f, position.y / _size.y + 0.5f));
            return _vertices.Count - 1;
        }

        private Vector3 Outline(int point, float inset)
        {
            var corner = point / (CornerSteps + 1);
            var right = corner == 0 || corner == 3 ? 1 : -1;
            var up = corner < 2 ? 1 : -1;
            var center = new Vector3(right * (_size.x / 2 - _cornerRadius), up * (_size.y / 2 - _cornerRadius));
            return center + Direction(point) * (_cornerRadius - inset);
        }

        private static Vector3 Direction(int point)
        {
            var corner = point / (CornerSteps + 1);
            var angle = QuarterTurn * (corner + (float)(point % (CornerSteps + 1)) / CornerSteps);
            return new Vector3(Mathf.Cos(angle), Mathf.Sin(angle));
        }
    }
}
