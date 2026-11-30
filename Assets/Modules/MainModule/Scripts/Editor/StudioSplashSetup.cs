#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Modules.MainModule.Editor
{
    /// <summary>
    /// Puts the Floria Games logo on Unity's player splash screen over a soft pastel sky, before the
    /// first scene loads. The player splash is the one screen that shows while nothing of the game
    /// has loaded yet, so it costs no module and no scene.
    /// </summary>
    internal class StudioSplashSetup
    {
        private const string LogoPath       = "Assets/Modules/MainModule/Art/Splash/SPR_UI_Logo_FloriaGames.png";
        private const string BackgroundPath = "Assets/Modules/MainModule/Art/Splash/SPR_BG_StudioSplash.png";

        [MenuItem("Tools/FlowIoC-Modules/Main/Apply Studio Splash")]
        private static void ApplyFromMenu() => new StudioSplashSetup().Apply();

        public void Apply()
        {
            Sprite logo = ImportSprite(LogoPath, 1024);
            Sprite background = ImportSprite(BackgroundPath, 2048);
            if (logo == null || background == null)
            {
                Debug.LogError("StudioSplashSetup - the logo or the background sprite is missing.");
                return;
            }

            PlayerSettings.SplashScreen.show = true;
            PlayerSettings.SplashScreen.showUnityLogo = false;
            PlayerSettings.SplashScreen.drawMode = PlayerSettings.SplashScreen.DrawMode.AllSequential;
            PlayerSettings.SplashScreen.logos = new[] { PlayerSettings.SplashScreenLogo.Create(2.2f, logo) };
            PlayerSettings.SplashScreen.background = background;
            PlayerSettings.SplashScreen.backgroundPortrait = background;
            PlayerSettings.SplashScreen.backgroundColor = new Color(0.78f, 0.9f, 0.96f);
            PlayerSettings.SplashScreen.overlayOpacity = 0f;
            PlayerSettings.SplashScreen.animationMode = PlayerSettings.SplashScreen.AnimationMode.Dolly;
            PlayerSettings.SplashScreen.blurBackgroundImage = false;

            AssetDatabase.SaveAssets();
            Debug.Log($"StudioSplashSetup - Floria Games splash applied (Unity logo shown: {PlayerSettings.SplashScreen.showUnityLogo}).");
        }

        private static Sprite ImportSprite(string path, int maxSize)
        {
            if (AssetImporter.GetAtPath(path) is TextureImporter importer && importer.textureType != TextureImporterType.Sprite)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false;
                importer.maxTextureSize = maxSize;
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }
    }
}
#endif
