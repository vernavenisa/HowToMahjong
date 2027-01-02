using System;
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

        // In the order the app needs them: the first one opens.
        private static readonly (AppScreen Screen, Action<TableView, TileTheme> AddContents)[] Scenes =
        {
            (AppScreen.Start, StartScene.AddContents),
            (AppScreen.Learn, LearnScene.AddContents),
            (AppScreen.Game, GameScene.AddContents)
        };

        [MenuItem(SetUpMenu)]
        private static void SetUp()
        {
            if (!CanStart() || !HasTextResources()) return;

            var settings = AssetFactory.LoadOrCreate(ProjectPaths.TableSettings, ScriptableObject.CreateInstance<TableSettings>);
            var theme = TileAssets.LoadOrCreateTheme(settings.Measurements);
            TileAssets.EnsurePrefab(theme);
            PlayAssets.EnsureAll();

            if (!Scenes.Any(scene => File.Exists(ProjectPaths.Scene(scene.Screen))))
            {
                UseLandscape();
                SharpenRendering();
            }

            foreach (var (screen, addContents) in Scenes)
            {
                if (!File.Exists(ProjectPaths.Scene(screen))) TableScene.Create(screen, addContents);
            }

            AddToBuild();
            EditorSceneManager.OpenScene(ProjectPaths.Scene(AppScreen.Start));
            AssetDatabase.SaveAssets();

            Debug.Log("The mahjong table is ready. Press Play to open the start page.");
        }

        [MenuItem(RebuildMenu)]
        private static void Rebuild()
        {
            const string question = "This replaces the start, learn and game scenes, tile prefab, materials, opponents, pacing, scoring text, glossary, lessons and table settings. Any changes you made to them will be lost.";
            if (!CanStart() || !EditorUtility.DisplayDialog("Rebuild the table?", question, "Rebuild", "Cancel")) return;

            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var generated = Scenes.Select(scene => ProjectPaths.Scene(scene.Screen)).Concat(new[]
            {
                ProjectPaths.TilePrefab, ProjectPaths.TileTheme, ProjectPaths.TableSettings,
                ProjectPaths.TileMesh, ProjectPaths.Materials, ProjectPaths.Pacing, ProjectPaths.Patterns, ProjectPaths.Glossary, ProjectPaths.Course,
                ProjectPaths.Profiles
            });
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

        private static void AddToBuild()
        {
            var paths = Scenes.Select(scene => ProjectPaths.Scene(scene.Screen)).ToArray();
            var others = EditorBuildSettings.scenes.Where(scene => !paths.Contains(scene.path));
            EditorBuildSettings.scenes = paths.Select(path => new EditorBuildSettingsScene(path, true)).Concat(others).ToArray();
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
