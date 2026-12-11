using UnityEditor;
using UnityEngine;
using static RoboConvoy.Editor.EditorAssets;
using static RoboConvoy.Editor.EditorPaths;

namespace RoboConvoy.Editor
{
    internal static class SpriteSetBuilder
    {
        public static DirectionalSpriteSet GetOrCreate(string kind, string folder = null)
        {
            var set = LoadOrCreateAsset<DirectionalSpriteSet>($"{ConfigsDir}/{kind}_Directions.asset");
            var frames = LoadDirections(kind, folder ?? ArtDir + "/Convoy/" + kind);
            SerializedRefs.Edit(set, so =>
            {
                SerializedRefs.FillArray(so.FindProperty("frames"), frames);
                so.FindProperty("angleOffset").floatValue = 180f;
                so.FindProperty("clockwise").boolValue = true;
            });
            return set;
        }

        private static Object[] LoadDirections(string kind, string folder)
        {
            var frames = new Object[DirectionalFrame.Count];
            for (var i = 0; i < frames.Length; i++)
            {
                frames[i] = AssetDatabase.LoadAssetAtPath<Sprite>($"{folder}/{kind}_{i:00}.png");
                if (frames[i] == null) Debug.LogWarning($"[RoboConvoy] Missing frame {kind}_{i:00}");
            }
            return frames;
        }
    }
}
