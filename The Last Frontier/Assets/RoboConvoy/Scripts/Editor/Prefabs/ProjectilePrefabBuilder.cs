using UnityEngine;
using static RoboConvoy.Editor.EditorAssets;
using static RoboConvoy.Editor.EditorPaths;
using static RoboConvoy.Editor.ReferenceScreen;
using static RoboConvoy.Editor.SerializedRefs;
using static RoboConvoy.Editor.WorldLayout;

namespace RoboConvoy.Editor
{
    internal static class ProjectilePrefabBuilder
    {
        public static Projectile Build()
        {
            var go = new GameObject("Projectile");
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = LoadSprite("/VFX/Gen/projectile.png");
            sr.sortingOrder = OrderProjectile;
            if (sr.sprite != null) go.transform.localScale = Vector3.one * (30f / PixelsPerUnit / sr.sprite.bounds.size.x);
            var trail = AddTrail(go.transform);
            SetRefs(go.AddComponent<Projectile>(), ("trail", trail));
            return SavePrefab<Projectile>(go, PrefabsDir + "/Projectile.prefab");
        }

        private static TrailRenderer AddTrail(Transform parent)
        {
            var trail = NewChild("Trail", parent).AddComponent<TrailRenderer>();
            trail.time = 0.08f;
            trail.widthMultiplier = 0.14f;
            trail.sharedMaterial = SpriteMaterial;
            trail.startColor = new Color(1f, 0.85f, 0.3f, 0.9f);
            trail.endColor = new Color(1f, 0.55f, 0.1f, 0f);
            trail.sortingOrder = OrderProjectile - 1;
            return trail;
        }
    }
}
