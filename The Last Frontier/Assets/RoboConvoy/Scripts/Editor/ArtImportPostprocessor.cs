using UnityEditor;
using UnityEngine;

namespace RoboConvoy.Editor
{
    /// <summary>Imports every PNG under Assets/RoboConvoy/Art as a single 2D sprite without mipmaps.</summary>
    public sealed class ArtImportPostprocessor : AssetPostprocessor
    {
        public const string ArtRoot = "Assets/RoboConvoy/Art";

        /// <summary>UI kit pieces that stretch (9-slice), border in source pixels.</summary>
        private static readonly System.Collections.Generic.Dictionary<string, float> UiKitBorders = new System.Collections.Generic.Dictionary<string, float>
        {
            { "panel_main", 95 }, { "panel_row", 40 }, { "panel_level_select", 70 }, { "panel_hud_level", 40 },
            { "btn_big_yellow", 85 }, { "btn_big_yellow_pressed", 85 }, { "btn_big_red", 85 }, { "btn_big_red_pressed", 85 },
            { "btn_square_blue", 55 }, { "btn_square_blue_pressed", 55 },
            { "progress_track", 46 }, { "slider_track", 45 }, { "slider_fill", 30 },
        };

        private void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(ArtRoot)) return;
            var importer = (TextureImporter)assetImporter;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.spritePixelsPerUnit = 256;
            // The road texture repeats along the LineRenderer, so it must wrap.
            importer.wrapMode = System.IO.Path.GetFileName(assetPath).StartsWith("road_tile") ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
            // 9-slice panels: corners stay crisp when stretched.
            var name = System.IO.Path.GetFileNameWithoutExtension(assetPath);
            if (assetPath.Contains("/UI/Wave4/") && UiKitBorders.TryGetValue(name, out var b)) importer.spriteBorder = new Vector4(b, b, b, b);
            if (assetPath.EndsWith("ftue_tooltip.png")) importer.spriteBorder = new Vector4(40f, 40f, 40f, 40f);
            // Screen art is cut from 1080x1920 references and shown 1:1, so keep it crisp.
            importer.textureCompression = assetPath.Contains("/Screens/") || assetPath.Contains("/UI/Wave4/")
                ? TextureImporterCompression.CompressedHQ
                : TextureImporterCompression.Compressed;
        }
    }
}
