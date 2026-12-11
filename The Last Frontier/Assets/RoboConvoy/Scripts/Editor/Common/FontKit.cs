using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace RoboConvoy.Editor
{
    public static class FontKit
    {
        private const string Dir = "Assets/RoboConvoy/Art/Fonts";
        private const string FontPath = Dir + "/LilitaOne-Regular.ttf";
        private const string AssetPath = Dir + "/LilitaOne SDF.asset";
        private const string Charset =
            " !\"#$%&'()*+,-./0123456789:;<=>?@ABCDEFGHIJKLMNOPQRSTUVWXYZ[\\]^_`abcdefghijklmnopqrstuvwxyz{|}~·×";
        private static readonly Color UnderlayColor = new Color(0.063f, 0.082f, 0.133f, 1f);

        private static TMP_FontAsset _font;

        public static TMP_FontAsset Font
        {
            get
            {
                if (_font == null) _font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(AssetPath);
                if (_font == null) _font = CreateFontAsset();
                return _font;
            }
        }

        public static Material Style(Color outline, float width, bool shadow = true)
        {
            var font = Font;
            if (font == null) return null;
            width = Mathf.Clamp(width, 0.26f, 0.32f);
            var key = $"v3_{ColorUtility.ToHtmlStringRGB(outline)}_{Mathf.RoundToInt(width * 100)}{(shadow ? "_s" : "")}";
            var path = $"{Dir}/LilitaOne {key}.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            return mat != null ? mat : CreateMaterial(font, key, path, outline, width, shadow);
        }

        public static void Apply(TMP_Text text, Color outline, float width)
        {
            text.font = Font;
            text.fontStyle = FontStyles.Normal;
            var mat = Style(outline, width);
            if (mat != null) text.fontSharedMaterial = mat;
        }

        private static TMP_FontAsset CreateFontAsset()
        {
            var source = AssetDatabase.LoadAssetAtPath<UnityEngine.Font>(FontPath);
            if (source == null) { Debug.LogError("[RoboConvoy] Font missing: " + FontPath); return null; }
            var font = TMP_FontAsset.CreateFontAsset(source, 96, 12, GlyphRenderMode.SDFAA, 1024, 1024, AtlasPopulationMode.Dynamic);
            font.name = "LilitaOne SDF";
            font.TryAddCharacters(Charset);
            SaveFontAsset(font);
            return font;
        }

        private static void SaveFontAsset(TMP_FontAsset font)
        {
            AssetDatabase.CreateAsset(font, AssetPath);
            font.atlasTexture.name = "LilitaOne Atlas";
            font.material.name = "LilitaOne Material";
            AssetDatabase.AddObjectToAsset(font.atlasTexture, font);
            AssetDatabase.AddObjectToAsset(font.material, font);
            AssetDatabase.SaveAssets();
        }

        private static Material CreateMaterial(TMP_FontAsset font, string key, string path, Color outline, float width, bool shadow)
        {
            var mat = new Material(font.material) { name = "LilitaOne " + key };
            mat.SetFloat(ShaderUtilities.ID_OutlineWidth, width);
            mat.SetColor(ShaderUtilities.ID_OutlineColor, outline);
            mat.SetFloat(ShaderUtilities.ID_FaceDilate, width * 0.7f);
            if (shadow) AddUnderlay(mat, width);
            Directory.CreateDirectory(Dir);
            AssetDatabase.CreateAsset(mat, path);
            return mat;
        }

        private static void AddUnderlay(Material mat, float width)
        {
            mat.EnableKeyword(ShaderUtilities.Keyword_Underlay);
            mat.SetColor(ShaderUtilities.ID_UnderlayColor, UnderlayColor);
            mat.SetFloat(ShaderUtilities.ID_UnderlayOffsetX, 0f);
            mat.SetFloat(ShaderUtilities.ID_UnderlayOffsetY, -0.35f);
            mat.SetFloat(ShaderUtilities.ID_UnderlayDilate, width);
            mat.SetFloat(ShaderUtilities.ID_UnderlaySoftness, 0.1f);
        }
    }
}
