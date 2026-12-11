using UnityEditor;
using static RoboConvoy.Editor.EditorAssets;
using static RoboConvoy.Editor.EditorPaths;

namespace RoboConvoy.Editor
{
    internal static class LevelCatalogBuilder
    {
        public static LevelCatalog GetOrCreate()
        {
            var catalog = LoadOrCreateAsset<LevelCatalog>(CatalogPath);
            var so = new SerializedObject(catalog);
            var levels = so.FindProperty("levels");
            RemoveMissing(levels);
            if (levels.arraySize == 0) Append(levels, Level01Builder.GetOrCreate());
            EnsureListed(levels, Level02Builder.GetOrCreate());
            EnsureListed(levels, Level03Builder.GetOrCreate());
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(catalog);
            return catalog;
        }

        public static void Append(SerializedProperty levels, UnityEngine.Object level)
        {
            levels.arraySize++;
            levels.GetArrayElementAtIndex(levels.arraySize - 1).objectReferenceValue = level;
        }

        private static void RemoveMissing(SerializedProperty levels)
        {
            for (var i = levels.arraySize - 1; i >= 0; i--)
                if (levels.GetArrayElementAtIndex(i).objectReferenceValue == null) levels.DeleteArrayElementAtIndex(i);
        }

        private static void EnsureListed(SerializedProperty levels, LevelDefinition level)
        {
            for (var i = 0; i < levels.arraySize; i++)
                if (levels.GetArrayElementAtIndex(i).objectReferenceValue == level) return;
            Append(levels, level);
        }
    }
}
