#if UNITY_EDITOR
using System.Collections.Generic;
using Modules.TrackModule.Constants;
using Modules.TrackModule.Data.UnityObjects;
using Modules.TrackModule.Data.ValueObjects;
using Modules.TrackModule.Entities;
using UnityEditor;
using UnityEngine;

namespace Modules.TrackModule.Editor
{
    /// <summary>
    /// Writes the open-air track: three segment variants, their three role materials and the theme
    /// list. A segment is a floating walkway with glowing edges and monoliths scattered far out on
    /// both sides; nothing walls the track in, the fog does the closing.
    /// </summary>
    internal class TrackSegmentsBuilder
    {
        private const string ModuleFolder = "Assets/Modules/TrackModule";
        private const string ArtFolder    = ModuleFolder + "/Art";
        private const string PrefabFolder = ModuleFolder + "/Prefabs";
        private const string DataFolder   = ModuleFolder + "/Scriptables";
        private const string ThemesPath   = DataFolder + "/CD_TrackThemes.asset";

        private const float WalkwayHalfWidth = 8.5f;

        private readonly int _seed;

        public TrackSegmentsBuilder(int seed) => _seed = seed;

        [MenuItem("Tools/FlowIoC-Modules/Track/Build Track Segments")]
        private static void BuildFromMenu() => new TrackSegmentsBuilder(11).Build();

        public void Build()
        {
            EnsureFolder(ArtFolder, "Art");
            EnsureFolder(PrefabFolder, "Prefabs");
            EnsureFolder(DataFolder, "Scriptables");

            Material ground = LitMaterial("MT_Track_Ground", 0.3f, false);
            Material accent = LitMaterial("MT_Track_Accent", 0.45f, false);
            Material glow = LitMaterial("MT_Track_Glow", 0.7f, true);

            for (int variant = 0; variant < TrackConstants.SegmentPoolKeys.Length; variant++)
                BuildSegment(variant, ground, accent, glow);

            BuildThemes();
            AssetDatabase.SaveAssets();
            Debug.Log("TrackSegmentsBuilder - wrote the segment variants and CD_TrackThemes.");
        }

        private void BuildSegment(int variant, Material ground, Material accent, Material glow)
        {
            System.Random random = new(_seed + variant * 97);
            float length = TrackConstants.SegmentLength;
            GameObject root = new($"PB_TrackSegment_{variant + 1:00}");

            List<Renderer> grounds = new();
            List<Renderer> accents = new();
            List<Renderer> glows = new();

            // The walkway: tiles with thin gaps, so the floor reads as pieces floating in the air.
            int tiles = 2 + variant;
            float tileLength = length / tiles;
            for (int i = 0; i < tiles; i++)
            {
                float z = tileLength * (i + 0.5f);
                grounds.Add(Box(root, $"Walkway_{i}", new Vector3(0f, -0.35f, z),
                    new Vector3(WalkwayHalfWidth * 2f, 0.7f, tileLength - 0.25f), ground, true));
            }

            for (int side = -1; side <= 1; side += 2)
            {
                glows.Add(Box(root, $"EdgeGlow_{side}", new Vector3(side * (WalkwayHalfWidth - 0.15f), 0.03f, length * 0.5f),
                    new Vector3(0.12f, 0.06f, length - 0.3f), glow));
                accents.Add(Box(root, $"EdgeLip_{side}", new Vector3(side * (WalkwayHalfWidth + 0.4f), -0.6f, length * 0.5f),
                    new Vector3(0.8f, 1.2f, length), accent));

                // Monoliths far out on each side, standing up out of the fog below.
                int monoliths = 3 + random.Next(3);
                for (int m = 0; m < monoliths; m++)
                {
                    float height = Range(random, 6f, 30f);
                    float width = Range(random, 1.5f, 5f);
                    Vector3 position = new(side * Range(random, 13f, 42f), Range(random, -18f, 2f) + height * 0.5f, Range(random, 0f, length));
                    List<Renderer> role = random.NextDouble() < 0.7 ? grounds : accents;
                    role.Add(Box(root, $"Monolith_{side}_{m}", position, new Vector3(width, height, Range(random, 1.5f, 5f)), role == grounds ? ground : accent));
                }

                // A few slabs drifting high above, turned a little.
                int slabs = random.Next(1, 3);
                for (int s = 0; s < slabs; s++)
                {
                    Renderer slab = Box(root, $"FloatingSlab_{side}_{s}",
                        new Vector3(side * Range(random, 10f, 30f), Range(random, 9f, 24f), Range(random, 0f, length)),
                        new Vector3(Range(random, 3f, 8f), 0.5f, Range(random, 3f, 7f)), accent);
                    slab.transform.localRotation = Quaternion.Euler(Range(random, -12f, 12f), Range(random, 0f, 90f), Range(random, -12f, 12f));
                    accents.Add(slab);
                }
            }

            // The middle variant carries an open gate over the walkway, lit from underneath.
            if (variant == 1)
            {
                for (int side = -1; side <= 1; side += 2)
                    accents.Add(Box(root, $"GatePillar_{side}", new Vector3(side * 10.5f, 4.5f, length * 0.5f), new Vector3(1f, 9.6f, 1f), accent));
                grounds.Add(Box(root, "GateBeam", new Vector3(0f, 9.6f, length * 0.5f), new Vector3(22f, 0.8f, 1.2f), ground));
                glows.Add(Box(root, "GateGlow", new Vector3(0f, 9.15f, length * 0.5f), new Vector3(20f, 0.08f, 0.3f), glow));
            }

            TrackSegment segment = root.AddComponent<TrackSegment>();
            SerializedObject serialized = new(segment);
            Fill(serialized.FindProperty("_ground"), grounds);
            Fill(serialized.FindProperty("_accent"), accents);
            Fill(serialized.FindProperty("_glow"), glows);
            serialized.ApplyModifiedPropertiesWithoutUndo();

            PrefabUtility.SaveAsPrefabAsset(root, $"{PrefabFolder}/{root.name}.prefab");
            Object.DestroyImmediate(root);
        }

        private static void BuildThemes()
        {
            CD_TrackThemes themes = AssetDatabase.LoadAssetAtPath<CD_TrackThemes>(ThemesPath);
            if (themes != null)
                return;

            themes = ScriptableObject.CreateInstance<CD_TrackThemes>();
            themes.Themes.Add(Theme("Morning",
                new Color(0.91f, 0.96f, 0.96f), new Color(0.34f, 0.72f, 0.73f), new Color(0.16f, 1.4f, 1.65f),
                new Color(0.69f, 0.87f, 0.94f), new Color(0.72f, 0.88f, 0.95f), new Color(0.55f, 0.75f, 0.78f), new Color(0.26f, 0.38f, 0.4f),
                new Color(0.92f, 0.97f, 1f)));
            themes.Themes.Add(Theme("Sunset",
                new Color(0.98f, 0.88f, 0.8f), new Color(0.93f, 0.52f, 0.45f), new Color(1.9f, 0.75f, 0.35f),
                new Color(0.98f, 0.72f, 0.6f), new Color(0.98f, 0.78f, 0.66f), new Color(0.85f, 0.55f, 0.5f), new Color(0.35f, 0.22f, 0.25f),
                new Color(1f, 0.82f, 0.62f)));
            themes.Themes.Add(Theme("Night",
                new Color(0.32f, 0.33f, 0.52f), new Color(0.22f, 0.2f, 0.42f), new Color(0.2f, 1.2f, 2f),
                new Color(0.1f, 0.1f, 0.22f), new Color(0.22f, 0.24f, 0.45f), new Color(0.14f, 0.14f, 0.3f), new Color(0.05f, 0.05f, 0.1f),
                new Color(0.55f, 0.62f, 1f)));
            themes.Themes.Add(Theme("Industrial",
                new Color(0.62f, 0.62f, 0.6f), new Color(0.45f, 0.43f, 0.4f), new Color(1.8f, 0.95f, 0.3f),
                new Color(0.58f, 0.56f, 0.52f), new Color(0.65f, 0.63f, 0.58f), new Color(0.48f, 0.46f, 0.42f), new Color(0.2f, 0.18f, 0.16f),
                new Color(1f, 0.9f, 0.75f)));

            AssetDatabase.CreateAsset(themes, ThemesPath);
        }

        private static TrackThemeCVO Theme(string name, Color ground, Color accent, Color glow,
            Color sky, Color ambientSky, Color ambientEquator, Color ambientGround, Color sun) => new()
        {
            Name = name, Ground = ground, Accent = accent, Glow = glow, Sky = sky,
            AmbientSky = ambientSky, AmbientEquator = ambientEquator, AmbientGround = ambientGround, Sun = sun,
        };

        private static Material LitMaterial(string name, float smoothness, bool emissive)
        {
            string path = $"{ArtFolder}/{name}.mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null)
                return material;

            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            material.SetColor("_BaseColor", Color.white);
            material.SetFloat("_Smoothness", smoothness);
            if (emissive)
            {
                material.EnableKeyword("_EMISSION");
                material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
                material.SetColor("_EmissionColor", Color.white);
            }

            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        private static Renderer Box(GameObject root, string name, Vector3 position, Vector3 scale, Material material, bool keepCollider = false)
        {
            GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.transform.SetParent(root.transform, false);
            box.transform.localPosition = position;
            box.transform.localScale = scale;

            Renderer renderer = box.GetComponent<Renderer>();
            renderer.sharedMaterial = material;
            if (!keepCollider)
                Object.DestroyImmediate(box.GetComponent<Collider>());
            return renderer;
        }

        private static void Fill(SerializedProperty array, List<Renderer> renderers)
        {
            array.arraySize = renderers.Count;
            for (int i = 0; i < renderers.Count; i++)
                array.GetArrayElementAtIndex(i).objectReferenceValue = renderers[i];
        }

        private static float Range(System.Random random, float min, float max) => min + (float) random.NextDouble() * (max - min);

        private static void EnsureFolder(string path, string name)
        {
            if (!AssetDatabase.IsValidFolder(path))
                AssetDatabase.CreateFolder(ModuleFolder, name);
        }
    }
}
#endif
