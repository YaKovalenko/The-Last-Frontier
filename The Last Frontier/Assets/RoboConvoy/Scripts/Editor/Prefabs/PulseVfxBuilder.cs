using System.IO;
using UnityEngine;
using static RoboConvoy.Editor.EditorAssets;
using static RoboConvoy.Editor.EditorPaths;
using static RoboConvoy.Editor.SerializedRefs;
using static RoboConvoy.Editor.WorldLayout;

namespace RoboConvoy.Editor
{
    internal static class PulseVfxBuilder
    {
        private static readonly Color ZapColor = new Color(0.55f, 1f, 1f, 1f);

        public static VfxPulse Build()
        {
            Directory.CreateDirectory(VfxPrefabsDir);
            var go = new GameObject("Vfx_WeakPulse");
            var waves = LoadFrames("/VFX/Gen/shockwave", 8);
            var ring = AddRing(go.transform, waves[0]);
            var pulse = go.AddComponent<VfxPulse>();
            Configure(pulse, ring, waves);
            SetArray(pulse, "zaps", AddZaps(go.transform));
            SetArray(pulse, "arcs", AddArcs(go.transform));
            SetArray(pulse, "arcFrames", LoadFrames("/VFX/Wave2/chain_arc", 8));
            return SavePrefab<VfxPulse>(go, VfxPrefabsDir + "/Vfx_WeakPulse.prefab");
        }

        private static SpriteRenderer AddRing(Transform parent, Sprite sprite)
        {
            var ring = NewChild("Ring", parent).AddComponent<SpriteRenderer>();
            ring.sprite = sprite;
            ring.color = Color.white;
            ring.sortingOrder = OrderVfx + 5;
            return ring;
        }

        private static LineRenderer[] AddZaps(Transform parent)
        {
            var zaps = new LineRenderer[VfxPulse.MaxTargets];
            for (var i = 0; i < zaps.Length; i++) zaps[i] = AddZap(parent, i);
            return zaps;
        }

        private static LineRenderer AddZap(Transform parent, int index)
        {
            var line = NewChild("Zap" + index, parent).AddComponent<LineRenderer>();
            line.useWorldSpace = true;
            line.widthMultiplier = 0.09f;
            line.sharedMaterial = SpriteMaterial;
            line.startColor = line.endColor = ZapColor;
            line.sortingOrder = OrderVfx + 6;
            return line;
        }

        private static SpriteRenderer[] AddArcs(Transform parent)
        {
            var arcs = new SpriteRenderer[VfxPulse.MaxTargets];
            for (var i = 0; i < arcs.Length; i++)
            {
                arcs[i] = NewChild("Arc" + i, parent).AddComponent<SpriteRenderer>();
                arcs[i].sortingOrder = OrderVfx + 7;
                arcs[i].enabled = false;
            }
            return arcs;
        }

        private static void Configure(VfxPulse pulse, SpriteRenderer ring, Sprite[] waves)
        {
            SetRefs(pulse, ("ring", ring));
            SetArray(pulse, "ringFrames", waves);
            SetFloat(pulse, "startScale", 1.6f);
            SetFloat(pulse, "endScale", 2.6f);
            SetFloat(pulse, "duration", 0.5f);
            SetFloat(pulse, "arcThickness", 0.9f);
        }
    }
}
