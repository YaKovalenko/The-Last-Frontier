using System.IO;
using UnityEditor;
using UnityEngine;
using static RoboConvoy.Editor.EditorPaths;

namespace RoboConvoy.Editor
{
    internal static class EditorAssets
    {
        public static Material SpriteMaterial => AssetDatabase.GetBuiltinExtraResource<Material>("Sprites-Default.mat");

        public static Sprite LoadSprite(string artPath) => AssetDatabase.LoadAssetAtPath<Sprite>(ArtDir + artPath);

        public static Sprite[] LoadFrames(string artPrefix, int count)
        {
            var frames = new Sprite[count];
            for (var i = 0; i < count; i++) frames[i] = LoadSprite($"{artPrefix}_{i:00}.png");
            return frames;
        }

        public static Sprite Kit(string art)
        {
            var sprite = LoadSprite(KitArt + art);
            if (sprite == null) Debug.LogWarning($"[RoboConvoy] Sprite not found: {ArtDir}{KitArt}{art}");
            return sprite;
        }

        public static Sprite GeneratedSprite(string name) =>
            AssetDatabase.LoadAssetAtPath<Sprite>($"{GeneratedArtDir}/{name}.png");

        public static Material ParticleMaterial(string name, string texturePath)
        {
            Directory.CreateDirectory(MaterialsDir);
            var path = $"{MaterialsDir}/{name}.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat != null) return mat;
            mat = new Material(Shader.Find("Sprites/Default")) { mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath) };
            AssetDatabase.CreateAsset(mat, path);
            return mat;
        }

        public static T LoadOrCreateAsset<T>(string path) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null) return asset;
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        public static T SavePrefab<T>(GameObject go, string path) where T : Component
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            var prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
            Object.DestroyImmediate(go);
            return prefab.GetComponent<T>();
        }
    }
}
