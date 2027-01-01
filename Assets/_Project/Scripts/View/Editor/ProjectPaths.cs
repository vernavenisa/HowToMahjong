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

        public const string Pacing = Settings + "/Pacing.asset";
        public const string Patterns = Settings + "/HongKongPatterns.asset";
        public const string Glossary = Settings + "/Glossary.asset";
        public const string Course = Settings + "/Course.asset";
        public const string Profiles = Settings + "/Opponents";

        public static string Scene(AppScreen screen) => $"{Scenes}/{screen}.unity";
        public static string Profile(string name) => $"{Profiles}/{name}.asset";
        public static string Material(string name) => $"{Materials}/{name}.mat";
    }
}
