using UnityEngine;
using static RoboConvoy.Editor.EditorAssets;
using static RoboConvoy.Editor.EditorPaths;
using static RoboConvoy.Editor.SerializedRefs;

namespace RoboConvoy.Editor
{
    internal static class FeelBuilder
    {
        public static void Build(Camera camera, GameplayUi ui)
        {
            var feel = new GameObject("Feel").AddComponent<FeelSettings>();
            SetRefs(feel, ("shake", camera.gameObject.AddComponent<CameraShake>()), ("numberPrefab", FloatingNumberPrefabBuilder.Build()),
                ("banner", ui.Banner), ("bannerText", ui.BannerText), ("dangerVignette", ui.Vignette));
            SetAbilityArt(feel);
            SetArray(feel, "chargeFrames", LoadFrames("/VFX/Wave2/turret_charge", 4));
            SetArray(feel, "reactorHitFrames", LoadFrames("/VFX/Wave2/reactor_hit", 4));
            SetArray(feel, "scorches", LoadSprite("/VFX/Wave2/scorch_01.png"), LoadSprite("/VFX/Wave2/scorch_02.png"), LoadSprite("/VFX/Wave2/scorch_03.png"));
        }

        private static void SetAbilityArt(FeelSettings feel)
        {
            SetRefs(feel, ("rocketSprite", LoadSprite("/VFX/Wave5/rocket_00.png")), ("coinPop", LoadSprite("/VFX/Wave5/coin_pop.png")),
                ("boltMaterial", ParticleMaterial("TeslaBolt", ArtDir + "/VFX/Wave5/tesla_bolt.png")));
            SetArray(feel, "rocketExplosion", LoadFrames("/VFX/Wave5/rocket_explosion", 6));
        }
    }
}
