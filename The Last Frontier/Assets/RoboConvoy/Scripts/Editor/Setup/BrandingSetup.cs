using UnityEditor;
using UnityEngine;
using static RoboConvoy.Editor.EditorAssets;

namespace RoboConvoy.Editor
{
    internal static class BrandingSetup
    {
        private static readonly Color SplashBackground = new Color(0.08f, 0.09f, 0.16f);

        public static void Apply()
        {
            var icon = AssetDatabase.LoadAssetAtPath<Texture2D>(EditorPaths.ArtDir + "/Branding/app_icon.png");
            if (icon != null) PlayerSettings.SetIcons(UnityEditor.Build.NamedBuildTarget.Unknown, new[] { icon }, IconKind.Any);
            var splash = LoadSprite("/Branding/splash.png");
            if (splash != null) ApplySplash(splash);
        }

        private static void ApplySplash(Sprite splash)
        {
            PlayerSettings.SplashScreen.show = true;
            PlayerSettings.SplashScreen.backgroundColor = SplashBackground;
            PlayerSettings.SplashScreen.drawMode = PlayerSettings.SplashScreen.DrawMode.AllSequential;
            PlayerSettings.SplashScreen.logos = new[] { PlayerSettings.SplashScreenLogo.Create(2.5f, splash) };
        }
    }
}
