namespace Mahjong.View.Editor
{
    internal static class ProjectPaths
    {
        public const string PlainFaces = "Assets/_Project/Art/Tiles/TileFaces.png";
        public const string LabelledFaces = "Assets/_Project/Art/Tiles/TileFacesLabelled.png";

        public const string Materials = "Assets/_Project/Art/Materials";
        public const string Meshes = "Assets/_Project/Art/Meshes";
        public const string Prefabs = "Assets/_Project/Prefabs";
        public const string Settings = "Assets/_Project/Settings";
        public const string Scenes = "Assets/_Project/Scenes";

        public const string TileMesh = Meshes + "/Tile.asset";
        public const string TilePrefab = Prefabs + "/Tile.prefab";
        public const string TableSettings = Settings + "/TableSettings.asset";
        public const string TileTheme = Settings + "/TileTheme.asset";
        public const string GameScene = Scenes + "/Game.unity";

        public static string Material(string name) => $"{Materials}/{name}.mat";
    }
}
