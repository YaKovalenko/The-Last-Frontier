using System.IO;
using UnityEngine;
using static RoboConvoy.Editor.EditorAssets;
using static RoboConvoy.Editor.EditorPaths;
using static RoboConvoy.Editor.ReferenceScreen;
using static RoboConvoy.Editor.SerializedRefs;
using static RoboConvoy.Editor.WorldLayout;

namespace RoboConvoy.Editor
{
    internal static class ModulePrefabBuilder
    {
        private static readonly Color ShadowColor = new Color(0.15f, 0.1f, 0.05f, 0.35f);

        public static ConvoyModuleView Build()
        {
            Directory.CreateDirectory(PrefabsDir);
            var go = new GameObject("ConvoyModule") { layer = ProjectLayers.Ensure(ProjectLayers.Enemy) };
            var shadow = AddShadow(go.transform);
            var body = AddBody(go.transform);
            var marker = AddWeakMarker(go.transform);
            var hitbox = AddHitbox(go);
            var (hpRoot, hpFill) = HealthBarBuilder.Build(go.transform);
            SetRefs(go.AddComponent<ConvoyModuleView>(), ("body", body), ("shadow", shadow), ("hitbox", hitbox), ("weakMarker", marker),
                ("hpRoot", hpRoot), ("hpFill", hpFill));
            return SavePrefab<ConvoyModuleView>(go, PrefabsDir + "/ConvoyModule.prefab");
        }

        private static SpriteRenderer AddShadow(Transform parent)
        {
            var go = NewChild("Shadow", parent);
            go.transform.localPosition = new Vector3(0f, -0.5f, 0f);
            go.transform.localScale = new Vector3(5.2f, 1.8f, 1f);
            var shadow = go.AddComponent<SpriteRenderer>();
            shadow.sprite = GeneratedSprite("soft_circle");
            shadow.color = ShadowColor;
            shadow.sortingOrder = OrderShadow;
            return shadow;
        }

        private static DirectionalSpriteView AddBody(Transform parent)
        {
            var go = NewChild("Body", parent);
            go.transform.localScale = Vector3.one * 2.2f;
            go.transform.localPosition = new Vector3(0f, 0.05f, 0f);
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = LoadSprite("/Convoy/Standard/Standard_00.png");
            var body = go.AddComponent<DirectionalSpriteView>();
            SetRefs(body, ("target", renderer));
            return body;
        }

        private static Transform AddWeakMarker(Transform parent)
        {
            var go = NewChild("WeakMarker", parent);
            go.transform.localPosition = new Vector3(0f, 0.05f, 0f);
            var brackets = go.AddComponent<SpriteRenderer>();
            brackets.sprite = LoadSprite("/Markers/weak_brackets.png");
            brackets.sortingOrder = OrderMarker;
            if (brackets.sprite != null) go.transform.localScale = Vector3.one * (175f / PixelsPerUnit / brackets.sprite.bounds.size.x);
            return go.transform;
        }

        private static CircleCollider2D AddHitbox(GameObject go)
        {
            go.AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
            var hitbox = go.AddComponent<CircleCollider2D>();
            hitbox.radius = 0.7f;
            hitbox.isTrigger = true;
            return hitbox;
        }
    }
}
