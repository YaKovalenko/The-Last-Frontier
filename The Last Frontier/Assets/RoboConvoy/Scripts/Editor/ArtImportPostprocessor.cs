using UnityEditor;
using UnityEngine;

namespace RoboConvoy.Editor
{
    /// <summary>Imports every PNG under Assets/RoboConvoy/Art as a single 2D sprite without mipmaps.</summary>
    public sealed class ArtImportPostprocessor : AssetPostprocessor
    {
        public const string ArtRoot = "Assets/RoboConvoy/Art";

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
            if (assetPath.EndsWith("ftue_tooltip.png")) importer.spriteBorder = new Vector4(40f, 40f, 40f, 40f);
            // Screen art is cut from 1080x1920 references and shown 1:1, so keep it crisp.
            importer.textureCompression = assetPath.Contains("/Screens/")
                ? TextureImporterCompression.CompressedHQ
                : TextureImporterCompression.Compressed;
        }
    }
}
