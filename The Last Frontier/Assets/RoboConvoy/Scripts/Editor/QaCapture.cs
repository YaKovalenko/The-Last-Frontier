using System.IO;
using RoboConvoy;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace RoboConvoy.Editor
{
/// <summary>Regenerates and renders every screen and level to PNG (menu RoboConvoy > QA, or batchmode -executeMethod RoboConvoy.Editor.QaCapture.Run). Logs balance stats per level.</summary>
public static class QaCapture
{
    static string Out => System.Environment.GetEnvironmentVariable("QA_OUT") ?? "QaShots";

    [MenuItem("RoboConvoy/QA/Capture Screens And Levels")]
    public static void Run()
    {
        ProjectSetupTool.Generate();
        Directory.CreateDirectory(Out);

        EditorSceneManager.OpenScene("Assets/RoboConvoy/Scenes/MainMenu.unity");
        Shot("menu");
        Toggle("SettingsPanel", true); Toggle("MainMenu", false); Shot("settings");

        var catalog = AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/RoboConvoy/Configs/LevelCatalog.asset");
        for (var i = 0; i < catalog.Count; i++)
        {
            EditorSceneManager.OpenScene("Assets/RoboConvoy/Scenes/Gameplay.unity");
            var level = Object.Instantiate(catalog.Get(i));
            Robots(level);
            Shot($"level{i + 1}");
            if (i > 0) continue;
            Toggle("Ftue", true); Shot("ftue");
            Toggle("Ftue", false); Toggle("Banner", true); Shot("banner");
            Toggle("Banner", false); Toggle("PausePanel", true); Shot("pause");
            Toggle("PausePanel", false); Toggle("ResultPanel", true); Toggle("Defeat", false); Shot("victory");
            Toggle("Victory", false); Toggle("Defeat", true); Shot("defeat");
        }
        foreach (var l in catalog.Levels)
        {
            var p = l.BuildPath(); var c = l.Config;
            var hp = 0; foreach (var m in c.Modules) hp += c.HpFor(m);
            Debug.Log($"[QA] {l.name}: path {p.Length:F1}u, speed {p.Length / c.LeaderTravelTime:F2}u/s, last module arrives {(p.Length + (c.Modules.Count - 1) * c.ModuleSpacing) / (p.Length / c.LeaderTravelTime):F0}s, total HP {hp}, pure fire time {hp / (c.FireRate * c.ProjectileDamage):F1}s");
        }
        Debug.Log("[QA] done: " + System.IO.Path.GetFullPath(Out));
        EditorSceneManager.OpenScene("Assets/RoboConvoy/Scenes/Bootstrap.unity");
    }

    static void Robots(LevelDefinition level)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<ConvoyModuleView>("Assets/RoboConvoy/Prefabs/ConvoyModule.prefab");
        var path = level.BuildPath();
        var cfg = level.Config;
        for (var i = 0; i < cfg.Modules.Count; i++)
        {
            var d = path.Length * 0.35f - i * cfg.ModuleSpacing;
            if (d < 0) continue;
            var pos = path.SamplePosition(d);
            var tan = path.SampleTangent(d);
            var v = Object.Instantiate(prefab);
            v.transform.position = pos;
            var body = v.GetComponentInChildren<DirectionalSpriteView>();
            body.SetSet(cfg.SpritesFor(cfg.Modules[i]));
            body.SetDirection(tan);
            body.Renderer.sortingOrder = 1000 - Mathf.RoundToInt(pos.y * 20f);
            var marker = v.transform.Find("WeakMarker");
            if (marker != null) marker.gameObject.SetActive(cfg.Modules[i] == ModuleKind.WeakPoint);
            if (i == 2) v.transform.Find("HealthBar")?.gameObject.SetActive(true);
        }
    }

    static void Toggle(string name, bool on)
    {
        foreach (var t in Resources.FindObjectsOfTypeAll<Transform>())
            if (t.name == name && t.gameObject.scene.IsValid()) t.gameObject.SetActive(on);
    }

    static void Shot(string name)
    {
        var cam = Camera.main;
        var rt = new RenderTexture(1080, 1920, 24);
        foreach (var c in Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None))
        {
            if (!c.isRootCanvas) continue;
            c.renderMode = RenderMode.ScreenSpaceCamera;
            c.worldCamera = cam;
            c.planeDistance = 1f;
        }
        cam.targetTexture = rt;
        Canvas.ForceUpdateCanvases();
        cam.Render();
        RenderTexture.active = rt;
        var tex = new Texture2D(1080, 1920, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, 1080, 1920), 0, 0);
        File.WriteAllBytes(Path.Combine(Out, name + ".png"), tex.EncodeToPNG());
        cam.targetTexture = null;
        RenderTexture.active = null;
    }
}
}
