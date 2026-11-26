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
            material.SetColor("_BaseColor", new Color(0.035f, 0.34f, 0.48f, 0.16f));
            material.SetColor("_EdgeColor", new Color(0.12f, 2.4f, 3.8f, 1f));
            material.SetColor("_ElectricColor", new Color(0.75f, 3.4f, 5f, 1f));
            material.SetFloat("_EdgePower", 2.05f);
            material.SetFloat("_GlowIntensity", 1.35f);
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
