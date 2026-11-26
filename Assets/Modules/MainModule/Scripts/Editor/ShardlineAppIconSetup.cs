#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Modules.MainModule.Editor
{
    [InitializeOnLoad]
    internal static class ShardlineAppIconSetup
    {
        private const string IconPath = "Assets/Art/AppIcon/TX_Icon_Shardline.png";

        static ShardlineAppIconSetup()
        {
            EditorApplication.delayCall += ApplyIfNeeded;
        }

        [MenuItem("Tools/Shardline/Apply App Icon")]
        public static void Apply()
        {
            ConfigureImporter();

            Texture2D icon = AssetDatabase.LoadAssetAtPath<Texture2D>(IconPath);
            if (icon == null)
            {
                Debug.LogError($"Shardline app icon could not be loaded at '{IconPath}'.");
                return;
            }

#pragma warning disable CS0618
            PlayerSettings.SetIconsForTargetGroup(BuildTargetGroup.Unknown, new[] { icon });
            PlayerSettings.SetIconsForTargetGroup(BuildTargetGroup.Standalone, new[] { icon });
            PlayerSettings.SetIconsForTargetGroup(BuildTargetGroup.Android, new[] { icon });
#pragma warning restore CS0618

            AssetDatabase.SaveAssets();
            Debug.Log($"Shardline app icon applied from '{IconPath}'.");
        }

        private static void ApplyIfNeeded()
        {
            Texture2D icon = AssetDatabase.LoadAssetAtPath<Texture2D>(IconPath);
            if (icon == null)
                return;

#pragma warning disable CS0618
            Texture2D[] currentIcons = PlayerSettings.GetIconsForTargetGroup(BuildTargetGroup.Unknown);
#pragma warning restore CS0618

            if (currentIcons.Length != 1 || currentIcons[0] != icon)
                Apply();
        }

        private static void ConfigureImporter()
        {
            if (AssetImporter.GetAtPath(IconPath) is not TextureImporter importer)
                return;

            bool changed = importer.textureType != TextureImporterType.Default
                           || importer.textureShape != TextureImporterShape.Texture2D
                           || importer.mipmapEnabled
                           || importer.maxTextureSize != 1024;

            if (!changed)
                return;

            importer.textureType = TextureImporterType.Default;
            importer.textureShape = TextureImporterShape.Texture2D;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.maxTextureSize = 1024;
            importer.SaveAndReimport();
        }
    }
}
#endif
