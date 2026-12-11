using UnityEngine;
using static RoboConvoy.Editor.SerializedRefs;
using static RoboConvoy.Editor.WorldLayout;

namespace RoboConvoy.Editor
{
    internal static class ReactorBuilder
    {
        private static readonly Vector2 Anchor = new Vector2(919, 1159);

        public static Transform Create(Transform root)
        {
            var reactor = NewChild("Reactor", root).transform;
            reactor.localPosition = RefToWorld(Anchor.x, Anchor.y);
            WorldSprite("Pad", reactor, "/Reactor/Gen/pad.png", Offset(1175), 230, OrderReactor);
            AddGlow(reactor);
            WorldSprite("Housing", reactor, "/Reactor/Gen/housing.png", Offset(1080), 220, OrderReactor + 2);
            AddCore(reactor);
            return reactor;
        }

        private static Vector2 Offset(float y) => RefToWorld(Anchor.x, y) - RefToWorld(Anchor.x, Anchor.y);

        private static void AddGlow(Transform reactor)
        {
            var glow = WorldSprite("Glow", reactor, "/Reactor/Gen/glow.png", Offset(1085), 300, OrderReactor + 1);
            glow.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.75f);
            var pulse = glow.gameObject.AddComponent<IdlePulse>();
            SetFloat(pulse, "scaleAmount", 0.06f);
            SetFloat(pulse, "alphaAmount", 0.25f);
        }

        private static void AddCore(Transform reactor)
        {
            var core = WorldSprite("Core", reactor, "/Reactor/Gen/core.png", Offset(1090), 104, OrderReactor + 3);
            var pulse = core.gameObject.AddComponent<IdlePulse>();
            SetFloat(pulse, "speed", 4f);
            SetFloat(pulse, "scaleAmount", 0.05f);
        }
    }
}
