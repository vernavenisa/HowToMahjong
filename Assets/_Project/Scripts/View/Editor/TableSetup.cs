using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Mahjong.View.Editor
{
    internal static class TableSetup
    {
        private const string SetUpMenu = "Mahjong/Set Up Table";
        private const string RebuildMenu = "Mahjong/Rebuild Table...";
        private const string TextSettingsFilter = "t:TMP_Settings";
        private const int SmoothEdgeSamples = 4;

        [MenuItem(SetUpMenu)]
        private static void SetUp()
        {
            if (!CanStart() || !HasTextResources()) return;

            var settings = AssetFactory.LoadOrCreate(ProjectPaths.TableSettings, ScriptableObject.CreateInstance<TableSettings>);
            var theme = TileAssets.LoadOrCreateTheme(settings.Measurements);
            TileAssets.EnsurePrefab(theme);
            PlayAssets.EnsureAll();

            if (File.Exists(ProjectPaths.GameScene))
            {
                EditorSceneManager.OpenScene(ProjectPaths.GameScene);
            }
            else
            {
                UseLandscape();
                SharpenRendering();
                TableScene.Create();
            }

            AssetDatabase.SaveAssets();

            Debug.Log("The mahjong table is ready. Press Play to start a match.");
        }

        [MenuItem(RebuildMenu)]
        private static void Rebuild()
        {
            const string question = "This replaces the table scene, tile prefab, materials, opponents, pacing, scoring text, glossary and table settings. Any changes you made to them will be lost.";
            if (!CanStart() || !EditorUtility.DisplayDialog("Rebuild the table?", question, "Rebuild", "Cancel")) return;

            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var generated = new[]
            {
                ProjectPaths.GameScene, ProjectPaths.TilePrefab, ProjectPaths.TileTheme, ProjectPaths.TableSettings,
                ProjectPaths.TileMesh, ProjectPaths.Materials, ProjectPaths.Pacing, ProjectPaths.Patterns, ProjectPaths.Glossary, ProjectPaths.Profiles
            };
            foreach (var path in generated) AssetDatabase.DeleteAsset(path);
            SetUp();
        }

        private static bool CanStart()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogWarning("Stop Play mode before setting up the table.");
                return false;
            }

            if (!File.Exists(ProjectPaths.PlainFaces) || !File.Exists(ProjectPaths.LabelledFaces))
            {
                Debug.LogError($"The tile images are missing from {Path.GetDirectoryName(ProjectPaths.PlainFaces)}.");
                return false;
            }

            return EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();
        }

        // Text needs TextMeshPro's own resources. They are imported once, then setup carries on by itself.
        private static bool HasTextResources()
        {
            if (AssetDatabase.FindAssets(TextSettingsFilter).Length > 0) return true;

            AssetDatabase.importPackageCompleted += ContinueAfterImport;
            AssetDatabase.importPackageCancelled += StopWaiting;
            AssetDatabase.importPackageFailed += ReportFailedImport;
            TMP_PackageResourceImporter.ImportResources(true, false, false);
            return false;
        }

        private static void ContinueAfterImport(string packageName)
        {
            StopWaiting(packageName);
            EditorApplication.delayCall += SetUp;
        }

        private static void ReportFailedImport(string packageName, string error)
        {
            StopWaiting(packageName);
            Debug.LogError($"The text resources could not be imported: {error}");
        }

        private static void StopWaiting(string packageName)
        {
            AssetDatabase.importPackageCompleted -= ContinueAfterImport;
            AssetDatabase.importPackageCancelled -= StopWaiting;
            AssetDatabase.importPackageFailed -= ReportFailedImport;
        }

        private static void UseLandscape()
        {
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        }

        // Small tile faces need full resolution and smoothed edges.
        private static void SharpenRendering()
        {
            var pipelines = Enumerable.Range(0, QualitySettings.count)
                .Select(QualitySettings.GetRenderPipelineAssetAt)
                .OfType<UniversalRenderPipelineAsset>()
                .Distinct();
            foreach (var pipeline in pipelines)
            {
                pipeline.renderScale = 1;
                pipeline.msaaSampleCount = SmoothEdgeSamples;
                EditorUtility.SetDirty(pipeline);
            }
        }
    }
}
