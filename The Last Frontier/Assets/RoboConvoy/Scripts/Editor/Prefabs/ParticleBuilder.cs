using UnityEngine;
using static RoboConvoy.Editor.WorldLayout;

namespace RoboConvoy.Editor
{
    internal static class ParticleBuilder
    {
        public static ParticleSystem Build(Transform parent, string name, Material material, ParticleSpec spec)
        {
            var go = NewChild(name, parent);
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            ConfigureMain(ps.main, spec);
            ConfigureEmission(ps, spec.Count);
            ConfigureColor(ps.colorOverLifetime, spec);
            var renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = material;
            renderer.sortingOrder = OrderVfx;
            return ps;
        }

        private static void ConfigureMain(ParticleSystem.MainModule main, ParticleSpec spec)
        {
            (main.playOnAwake, main.loop, main.duration) = (false, false, spec.Life.y);
            main.startLifetime = new ParticleSystem.MinMaxCurve(spec.Life.x, spec.Life.y);
            main.startSpeed = new ParticleSystem.MinMaxCurve(spec.Speed.x, spec.Speed.y);
            main.startSize = new ParticleSystem.MinMaxCurve(spec.Size.x, spec.Size.y);
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            main.gravityModifier = spec.Gravity;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = spec.Count;
        }

        private static void ConfigureEmission(ParticleSystem ps, int count)
        {
            var emission = ps.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)count) });
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.1f;
        }

        private static void ConfigureColor(ParticleSystem.ColorOverLifetimeModule color, ParticleSpec spec)
        {
            var gradient = new Gradient();
            gradient.SetKeys(
                new[] { new GradientColorKey(spec.Start, 0f), new GradientColorKey(spec.End, 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 0.6f), new GradientAlphaKey(0f, 1f) });
            color.enabled = true;
            color.color = gradient;
        }
    }
}
