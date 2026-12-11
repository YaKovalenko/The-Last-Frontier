using System.IO;
using UnityEngine;

namespace RoboConvoy.Editor
{
    internal static class QaScreens
    {
        private const int Width = 1080, Height = 1920;

        public static string Out => System.Environment.GetEnvironmentVariable("QA_OUT") ?? "QaShots";

        public static void ShowOnly(string shot, string show, string hide = null)
        {
            if (hide != null) Toggle(hide, false);
            Toggle(show, true);
            Shot(shot);
        }

        public static void Toggle(string name, bool on)
        {
            foreach (var t in Resources.FindObjectsOfTypeAll<Transform>())
                if (t.name == name && t.gameObject.scene.IsValid()) t.gameObject.SetActive(on);
        }

        public static void Shot(string name)
        {
            var cam = Camera.main;
            var rt = new RenderTexture(Width, Height, 24);
            AttachCanvases(cam);
            cam.targetTexture = rt;
            Canvas.ForceUpdateCanvases();
            cam.Render();
            Save(rt, name);
            cam.targetTexture = null;
        }

        private static void AttachCanvases(Camera cam)
        {
            foreach (var c in Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None))
            {
                if (!c.isRootCanvas) continue;
                c.renderMode = RenderMode.ScreenSpaceCamera;
                c.worldCamera = cam;
                c.planeDistance = 1f;
            }
        }

        private static void Save(RenderTexture rt, string name)
        {
            RenderTexture.active = rt;
            var tex = new Texture2D(Width, Height, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, Width, Height), 0, 0);
            File.WriteAllBytes(Path.Combine(Out, name + ".png"), tex.EncodeToPNG());
            RenderTexture.active = null;
        }
    }
}
