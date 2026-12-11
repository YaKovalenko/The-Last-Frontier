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

        private static TMP_FontAsset _font;

        public static TMP_FontAsset Font
        {
            get
            {
                if (_font != null) return _font;
                _font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(AssetPath);
                if (_font != null) return _font;

                var source = AssetDatabase.LoadAssetAtPath<UnityEngine.Font>(FontPath);
                if (source == null) { Debug.LogError("[RoboConvoy] Font missing: " + FontPath); return null; }
                _font = TMP_FontAsset.CreateFontAsset(source, 96, 12, GlyphRenderMode.SDFAA, 1024, 1024,
                    AtlasPopulationMode.Dynamic);
                _font.name = "LilitaOne SDF";
                _font.TryAddCharacters(Charset);
                AssetDatabase.CreateAsset(_font, AssetPath);
                _font.atlasTexture.name = "LilitaOne Atlas";
                _font.material.name = "LilitaOne Material";
                AssetDatabase.AddObjectToAsset(_font.atlasTexture, _font);
                AssetDatabase.AddObjectToAsset(_font.material, _font);
                AssetDatabase.SaveAssets();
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
            if (mat != null) return mat;

            mat = new Material(font.material) { name = "LilitaOne " + key };
            mat.SetFloat(ShaderUtilities.ID_OutlineWidth, width);
            mat.SetColor(ShaderUtilities.ID_OutlineColor, outline);
            mat.SetFloat(ShaderUtilities.ID_FaceDilate, width * 0.7f);
            if (shadow)
            {
                mat.EnableKeyword(ShaderUtilities.Keyword_Underlay);
                var c = new Color(0.063f, 0.082f, 0.133f, 1f);
                mat.SetColor(ShaderUtilities.ID_UnderlayColor, c);
                mat.SetFloat(ShaderUtilities.ID_UnderlayOffsetX, 0f);
                mat.SetFloat(ShaderUtilities.ID_UnderlayOffsetY, -0.35f);
                mat.SetFloat(ShaderUtilities.ID_UnderlayDilate, width);
                mat.SetFloat(ShaderUtilities.ID_UnderlaySoftness, 0.1f);
            }
            Directory.CreateDirectory(Dir);
            AssetDatabase.CreateAsset(mat, path);
            return mat;
        }

        public static void Apply(TMP_Text text, Color outline, float width)
        {
            text.font = Font;
            text.fontStyle = FontStyles.Normal;
            var mat = Style(outline, width);
            if (mat != null) text.fontSharedMaterial = mat;
        }
    }
}
