using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using static RoboConvoy.Editor.EditorPaths;
using Object = UnityEngine.Object;

namespace RoboConvoy.Editor
{
    internal static class GeneratedTextures
    {
        public static void Generate()
        {
            Directory.CreateDirectory(GeneratedArtDir);
            Write("soft_circle", 64, d => Mathf.Clamp01(1f - d) * Mathf.Clamp01(1f - d));
            Write("ring", 128, d => Mathf.Clamp01(1f - Mathf.Abs(d - 0.85f) / 0.12f));
            Write("white", 8, d => 1f);
            Write("vignette", 256, d => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.55f, 1.15f, d)));
            AssetDatabase.ImportAsset(GeneratedArtDir, ImportAssetOptions.ImportRecursive | ImportAssetOptions.ForceUpdate);
        }

        private static void Write(string name, int size, Func<float, float> alphaByRadius)
        {
            var path = $"{GeneratedArtDir}/{name}.png";
            if (File.Exists(path)) return;
            var tex = Paint(size, alphaByRadius);
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
        }

        private static Texture2D Paint(int size, Func<float, float> alphaByRadius)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var c = (size - 1) * 0.5f;
            for (var y = 0; y < size; y++)
                for (var x = 0; x < size; x++)
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, alphaByRadius(Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c)) / c)));
            return tex;
        }
    }
}
