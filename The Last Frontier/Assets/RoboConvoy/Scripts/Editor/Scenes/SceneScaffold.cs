using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Zenject;
using static RoboConvoy.Editor.EditorPaths;
using static RoboConvoy.Editor.ReferenceScreen;
using static RoboConvoy.Editor.UiPalette;

namespace RoboConvoy.Editor
{
    internal static class SceneScaffold
    {
        public static Scene NewEmptyScene() => EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        public static string Save(Scene scene, string name)
        {
            var path = ScenePath(name);
            EditorSceneManager.SaveScene(scene, path);
            return path;
        }

        public static T AddSceneContext<T>() where T : MonoInstaller
        {
            var go = new GameObject("SceneContext");
            var context = go.AddComponent<SceneContext>();
            var installer = go.AddComponent<T>();
            context.Installers = new MonoInstaller[] { installer };
            return installer;
        }

        public static Camera CreateCamera()
        {
            var go = new GameObject("Main Camera") { tag = "MainCamera" };
            var cam = go.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 10f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Sand;
            go.transform.position = new Vector3(0, 0, -10);
            return cam;
        }

        public static void CreateEventSystem()
        {
            var go = new GameObject("EventSystem");
            go.AddComponent<EventSystem>();
            go.AddComponent<InputSystemUIInputModule>();
        }

        public static RectTransform CreateCanvas()
        {
            var go = new GameObject("Canvas", typeof(RectTransform));
            go.AddComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            ConfigureScaler(go.AddComponent<CanvasScaler>());
            go.AddComponent<GraphicRaycaster>();
            return (RectTransform)go.transform;
        }

        private static void ConfigureScaler(CanvasScaler scaler)
        {
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(RefWidth, RefHeight);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            scaler.matchWidthOrHeight = 0f;
        }
    }
}
