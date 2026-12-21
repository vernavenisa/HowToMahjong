using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Mahjong.View.Editor
{
    internal static class TileAssets
    {
        private const float CornerRadius = 0.1f;
        private const float EdgeRadius = 0.05f;
        private const float BackThickness = 0.28f;
        private const float TileSmoothness = 0.2f;
        private const int SheetSize = 2048;
        private const int SharpnessAtAngles = 8;

        private static readonly Color Ivory = new Color(0.985f, 0.965f, 0.905f);
        private static readonly Color Jade = new Color(0.07f, 0.42f, 0.27f);

        public static TileTheme LoadOrCreateTheme(TableMeasurements measurements) =>
            AssetFactory.LoadOrCreate(ProjectPaths.TileTheme, () =>
            {
                var theme = ScriptableObject.CreateInstance<TileTheme>();
                theme.Configure(
                    AssetFactory.LoadOrCreate(ProjectPaths.TileMesh, () => CreateMesh(measurements.TileSize)),
                    AssetFactory.LoadOrCreateMaterial("TileFaces", Color.white, TileSmoothness, LoadSheet(ProjectPaths.PlainFaces)),
                    AssetFactory.LoadOrCreateMaterial("TileFacesLabelled", Color.white, TileSmoothness, LoadSheet(ProjectPaths.LabelledFaces)),
                    AssetFactory.LoadOrCreateMaterial("TileBody", Ivory, TileSmoothness),
                    AssetFactory.LoadOrCreateMaterial("TileBack", Jade, TileSmoothness));
                return theme;
            });

        public static void EnsurePrefab(TileTheme theme)
        {
            if (AssetDatabase.LoadAssetAtPath<TileView>(ProjectPaths.TilePrefab) != null) return;

            System.IO.Directory.CreateDirectory(ProjectPaths.Prefabs);
            var tile = new GameObject("Tile", typeof(MeshFilter), typeof(MeshRenderer), typeof(BoxCollider), typeof(TileView));
            var view = tile.GetComponent<TileView>();
            view.Configure(tile.GetComponent<MeshFilter>(), tile.GetComponent<MeshRenderer>(), tile.GetComponent<BoxCollider>());
            tile.GetComponent<BoxCollider>().size = theme.TileMesh.bounds.size;
            view.SetFace(null, theme.TileMesh, theme.MaterialsFor(true));

            PrefabUtility.SaveAsPrefabAsset(tile, ProjectPaths.TilePrefab);
            Object.DestroyImmediate(tile);
        }

        private static Mesh CreateMesh(Vector3 size)
        {
            var shape = new TileShape(size, CornerRadius, EdgeRadius, BackThickness);
            var mesh = new Mesh
            {
                name = "Tile",
                vertices = shape.Vertices.ToArray(),
                normals = shape.Normals.ToArray(),
                uv = shape.Coordinates.ToArray(),
                subMeshCount = 3
            };
            mesh.SetTriangles(shape.FaceTriangles.ToArray(), 0);
            mesh.SetTriangles(shape.BodyTriangles.ToArray(), 1);
            mesh.SetTriangles(shape.BackTriangles.ToArray(), 2);
            mesh.RecalculateBounds();
            return mesh;
        }

        private static Texture2D LoadSheet(string path)
        {
            if (AssetImporter.GetAtPath(path) is TextureImporter importer && importer.anisoLevel != SharpnessAtAngles)
            {
                importer.anisoLevel = SharpnessAtAngles;
                importer.maxTextureSize = SheetSize;
                importer.mipmapEnabled = true;
                importer.filterMode = FilterMode.Trilinear;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.textureCompression = TextureImporterCompression.CompressedHQ;
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }
    }
}
