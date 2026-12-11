using UnityEditor;
using UnityEngine;

namespace RoboConvoy.Editor
{
    internal static class QaConvoyPreview
    {
        private const float LeaderProgress = 0.35f;
        private const int ShownHealthBar = 2;

        public static void Place(LevelDefinition level)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<ConvoyModuleView>(EditorPaths.PrefabsDir + "/ConvoyModule.prefab");
            var path = level.BuildPath();
            var cfg = level.Config;
            for (var i = 0; i < cfg.Modules.Count; i++)
            {
                var distance = path.Length * LeaderProgress - i * cfg.ModuleSpacing;
                if (distance >= 0) Spawn(prefab, cfg, i, path.SamplePosition(distance), path.SampleTangent(distance));
            }
        }

        private static void Spawn(ConvoyModuleView prefab, LevelConfig cfg, int index, Vector2 pos, Vector2 tangent)
        {
            var view = Object.Instantiate(prefab);
            view.transform.position = pos;
            var body = view.GetComponentInChildren<DirectionalSpriteView>();
            body.SetSet(cfg.SpritesFor(cfg.Modules[index]));
            body.SetDirection(tangent);
            body.Renderer.sortingOrder = 1000 - Mathf.RoundToInt(pos.y * 20f);
            var marker = view.transform.Find("WeakMarker");
            if (marker != null) marker.gameObject.SetActive(cfg.Modules[index] == ModuleKind.WeakPoint);
            if (index == ShownHealthBar) view.transform.Find("HealthBar")?.gameObject.SetActive(true);
        }
    }
}
