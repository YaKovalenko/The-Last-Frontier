using UnityEditor;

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
            if (importer.textureType == TextureImporterType.Sprite) return; // keep manual tweaks

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.spritePixelsPerUnit = 256;
            importer.textureCompression = TextureImporterCompression.Compressed;
        }
    }
}
