using System.IO;
using UnityEditor;
using UnityEngine;
using static RoboConvoy.Editor.EditorPaths;

namespace RoboConvoy.Editor
{
    internal static class ScenePrefabs
    {
        public static T Save<T>(T component) where T : Component
        {
            Directory.CreateDirectory(UiPrefabsDir);
            PrefabUtility.SaveAsPrefabAssetAndConnect(component.gameObject, PathOf(component.gameObject.name), InteractionMode.AutomatedAction);
            return component;
        }

        public static T Spawn<T>(string name, Transform parent) where T : Component
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PathOf(name));
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            return go.GetComponent<T>();
        }

        private static string PathOf(string name) => $"{UiPrefabsDir}/{name}.prefab";
    }
}
