using UnityEditor;
using UnityEngine;
using Zenject;
using static RoboConvoy.Editor.EditorPaths;

namespace RoboConvoy.Editor
{
    internal static class ProjectContextBuilder
    {
        public static void Build()
        {
            var go = new GameObject("ProjectContext");
            var context = go.AddComponent<ProjectContext>();
            var bootstrap = go.AddComponent<AppBootstrap>();
            var installer = go.AddComponent<AppInstaller>();
            SerializedRefs.SetRefs(installer, ("bootstrap", bootstrap), ("audioLibrary", AudioLibraryBuilder.GetOrCreate()));
            context.Installers = new MonoInstaller[] { installer };
            PrefabUtility.SaveAsPrefabAsset(go, ProjectContextPath);
            Object.DestroyImmediate(go);
        }
    }
}
