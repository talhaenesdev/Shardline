#if UNITY_EDITOR
using System.Linq;
using Modules.TrackModule.ViewsMediators;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace Modules.TrackModule.Editor
{
    internal static class ShardlineVisualPolishBuilder
    {
        private const string ScenePath = "Assets/Modules/MainModule/Scenes/MainScene.unity";
        private const string SkyShaderPath = "Assets/Modules/TrackModule/Art/Shader_ShardlineSky.shader";
        private const string SkyMaterialPath = "Assets/Modules/TrackModule/Art/MT_ShardlineSky.mat";
        private const string EnergyShaderPath = "Assets/Modules/TrackModule/Art/Shader_TrackEnergy.shader";
        private const string EnergyMaterialPath = "Assets/Modules/TrackModule/Art/MT_Track_Glow.mat";
        private const string VolumePath = "Assets/Modules/TrackModule/Art/Volume_Shardline.asset";
        private const string MobilePipelinePath = "Assets/Settings/Mobile_RPAsset.asset";
        private const string PcPipelinePath = "Assets/Settings/PC_RPAsset.asset";
        private const string MobileRendererPath = "Assets/Settings/Mobile_Renderer.asset";
        private const string PcRendererPath = "Assets/Settings/PC_Renderer.asset";

        [MenuItem("Tools/FlowIoC-Modules/Track/Apply Visual Polish")]
        public static void Apply()
        {
            Material sky = CreateSkyMaterial();
            ConfigureEnergyMaterial();
            VolumeProfile profile = CreateVolumeProfile();
            ConfigurePipeline(MobilePipelinePath, 0.9f, 75f, 1024, 2);
            ConfigurePipeline(PcPipelinePath, 1f, 120f, 2048, 3);
            ConfigureMobileSsao();
            ConfigureScene(sky, profile);

            AssetDatabase.SaveAssets();
            Debug.Log("ShardlineVisualPolishBuilder - applied sky, post-processing, lighting and shadow polish.");
        }

        private static void ConfigureEnergyMaterial()
        {
            Shader shader = AssetDatabase.LoadAssetAtPath<Shader>(EnergyShaderPath);
            Material material = AssetDatabase.LoadAssetAtPath<Material>(EnergyMaterialPath);
            if (shader == null || material == null)
                throw new System.InvalidOperationException("Track energy shader or glow material is missing.");

            material.shader = shader;
            material.SetFloat("_FlowSpeed", 2.4f);
            material.SetFloat("_FlowScale", 1.2f);
            material.SetFloat("_PulseStrength", 0.7f);
            material.enableInstancing = true;
            EditorUtility.SetDirty(material);
        }

        private static Material CreateSkyMaterial()
        {
            Shader shader = AssetDatabase.LoadAssetAtPath<Shader>(SkyShaderPath);
            if (shader == null)
                throw new System.InvalidOperationException($"Sky shader was not found at {SkyShaderPath}.");

            Material material = AssetDatabase.LoadAssetAtPath<Material>(SkyMaterialPath);
            if (material == null)
            {
                material = new Material(shader) { name = "MT_ShardlineSky" };
                AssetDatabase.CreateAsset(material, SkyMaterialPath);
            }
            else
            {
                material.shader = shader;
            }

            material.SetFloat("_SunSize", 190f);
            material.SetFloat("_HorizonWidth", 3.4f);
            EditorUtility.SetDirty(material);
            return material;
        }

        private static VolumeProfile CreateVolumeProfile()
        {
            VolumeProfile profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(VolumePath);
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                profile.name = "Volume_Shardline";
                AssetDatabase.CreateAsset(profile, VolumePath);
            }

            foreach (VolumeComponent component in profile.components.Where(component => component != null).ToArray())
            {
                profile.Remove(component.GetType());
                Object.DestroyImmediate(component, true);
            }
            profile.components.Clear();

            Bloom bloom = AddComponent<Bloom>(profile);
            bloom.active = true;
            bloom.threshold.Override(1.15f);
            bloom.intensity.Override(0.3f);
            bloom.scatter.Override(0.62f);
            bloom.highQualityFiltering.Override(false);

            Tonemapping tonemapping = AddComponent<Tonemapping>(profile);
            tonemapping.active = true;
            tonemapping.mode.Override(TonemappingMode.ACES);

            ColorAdjustments color = AddComponent<ColorAdjustments>(profile);
            color.active = true;
            color.postExposure.Override(-0.28f);
            color.contrast.Override(9f);
            color.saturation.Override(5f);

            SplitToning split = AddComponent<SplitToning>(profile);
            split.active = true;
            split.shadows.Override(new Color(0.28f, 0.38f, 0.58f));
            split.highlights.Override(new Color(1f, 0.82f, 0.62f));
            split.balance.Override(6f);

            Vignette vignette = AddComponent<Vignette>(profile);
            vignette.active = true;
            vignette.intensity.Override(0.12f);
            vignette.smoothness.Override(0.42f);

            EditorUtility.SetDirty(profile);
            return profile;
        }

        private static T AddComponent<T>(VolumeProfile profile) where T : VolumeComponent
        {
            T component = profile.Add<T>();
            component.hideFlags = HideFlags.HideInHierarchy | HideFlags.HideInInspector;
            AssetDatabase.AddObjectToAsset(component, profile);
            return component;
        }

        private static void ConfigurePipeline(string path, float renderScale, float shadowDistance,
            int shadowResolution, int cascades)
        {
            UniversalRenderPipelineAsset pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(path);
            if (pipeline == null)
                return;

            pipeline.supportsHDR = true;
            pipeline.renderScale = renderScale;
            pipeline.shadowDistance = shadowDistance;
            pipeline.mainLightShadowmapResolution = shadowResolution;
            pipeline.shadowCascadeCount = cascades;

            SerializedObject serializedPipeline = new(pipeline);
            serializedPipeline.FindProperty("m_SoftShadowsSupported").boolValue = true;
            serializedPipeline.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(pipeline);
        }

        private static void ConfigureMobileSsao()
        {
            UniversalRendererData mobile = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(MobileRendererPath);
            UniversalRendererData pc = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(PcRendererPath);
            if (mobile == null || pc == null)
                return;

            ScreenSpaceAmbientOcclusion existing = mobile.rendererFeatures.OfType<ScreenSpaceAmbientOcclusion>().FirstOrDefault();
            ScreenSpaceAmbientOcclusion source = pc.rendererFeatures.OfType<ScreenSpaceAmbientOcclusion>().FirstOrDefault();
            if (existing == null && source != null)
            {
                existing = Object.Instantiate(source);
                existing.name = "ScreenSpaceAmbientOcclusion";
                mobile.rendererFeatures.Add(existing);
                AssetDatabase.AddObjectToAsset(existing, mobile);
            }

            if (existing == null)
                return;

            SerializedObject serialized = new(existing);
            SerializedProperty settings = serialized.FindProperty("m_Settings");
            settings.FindPropertyRelative("Downsample").boolValue = true;
            settings.FindPropertyRelative("Intensity").floatValue = 0.32f;
            settings.FindPropertyRelative("DirectLightingStrength").floatValue = 0.18f;
            settings.FindPropertyRelative("Radius").floatValue = 0.24f;
            settings.FindPropertyRelative("Samples").intValue = 1;
            settings.FindPropertyRelative("BlurQuality").intValue = 0;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            existing.SetActive(true);
            mobile.SetDirty();
            EditorUtility.SetDirty(mobile);
        }

        private static void ConfigureScene(Material sky, VolumeProfile profile)
        {
            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            Camera camera = Camera.main;
            if (camera == null)
                throw new System.InvalidOperationException("MainScene has no camera tagged MainCamera.");

            UniversalAdditionalCameraData cameraData = camera.GetUniversalAdditionalCameraData();
            cameraData.renderPostProcessing = true;
            cameraData.antialiasing = AntialiasingMode.FastApproximateAntialiasing;
            camera.allowHDR = true;

            AirView air = Object.FindFirstObjectByType<AirView>();
            if (air == null)
                throw new System.InvalidOperationException("MainScene has no AirView.");

            SerializedObject serializedAir = new(air);
            serializedAir.FindProperty("_skyMaterial").objectReferenceValue = sky;
            serializedAir.FindProperty("_fogStart").floatValue = 48f;
            serializedAir.FindProperty("_fogEnd").floatValue = 210f;
            serializedAir.ApplyModifiedPropertiesWithoutUndo();

            Light sun = Object.FindFirstObjectByType<Light>();
            if (sun != null)
            {
                sun.transform.rotation = Quaternion.Euler(42f, -28f, 0f);
                sun.intensity = 0.88f;
                sun.shadows = LightShadows.Soft;
                sun.shadowStrength = 0.82f;
                sun.shadowBias = 0.04f;
                sun.shadowNormalBias = 0.28f;
                sun.shadowAngle = 1.6f;
            }

            Transform rimTransform = air.transform.root.Find("Structure Rim Light");
            Light rim = rimTransform == null
                ? new GameObject("Structure Rim Light").AddComponent<Light>()
                : rimTransform.GetComponent<Light>();
            rim.transform.SetParent(air.transform.root, false);
            rim.type = LightType.Directional;
            rim.transform.rotation = Quaternion.Euler(28f, 152f, 0f);
            rim.color = new Color(0.42f, 0.72f, 1f);
            rim.intensity = 0.16f;
            rim.shadows = LightShadows.None;

            Transform probeTransform = camera.transform.Find("Realtime Sky Reflection Probe");
            ReflectionProbe probe = probeTransform == null
                ? new GameObject("Realtime Sky Reflection Probe").AddComponent<ReflectionProbe>()
                : probeTransform.GetComponent<ReflectionProbe>();
            probe.transform.SetParent(camera.transform, false);
            probe.transform.localPosition = new Vector3(0f, 3f, 26f);
            probe.mode = ReflectionProbeMode.Realtime;
            probe.refreshMode = ReflectionProbeRefreshMode.EveryFrame;
            probe.timeSlicingMode = ReflectionProbeTimeSlicingMode.IndividualFaces;
            probe.resolution = 64;
            probe.hdr = true;
            probe.boxProjection = true;
            probe.size = new Vector3(110f, 70f, 150f);
            probe.nearClipPlane = 0.5f;
            probe.farClipPlane = 180f;
            probe.shadowDistance = 0f;
            probe.intensity = 0.85f;

            Transform trackRoot = air.transform.root;
            Transform volumeTransform = trackRoot.Find("Visual Polish Volume");
            GameObject volumeObject = volumeTransform == null
                ? new GameObject("Visual Polish Volume")
                : volumeTransform.gameObject;
            volumeObject.transform.SetParent(trackRoot, false);

            Volume volume = volumeObject.GetComponent<Volume>();
            if (volume == null)
                volume = volumeObject.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = 10f;
            volume.sharedProfile = profile;

            RenderSettings.skybox = sky;
            RenderSettings.defaultReflectionMode = DefaultReflectionMode.Skybox;
            RenderSettings.reflectionIntensity = 0.45f;
            RenderSettings.fogDensity = 0.008f;

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }
    }
}
#endif
