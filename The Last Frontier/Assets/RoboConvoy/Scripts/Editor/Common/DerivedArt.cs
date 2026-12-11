using System.IO;
using UnityEditor;
using UnityEngine;
using static RoboConvoy.Editor.EditorPaths;

namespace RoboConvoy.Editor
{
    internal static class DerivedArt
    {
        public const string TooltipPanel = "ftue_tooltip_panel";
        public const string Hand = "tap_hand_soft";
        public const string HandPressed = "tap_hand_pressed_soft";
        private const float HandFade = 0.2f;

        public static void Generate()
        {
            Directory.CreateDirectory(GeneratedArtDir);
            Derive("/UI/Wave3/ftue_tooltip.png", TooltipPanel, Trim);
            Derive("/UI/Wave2/tap_hand.png", Hand, FadeBottom);
            Derive("/UI/Wave3/tap_hand_pressed.png", HandPressed, FadeBottom);
            SetBorder(TooltipPanel, 44);
        }

        public static string PathOf(string name) => $"{GeneratedArtDir}/{name}.png";

        private static void Derive(string source, string name, System.Func<Texture2D, Texture2D> process)
        {
            var path = ArtDir + source;
            if (!File.Exists(path)) return;
            var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            tex.LoadImage(File.ReadAllBytes(path));
            var result = process(tex);
            File.WriteAllBytes(PathOf(name), result.EncodeToPNG());
            Object.DestroyImmediate(tex);
            if (result != tex) Object.DestroyImmediate(result);
            AssetDatabase.ImportAsset(PathOf(name), ImportAssetOptions.ForceUpdate);
        }

        private static Texture2D Trim(Texture2D tex)
        {
            var r = OpaqueBounds(tex);
            var trimmed = new Texture2D(r.width, r.height, TextureFormat.RGBA32, false);
            trimmed.SetPixels(tex.GetPixels(r.x, r.y, r.width, r.height));
            trimmed.Apply();
            return trimmed;
        }

        private static RectInt OpaqueBounds(Texture2D tex)
        {
            var px = tex.GetPixels32();
            int minX = tex.width, minY = tex.height, maxX = 0, maxY = 0;
            for (var i = 0; i < px.Length; i++)
            {
                if (px[i].a < 8) continue;
                int x = i % tex.width, y = i / tex.width;
                (minX, minY, maxX, maxY) = (Mathf.Min(minX, x), Mathf.Min(minY, y), Mathf.Max(maxX, x), Mathf.Max(maxY, y));
            }
            return new RectInt(minX, minY, maxX - minX + 1, maxY - minY + 1);
        }

        private static Texture2D FadeBottom(Texture2D tex)
        {
            var px = tex.GetPixels32();
            var fadeRows = tex.height * HandFade;
            for (var i = 0; i < px.Length; i++)
                px[i].a = (byte)(px[i].a * Mathf.SmoothStep(0f, 1f, (i / tex.width) / fadeRows));
            tex.SetPixels32(px);
            tex.Apply();
            return tex;
        }

        private static void SetBorder(string name, int border)
        {
            if (!(AssetImporter.GetAtPath(PathOf(name)) is TextureImporter importer)) return;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteBorder = new Vector4(border, border, border, border);
            importer.SaveAndReimport();
        }
    }
}
