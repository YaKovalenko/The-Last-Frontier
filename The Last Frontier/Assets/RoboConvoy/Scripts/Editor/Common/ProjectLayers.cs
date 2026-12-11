using UnityEditor;
using UnityEngine;

namespace RoboConvoy.Editor
{
    internal static class ProjectLayers
    {
        public const string Enemy = "Enemy";
        private const int FirstUserLayer = 8;

        public static int Ensure(string layerName)
        {
            var existing = LayerMask.NameToLayer(layerName);
            if (existing >= 0) return existing;
            var tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            var layers = tagManager.FindProperty("layers");
            var slot = FreeSlot(layers);
            if (slot < 0) { Debug.LogError("[RoboConvoy] No free user layer for " + layerName); return 0; }
            layers.GetArrayElementAtIndex(slot).stringValue = layerName;
            tagManager.ApplyModifiedPropertiesWithoutUndo();
            return slot;
        }

        private static int FreeSlot(SerializedProperty layers)
        {
            for (var i = FirstUserLayer; i < layers.arraySize; i++)
                if (string.IsNullOrEmpty(layers.GetArrayElementAtIndex(i).stringValue)) return i;
            return -1;
        }
    }
}
