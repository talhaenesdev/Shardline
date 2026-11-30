#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Modules.GlassModule.Editor
{
    internal static class GlassVisualPolishBuilder
    {
        private const string ShaderPath = "Assets/Modules/GlassModule/Art/Shader_GlassElectric.shader";
        private const string MaterialPath = "Assets/Modules/GlassModule/Art/MT_Glass.mat";

        [MenuItem("Tools/FlowIoC-Modules/Glass/Apply Electric Glass")]
        public static void Apply()
        {
            Shader shader = AssetDatabase.LoadAssetAtPath<Shader>(ShaderPath);
            Material material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);

            if (shader == null || material == null)
                throw new System.InvalidOperationException("Electric glass shader or MT_Glass material is missing.");

            material.shader = shader;
            // Clear glass first: a light tint, a bright rim, and veins faint enough to see through.
            material.SetColor("_BaseColor", new Color(0.06f, 0.32f, 0.42f, 0.16f));
            material.SetColor("_EdgeColor", new Color(0.2f, 1.9f, 2.6f, 1f));
            material.SetColor("_ElectricColor", new Color(0.35f, 1.4f, 2.1f, 1f));
            material.SetFloat("_EdgePower", 2.6f);
            material.SetFloat("_GlowIntensity", 0.85f);
            material.SetFloat("_ElectricScale", 7.5f);
            material.SetFloat("_ElectricSpeed", 1.55f);
            material.SetFloat("_ElectricWidth", 0.075f);
            material.SetFloat("_PulseSpeed", 2.25f);
            material.renderQueue = 3020;

            EditorUtility.SetDirty(material);
            AssetDatabase.SaveAssets();
            Debug.Log("GlassVisualPolishBuilder - applied animated electric rim and vein glow to MT_Glass.");
        }
    }
}
#endif
