using UnityEditor;
using UnityEditor.Build;

namespace RoboConvoy.Editor
{
    internal static class MobilePlayerSettings
    {
        public static void Apply()
        {
            ApplyOrientation();
            ApplyScripting(NamedBuildTarget.Android);
            ApplyScripting(NamedBuildTarget.iOS);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.optimizedFramePacing = true;
            PlayerSettings.accelerometerFrequency = 0;
            PlayerSettings.mipStripping = true;
            PlayerSettings.gcIncremental = true;
        }

        private static void ApplyOrientation()
        {
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.allowedAutorotateToPortrait = true;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = false;
            PlayerSettings.allowedAutorotateToLandscapeRight = false;
        }

        private static void ApplyScripting(NamedBuildTarget target)
        {
            PlayerSettings.SetScriptingBackend(target, ScriptingImplementation.IL2CPP);
            PlayerSettings.SetManagedStrippingLevel(target, ManagedStrippingLevel.Low);
            PlayerSettings.SetIl2CppCompilerConfiguration(target, Il2CppCompilerConfiguration.Release);
        }
    }
}
