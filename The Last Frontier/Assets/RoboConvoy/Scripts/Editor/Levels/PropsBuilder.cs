using UnityEngine;
using static RoboConvoy.Editor.WorldLayout;

namespace RoboConvoy.Editor
{
    internal static class PropsBuilder
    {
        public static void Replace(Transform root, (string file, float x, float y, float width)[] layout)
        {
            var old = root.Find("Props");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var props = NewChild("Props", root).transform;
            foreach (var (file, x, y, width) in layout)
            {
                var pos = RefToWorld(x, y);
                WorldSprite(file, props, $"/Props/{file}.png", pos, width, 1000 - Mathf.RoundToInt(pos.y * 20f));
            }
        }
    }
}
