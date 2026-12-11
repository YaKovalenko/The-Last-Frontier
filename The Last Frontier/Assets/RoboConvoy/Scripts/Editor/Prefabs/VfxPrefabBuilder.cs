using System.IO;
using UnityEngine;
using static RoboConvoy.Editor.EditorAssets;
using static RoboConvoy.Editor.EditorPaths;
using static RoboConvoy.Editor.ReferenceScreen;
using static RoboConvoy.Editor.SerializedRefs;
using static RoboConvoy.Editor.WorldLayout;

namespace RoboConvoy.Editor
{
    internal static class VfxPrefabBuilder
    {
        public static VfxBurst Hit()
        {
            var go = new GameObject("Vfx_Hit");
            var hit = Flipbook(go.transform, "Hit", "hit", 6, 110f, 30f);
            return SaveBurst(go, "Vfx_Hit", new ParticleSystem[0], hit);
        }

        public static VfxBurst Explosion()
        {
            var go = new GameObject("Vfx_Explosion");
            var smoke = Flipbook(go.transform, "Smoke", "Wave2/smoke", 8, 260f, 12f);
            smoke.transform.localPosition = new Vector3(0f, 0.25f, 0f);
            smoke.GetComponent<SpriteRenderer>().sortingOrder = OrderVfx - 1;
            var boom = Flipbook(go.transform, "Explosion", "explosion", 8, 230f, 16f);
            var debrisA = Debris(go.transform, "DebrisA", "debris_01", new Vector2(0.25f, 0.4f));
            var debrisB = Debris(go.transform, "DebrisB", "debris_03", new Vector2(0.2f, 0.35f));
            return SaveBurst(go, "Vfx_Explosion", new[] { debrisA, debrisB }, boom, smoke);
        }

        public static VfxBurst Muzzle()
        {
            var go = new GameObject("Vfx_Muzzle");
            var flash = Flipbook(go.transform, "Flash", "muzzle", 4, 95f, 40f);
            flash.transform.localPosition = new Vector3(0f, 0.25f, 0f);
            return SaveBurst(go, "Vfx_Muzzle", new ParticleSystem[0], flash);
        }

        private static ParticleSystem Debris(Transform parent, string name, string file, Vector2 size)
        {
            var material = ParticleMaterial("Vfx_" + name, $"{ArtDir}/VFX/Wave2/{file}.png");
            var spec = new ParticleSpec
            {
                Count = 4, Life = new Vector2(0.5f, 0.8f), Speed = new Vector2(3f, 6f), Size = size,
                Start = Color.white, End = Color.white, Gravity = 6f,
            };
            return ParticleBuilder.Build(parent, name, material, spec);
        }

        private static SpriteFlipbook Flipbook(Transform parent, string name, string prefix, int count, float widthPx, float fps)
        {
            var go = NewChild(name, parent);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sortingOrder = OrderVfx;
            sr.enabled = false;
            var frames = LoadFrames("/VFX/" + (prefix.Contains("/") ? prefix : "Gen/" + prefix), count);
            sr.sprite = frames[0];
            if (frames[0] != null) go.transform.localScale = Vector3.one * (widthPx / PixelsPerUnit / frames[0].bounds.size.x);
            var flipbook = go.AddComponent<SpriteFlipbook>();
            Configure(flipbook, sr, fps, frames);
            return flipbook;
        }

        private static void Configure(SpriteFlipbook flipbook, SpriteRenderer target, float fps, Sprite[] frames)
        {
            SetRefs(flipbook, ("target", target));
            SetFloat(flipbook, "framesPerSecond", fps);
            SetArray(flipbook, "frames", frames);
        }

        private static VfxBurst SaveBurst(GameObject go, string name, ParticleSystem[] systems, params SpriteFlipbook[] flipbooks)
        {
            Directory.CreateDirectory(VfxPrefabsDir);
            var burst = go.AddComponent<VfxBurst>();
            SetArray(burst, "systems", systems);
            SetArray(burst, "flipbooks", flipbooks);
            return SavePrefab<VfxBurst>(go, $"{VfxPrefabsDir}/{name}.prefab");
        }
    }
}
