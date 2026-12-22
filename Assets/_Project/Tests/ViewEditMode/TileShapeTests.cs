using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace Mahjong.View.Tests
{
    public class TileShapeTests
    {
        private const float Tolerance = 0.0001f;

        private static readonly Vector3 Size = new Vector3(1f, 1.35f, 0.75f);
        private static readonly TileShape Shape = new TileShape(Size, 0.1f, 0.05f, 0.3f);

        [Test]
        public void FillsItsSizeExactly()
        {
            Assert.AreEqual(Size.x, Shape.Vertices.Max(vertex => vertex.x) - Shape.Vertices.Min(vertex => vertex.x), Tolerance);
            Assert.AreEqual(Size.y, Shape.Vertices.Max(vertex => vertex.y) - Shape.Vertices.Min(vertex => vertex.y), Tolerance);
            Assert.AreEqual(Size.z, Shape.Vertices.Max(vertex => vertex.z) - Shape.Vertices.Min(vertex => vertex.z), Tolerance);
        }

        [Test]
        public void EveryTriangleFacesOutwards()
        {
            foreach (var triangles in new[] { Shape.FaceTriangles, Shape.BodyTriangles, Shape.BackTriangles })
            {
                Assert.IsNotEmpty(triangles);
                for (var index = 0; index < triangles.Count; index += 3)
                {
                    var a = Shape.Vertices[triangles[index]];
                    var b = Shape.Vertices[triangles[index + 1]];
                    var c = Shape.Vertices[triangles[index + 2]];
                    Assert.Greater(Vector3.Dot(Vector3.Cross(b - a, c - a), Shape.Normals[triangles[index]]), 0);
                }
            }
        }

        [Test]
        public void FaceImageIsUprightAndNotMirrored()
        {
            var face = Shape.FaceTriangles.Distinct().ToArray();
            var right = face.OrderByDescending(index => Shape.Vertices[index].x).First();
            var top = face.OrderByDescending(index => Shape.Vertices[index].y).First();

            Assert.Greater(Shape.Coordinates[right].x, 0.9f);
            Assert.Greater(Shape.Coordinates[top].y, 0.9f);
            Assert.IsTrue(face.All(index => Shape.Normals[index] == Vector3.back));
        }
    }
}
