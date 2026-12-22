using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;

namespace Mahjong.View.Editor
{
    internal static class TableScene
    {
        private const float FeltSmoothness = 0.05f;
        private const float WoodSmoothness = 0.4f;
        private const float LightStrength = 1f;
        private const float ShadowStrength = 0.55f;

        private static readonly Color Felt = new Color(0.10f, 0.36f, 0.25f);
        private static readonly Color CenterFelt = new Color(0.06f, 0.24f, 0.17f);
        private static readonly Color Wood = new Color(0.42f, 0.24f, 0.13f);
        private static readonly Color Room = new Color(0.09f, 0.12f, 0.17f);
        private static readonly Color Daylight = new Color(1f, 0.96f, 0.89f);
        private static readonly Color Ambient = new Color(0.46f, 0.48f, 0.52f);
        private static readonly Vector3 LightAngle = new Vector3(58, -28, 0);

        private static readonly Vector3 FeltCenter = new Vector3(0, -0.25f, -1.2f);
        private static readonly Vector3 FeltSize = new Vector3(30, 0.5f, 21);
        private static readonly Vector3 CenterSize = new Vector3(9.6f, 0.04f, 2.8f);
        private static readonly Color TableText = new Color(0.88f, 0.94f, 0.88f);
        private static readonly Vector3 RoundTextPosition = new Vector3(0, 0.05f, 0.5f);
        private static readonly Vector3 TilesLeftPosition = new Vector3(0, 0.05f, -0.6f);
        private static readonly Vector2 TableTextArea = new Vector2(9, 1.4f);
        private const float RoundTextSize = 10;
        private const float TilesLeftSize = 7;
        private const float RailWidth = 0.9f;
        private const float RailHeight = 0.9f;

        public static void Create()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Opening a scene can unload assets, so they are loaded afterwards.
            var settings = AssetDatabase.LoadAssetAtPath<TableSettings>(ProjectPaths.TableSettings);
            var theme = AssetDatabase.LoadAssetAtPath<TileTheme>(ProjectPaths.TileTheme);
            var tilePrefab = AssetDatabase.LoadAssetAtPath<TileView>(ProjectPaths.TilePrefab);

            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = Ambient;

            AddCamera(settings);
            AddLight();
            var table = AddTable(settings, theme, tilePrefab);
            AddGame(table, theme);

            System.IO.Directory.CreateDirectory(ProjectPaths.Scenes);
            EditorSceneManager.SaveScene(scene, ProjectPaths.GameScene);
            AddToBuild();
        }

        private static void AddGame(TableView table, TileTheme theme)
        {
            var safeArea = InterfaceBuilder.CreateCanvas();
            var canvas = safeArea.parent;
            var glossary = CardBuilder.AddGlossaryCard(canvas, theme, PlayAssets.LoadGlossary());
            var panels = InterfaceBuilder.AddPlayerPanels(safeArea);
            var actionBar = InterfaceBuilder.AddActionBar(safeArea);
            var prompt = InterfaceBuilder.AddPrompt(safeArea);
            CardBuilder.MakeTappable(prompt, glossary);
            var handSummary = ResultsBuilder.AddHandSummary(canvas, theme, glossary);
            var matchSummary = ResultsBuilder.AddMatchSummary(canvas);
            var settings = CardBuilder.AddSettings(canvas, safeArea);
            glossary.transform.SetAsLastSibling();

            var game = new GameObject("Game");
            var human = game.AddComponent<HumanPlayer>();
            human.Configure(table, actionBar, prompt);
            game.AddComponent<MatchController>().Configure(
                PlayAssets.CreateOpponents(), PlayAssets.LoadPacing(), table, human, panels, AddCenterPanel(table.transform),
                PlayAssets.LoadPatterns(), handSummary, matchSummary, settings, glossary);
        }

        private static CenterPanel AddCenterPanel(Transform table)
        {
            var panel = new GameObject("Center Panel").AddComponent<CenterPanel>();
            panel.transform.SetParent(table, false);
            panel.Configure(
                AddTableText("Round", panel.transform, RoundTextPosition, RoundTextSize),
                AddTableText("Tiles Left", panel.transform, TilesLeftPosition, TilesLeftSize));
            return panel;
        }

        private static TMP_Text AddTableText(string name, Transform parent, Vector3 position, float size)
        {
            var text = new GameObject(name).AddComponent<TextMeshPro>();
            text.transform.SetParent(parent, false);
            text.transform.localPosition = position;
            text.transform.localRotation = Quaternion.Euler(90, 0, 0);
            text.rectTransform.sizeDelta = TableTextArea;
            text.fontSize = size;
            text.alignment = TextAlignmentOptions.Center;
            text.color = TableText;
            return text;
        }

        private static void AddCamera(TableSettings settings)
        {
            var cameraObject = new GameObject("Table Camera", typeof(Camera), typeof(AudioListener), typeof(PhysicsRaycaster), typeof(TableCamera)) { tag = "MainCamera" };
            var camera = cameraObject.GetComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Room;
            cameraObject.GetComponent<TableCamera>().Configure(camera, settings);
        }

        private static void AddLight()
        {
            var light = new GameObject("Light").AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = Daylight;
            light.intensity = LightStrength;
            light.shadows = LightShadows.Soft;
            light.shadowStrength = ShadowStrength;
            light.transform.rotation = Quaternion.Euler(LightAngle);
        }

        private static TableView AddTable(TableSettings settings, TileTheme theme, TileView tilePrefab)
        {
            var table = new GameObject("Table").AddComponent<TableView>();
            var parent = table.transform;
            var felt = AssetFactory.LoadOrCreateMaterial("Felt", Felt, FeltSmoothness);
            var centerFelt = AssetFactory.LoadOrCreateMaterial("CenterFelt", CenterFelt, FeltSmoothness);
            var wood = AssetFactory.LoadOrCreateMaterial("Wood", Wood, WoodSmoothness);

            AddBlock("Felt", parent, FeltCenter, FeltSize, felt);
            AddBlock("Center", parent, Vector3.zero, CenterSize, centerFelt);

            var sideways = (FeltSize.x + RailWidth) / 2;
            var lengthways = (FeltSize.z + RailWidth) / 2;
            var longRail = new Vector3(FeltSize.x + 2 * RailWidth, RailHeight, RailWidth);
            var shortRail = new Vector3(RailWidth, RailHeight, FeltSize.z);
            AddBlock("Near Rail", parent, FeltCenter + Vector3.back * lengthways, longRail, wood);
            AddBlock("Far Rail", parent, FeltCenter + Vector3.forward * lengthways, longRail, wood);
            AddBlock("Left Rail", parent, FeltCenter + Vector3.left * sideways, shortRail, wood);
            AddBlock("Right Rail", parent, FeltCenter + Vector3.right * sideways, shortRail, wood);

            var tiles = new GameObject("Tiles").transform;
            tiles.SetParent(parent, false);
            table.Configure(settings, theme, tilePrefab, tiles);
            return table;
        }

        private static void AddBlock(string name, Transform parent, Vector3 position, Vector3 size, Material material)
        {
            var block = GameObject.CreatePrimitive(PrimitiveType.Cube);
            block.name = name;
            Object.DestroyImmediate(block.GetComponent<Collider>());
            block.transform.SetParent(parent, false);
            block.transform.localPosition = position;
            block.transform.localScale = size;
            block.GetComponent<MeshRenderer>().sharedMaterial = material;
        }

        private static void AddToBuild()
        {
            var others = EditorBuildSettings.scenes.Where(scene => scene.path != ProjectPaths.GameScene);
            EditorBuildSettings.scenes = others.Prepend(new EditorBuildSettingsScene(ProjectPaths.GameScene, true)).ToArray();
        }
    }
}
