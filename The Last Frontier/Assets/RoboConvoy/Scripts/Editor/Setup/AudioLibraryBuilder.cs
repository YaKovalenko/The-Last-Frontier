using UnityEditor;
using UnityEngine;
using static RoboConvoy.Editor.EditorAssets;
using static RoboConvoy.Editor.EditorPaths;

namespace RoboConvoy.Editor
{
    internal static class AudioLibraryBuilder
    {
        public static AudioLibrary GetOrCreate()
        {
            var library = LoadOrCreateAsset<AudioLibrary>(AudioDir + "/AudioLibrary.asset");
            SerializedRefs.SetArray(library, "clips", LoadClips());
            return library;
        }

        private static Object[] LoadClips()
        {
            var guids = AssetDatabase.FindAssets("t:AudioClip", new[] { AudioDir });
            var clips = new Object[guids.Length];
            for (var i = 0; i < guids.Length; i++)
                clips[i] = AssetDatabase.LoadAssetAtPath<AudioClip>(AssetDatabase.GUIDToAssetPath(guids[i]));
            return clips;
        }
    }
}
