using Mahjong.AI;
using UnityEditor;
using UnityEngine;

namespace Mahjong.View.Editor
{
    internal static class PlayAssets
    {
        private const string Beginner = "Beginner";
        private const string Casual = "Casual";
        private const string Experienced = "Experienced";

        public static void EnsureAll()
        {
            AssetFactory.LoadOrCreate(ProjectPaths.Pacing, ScriptableObject.CreateInstance<PacingSettings>);
            AssetFactory.LoadOrCreate(ProjectPaths.Patterns, CreatePatternGuide);
            AssetFactory.LoadOrCreate(ProjectPaths.Glossary, CreateGlossary);
            AssetFactory.LoadOrCreate(ProjectPaths.Course, CreateCourse);
            EnsureProfile(Beginner, AiProfiles.Beginner);
            EnsureProfile(Casual, AiProfiles.Casual);
            EnsureProfile(Experienced, AiProfiles.Experienced);
        }

        public static PacingSettings LoadPacing() => AssetDatabase.LoadAssetAtPath<PacingSettings>(ProjectPaths.Pacing);

        public static PatternGuideAsset LoadPatterns() => AssetDatabase.LoadAssetAtPath<PatternGuideAsset>(ProjectPaths.Patterns);

        public static GlossaryAsset LoadGlossary() => AssetDatabase.LoadAssetAtPath<GlossaryAsset>(ProjectPaths.Glossary);

        public static CourseAsset LoadCourse() => AssetDatabase.LoadAssetAtPath<CourseAsset>(ProjectPaths.Course);

        public static Opponent[] CreateOpponents()
        {
            var beginner = AssetDatabase.LoadAssetAtPath<AiProfileAsset>(ProjectPaths.Profile(Beginner));
            return new[] { new Opponent("Mei", beginner), new Opponent("Kai", beginner), new Opponent("Lin", beginner) };
        }

        private static PatternGuideAsset CreatePatternGuide()
        {
            var guide = ScriptableObject.CreateInstance<PatternGuideAsset>();
            guide.Configure(HongKongPatternText.Entries);
            return guide;
        }

        private static GlossaryAsset CreateGlossary()
        {
            var glossary = ScriptableObject.CreateInstance<GlossaryAsset>();
            glossary.Configure(GlossaryText.Entries);
            return glossary;
        }

        private static CourseAsset CreateCourse()
        {
            var course = ScriptableObject.CreateInstance<CourseAsset>();
            course.Configure(CourseText.Parts);
            return course;
        }

        private static void EnsureProfile(string name, AiProfile profile) =>
            AssetFactory.LoadOrCreate(ProjectPaths.Profile(name), () =>
            {
                var asset = ScriptableObject.CreateInstance<AiProfileAsset>();
                asset.Configure(name, profile);
                return asset;
            });
    }
}
