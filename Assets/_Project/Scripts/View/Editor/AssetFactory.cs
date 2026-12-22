using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Mahjong.View.Editor
{
    // Loads an asset, creating it only when it does not exist yet.
    internal static class AssetFactory
    {
        private const string LitShader = "Universal Render Pipeline/Lit";
        private const string BaseMap = "_BaseMap";
        private const string BaseColor = "_BaseColor";
        private const string Smoothness = "_Smoothness";
        private const string SpecularHighlights = "_SpecularHighlights";
        private const string HighlightsOff = "_SPECULARHIGHLIGHTS_OFF";

        public static T LoadOrCreate<T>(string path, Func<T> create) where T : Object
        {
            var existing = AssetDatabase.LoadAssetAtPath<T>(path);
            if (existing != null) return existing;

            Directory.CreateDirectory(Path.GetDirectoryName(path));
            var asset = create();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        public static Material LoadOrCreateMaterial(string name, Color color, float smoothness, Texture texture = null) =>
            LoadOrCreate(ProjectPaths.Material(name), () =>
            {
                var material = new Material(Shader.Find(LitShader));
                material.SetColor(BaseColor, color);
                material.SetFloat(Smoothness, smoothness);
                material.SetFloat(SpecularHighlights, 0);
                material.EnableKeyword(HighlightsOff);
                if (texture != null) material.SetTexture(BaseMap, texture);
                return material;
            });
    }
}
