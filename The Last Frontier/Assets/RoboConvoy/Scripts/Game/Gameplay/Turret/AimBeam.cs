using UnityEngine;

namespace RoboConvoy
{
    public class AimBeam
    {
        private static Material _glowMaterial;

        private readonly LineRenderer _core;
        private readonly LineRenderer _glow;
        private readonly float _glowWidth;

        public AimBeam(LineRenderer core, Color coreColor, Color glowColor, float coreWidth, float glowWidth)
        {
            _core = core;
            _glowWidth = glowWidth;
            _core.widthMultiplier = coreWidth;
            _core.numCapVertices = 4;
            _core.colorGradient = Fade(coreColor);
            _glow = CreateGlow(core, glowColor, glowWidth);
        }

        public void Show(bool visible)
        {
            _core.enabled = visible;
            _glow.enabled = visible;
        }

        public void Draw(Vector2 from, Vector2 to)
        {
            _core.SetPosition(0, from);
            _core.SetPosition(1, to);
            _glow.SetPosition(0, from);
            _glow.SetPosition(1, to);
            _glow.widthMultiplier = _glowWidth * (0.9f + 0.2f * Mathf.PerlinNoise(Time.time * 12f, 0f));
        }

        private static LineRenderer CreateGlow(LineRenderer core, Color color, float width)
        {
            var go = new GameObject("AimGlow");
            go.transform.SetParent(core.transform, false);
            var glow = go.AddComponent<LineRenderer>();
            glow.widthMultiplier = width;
            glow.colorGradient = Fade(color);
            MatchCore(glow, core);
            return glow;
        }

        private static void MatchCore(LineRenderer glow, LineRenderer core)
        {
            glow.useWorldSpace = true;
            glow.positionCount = 2;
            glow.numCapVertices = 6;
            glow.textureMode = LineTextureMode.Stretch;
            glow.sharedMaterial = GlowMaterial(core.sharedMaterial);
            glow.sortingLayerID = core.sortingLayerID;
            glow.sortingOrder = core.sortingOrder - 1;
        }

        private static Gradient Fade(Color c)
        {
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(c, 0f), new GradientColorKey(c, 1f) },
                new[] { new GradientAlphaKey(c.a, 0f), new GradientAlphaKey(c.a * 0.8f, 0.55f), new GradientAlphaKey(0f, 1f) });
            return g;
        }

        private static Material GlowMaterial(Material template)
        {
            if (_glowMaterial == null) _glowMaterial = new Material(template) { mainTexture = GlowTexture() };
            return _glowMaterial;
        }

        private static Texture2D GlowTexture()
        {
            const int h = 64;
            var tex = new Texture2D(1, h, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            for (var y = 0; y < h; y++)
            {
                var d = (y - (h - 1) * 0.5f) / (h * 0.5f);
                tex.SetPixel(0, y, new Color(1f, 1f, 1f, Mathf.Exp(-d * d * 2.2f)));
            }
            tex.Apply();
            return tex;
        }
    }
}
