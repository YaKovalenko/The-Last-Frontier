using UnityEngine;
using static RoboConvoy.Editor.SerializedRefs;

namespace RoboConvoy.Editor
{
    internal static class UiAnimationSetup
    {
        public static void AddPopIn(Transform root, Transform target, params Component[] stagger)
        {
            var pop = root.gameObject.AddComponent<PopIn>();
            SetRefs(pop, ("target", target));
            var transforms = new Object[stagger.Length];
            for (var i = 0; i < stagger.Length; i++) transforms[i] = stagger[i].transform;
            SetArray(pop, "stagger", transforms);
        }

        public static void AddPulse(Transform t, float scale, float speed = 3f)
        {
            var pulse = t.gameObject.AddComponent<IdlePulse>();
            SetFloat(pulse, "scaleAmount", scale);
            SetFloat(pulse, "speed", speed);
        }
    }
}
