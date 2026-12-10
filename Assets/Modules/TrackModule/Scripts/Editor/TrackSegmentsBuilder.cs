#if UNITY_EDITOR
using System.Collections.Generic;
using Modules.TrackModule.Constants;
using Modules.TrackModule.Data.UnityObjects;
using Modules.TrackModule.Data.ValueObjects;
using Modules.TrackModule.Entities;
using Modules.TrackModule.Enums;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Modules.TrackModule.Editor
{
    /// <summary>
    /// Writes the open-air track after the Art Brief 2 references: a railed walkway with a centre
    /// stripe, stepped towers, arch bridges, ribbed monoliths, floating platforms, spiral columns and
    /// a sea of clouds. Every piece is a box or a flattened sphere, merged into one mesh per colour
    /// role, so a segment is four draw calls however much is in it.
    /// </summary>
    internal class TrackSegmentsBuilder
    {
        private const string ModuleFolder = "Assets/Modules/TrackModule";
        private const string ArtFolder    = ModuleFolder + "/Art";
        private const string PrefabFolder = ModuleFolder + "/Prefabs";
        private const string DataFolder   = ModuleFolder + "/Scriptables";
        private const string ThemesPath   = DataFolder + "/CD_TrackThemes.asset";

        private const float WalkwayHalfWidth = 8.5f;
        private const float StructureBase    = -22f;

        /// <summary>Landmark kinds that stand up rather than run along the track: tower, monolith, spiral.</summary>
        private static readonly int[] NarrowKinds = { 0, 2, 3 };

        private readonly int _seed;

        public TrackSegmentsBuilder(int seed) => _seed = seed;

        [MenuItem("Tools/FlowIoC-Modules/Track/Build Track Segments")]
        private static void BuildFromMenu() => new TrackSegmentsBuilder(11).Build();

        public static void BuildPolished() => new TrackSegmentsBuilder(11).Build();

        public void Build()
        {
            EnsureFolder(ArtFolder, "Art");
            EnsureFolder(PrefabFolder, "Prefabs");
            EnsureFolder(DataFolder, "Scriptables");

            Material[] materials =
            {
                LitMaterial("MT_Track_Ground", 0.6f, 0.05f, false),
                LitMaterial("MT_Track_Accent", 0.72f, 0.55f, false),
                LitMaterial("MT_Track_Glow", 0.7f, 0f, true),
                LitMaterial("MT_Track_Cloud", 0f, 0f, true),
                BeamMaterial(),
            };

            GameObject cubeSource = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Mesh cube = cubeSource.GetComponent<MeshFilter>().sharedMesh;
            // Unity's sphere is 515 vertices; a cloud puff needs a tenth of that.
            Mesh sphere = LowSphere(10, 6);
            Mesh beam = BeamQuad();

            for (int variant = 0; variant < TrackConstants.SegmentPoolKeys.Length; variant++)
                BuildSegment(variant, new Kit(cube, sphere, beam, new System.Random(_seed + variant * 97)), materials);

            // The districts: three variants each, every one a different roll of the same recipe.
            for (int variant = 0; variant < 3; variant++)
            {
                BuildDistrictSegment(District.Canyon, variant, new Kit(cube, sphere, beam, new System.Random(_seed + 1000 + variant * 31)), materials);
                BuildDistrictSegment(District.Tunnel, variant, new Kit(cube, sphere, beam, new System.Random(_seed + 2000 + variant * 31)), materials);
                BuildDistrictSegment(District.SkyBridge, variant, new Kit(cube, sphere, beam, new System.Random(_seed + 3000 + variant * 31)), materials);
            }
            RegisterDistrictPools();

            Object.DestroyImmediate(cubeSource);
            Object.DestroyImmediate(sphere);
            Object.DestroyImmediate(beam);

            BuildThemes();
            AssetDatabase.SaveAssets();
            Debug.Log("TrackSegmentsBuilder - wrote the segment variants and CD_TrackThemes.");
        }

        // ---------------------------------------------------------------- segments

        private void BuildSegment(int variant, Kit kit, Material[] materials)
        {
            float length = TrackConstants.SegmentLength;
            string name = $"PB_TrackSegment_{variant + 1:00}";
            GameObject root = new(name);

            BuildWalkway(kit, root, length);
            BuildBeams(kit, length, variant);

            for (int side = -1; side <= 1; side += 2)
            {
                // Open air first: a narrow landmark on only some sides, the long arch bridges only
                // far out where they read as skyline rather than as a corridor wall.
                if (kit.Range(0f, 1f) < 0.55f)
                    Landmark(kit, NarrowKinds[(variant + (side > 0 ? 1 : 0)) % NarrowKinds.Length],
                        new Vector3(side * kit.Range(26f, 36f), StructureBase, kit.Range(0f, length)), kit.Range(0.8f, 1.05f));

                Landmark(kit, kit.Next(5), new Vector3(side * kit.Range(48f, 80f), StructureBase - kit.Range(0f, 10f), kit.Range(-10f, length + 10f)), kit.Range(1f, 1.6f));

                if (kit.Range(0f, 1f) < 0.6f)
                    FloatingPlatform(kit, new Vector3(side * kit.Range(14f, 22f), kit.Range(-4f, 2f), kit.Range(0f, length)), kit.Range(0.5f, 0.8f));

                if (kit.Range(0f, 1f) < 0.5f)
                    Fragments(kit, new Vector3(side * kit.Range(14f, 34f), kit.Range(10f, 22f), kit.Range(0f, length)));
            }

            // A far layer of slim towers that the fog washes into the sky: depth behind the skyline.
            for (int side = -1; side <= 1; side += 2)
            for (int t = 0; t < 2; t++)
            {
                float h = kit.Range(50f, 90f);
                Vector3 at = new(side * kit.Range(105f, 150f), StructureBase + h * 0.5f, kit.Range(0f, length));
                float w = kit.Range(6f, 12f);
                kit.Box(Role.Ground, at, new Vector3(w, h, w));
                kit.Box(Role.Glow, at + new Vector3(0f, h * 0.5f + 0.1f, 0f), new Vector3(w * 0.8f, 0.2f, w * 0.8f));
            }

            // One variant in four carries a gate the walkway passes under.
            if (variant == 3)
                Gate(kit, length * 0.5f);

            Clouds(kit, length);

            kit.Save(root, $"{ArtFolder}/SM_{name.Substring(3)}.asset", materials);
            PrefabUtility.SaveAsPrefabAsset(root, $"{PrefabFolder}/{name}.prefab");
            Object.DestroyImmediate(root);
        }

        private void BuildDistrictSegment(District district, int variant, Kit kit, Material[] materials)
        {
            float length = TrackConstants.SegmentLength;
            string key = TrackConstants.DistrictPoolKeys(district)[variant];
            string name = "PB_TrackSegment_" + key.Substring("track.".Length).Replace("canyon", "Canyon").Replace("tunnel", "Tunnel").Replace("bridge", "Bridge");
            GameObject root = new(name);

            BuildWalkway(kit, root, length);
            for (int side = -1; side <= 1; side += 2)
                kit.Beam(new Vector3(side * WalkwayHalfWidth, 0.31f, length * 0.5f), new Vector2(0.13f, length), Quaternion.Euler(90f, 0f, 0f));

            switch (district)
            {
                case District.Canyon:    Canyon(kit, length, variant); break;
                case District.Tunnel:    Tunnel(kit, length, variant); break;
                default:                 SkyBridge(kit, length, variant); break;
            }

            kit.Save(root, $"{ArtFolder}/SM_{name.Substring(3)}.asset", materials);
            PrefabUtility.SaveAsPrefabAsset(root, $"{PrefabFolder}/{name}.prefab");
            Object.DestroyImmediate(root);
        }

        /// <summary>Crystal cliffs: leaning shards packed close on both sides, tallest at the back, glowing seams between.</summary>
        private static void Canyon(Kit kit, float length, int variant)
        {
            for (int side = -1; side <= 1; side += 2)
            {
                int shards = 7 + variant;
                for (int s = 0; s < shards; s++)
                {
                    float z = length * (s + kit.Range(0.1f, 0.9f)) / shards;
                    float x = side * kit.Range(13f, 19f);
                    float h = kit.Range(14f, 38f);
                    float w = kit.Range(3f, 6.5f);
                    Quaternion lean = Quaternion.Euler(kit.Range(-8f, 8f), kit.Range(0f, 45f), side * -kit.Range(4f, 16f));
                    Vector3 shardCentre = new(x, StructureBase + 10f + h * 0.5f, z);
                    kit.Box(s % 3 == 0 ? Role.Accent : Role.Ground, shardCentre, new Vector3(w, h + 20f, w), lean);

                    // Strata: thin bands across the rock, in the leaning frame of the shard itself.
                    for (int band = 1; band <= 3; band++)
                        kit.Box(s % 3 == 0 ? Role.Ground : Role.Accent, shardCentre + lean * new Vector3(0f, (h + 20f) * (band * 0.12f - 0.05f), 0f),
                            new Vector3(w * 1.03f, 0.35f, w * 1.03f), lean);

                    // A crystal crown on some peaks.
                    if (s % 3 == 1)
                    {
                        Vector3 peak = shardCentre + lean * new Vector3(0f, (h + 20f) * 0.5f, 0f);
                        for (int c = 0; c < 3; c++)
                            kit.Box(Role.Glow, peak + new Vector3(kit.Range(-w, w) * 0.3f, kit.Range(0.5f, 2f), kit.Range(-w, w) * 0.3f),
                                new Vector3(0.6f, kit.Range(2.5f, 5f), 0.6f), Quaternion.Euler(kit.Range(-25f, 25f), kit.Range(0f, 90f), kit.Range(-25f, 25f)));
                    }
                    if (s % 2 == 0)
                        kit.Box(Role.Glow, new Vector3(x - side * w * 0.52f, kit.Range(2f, 14f), z), new Vector3(0.12f, kit.Range(5f, 12f), 0.3f), lean);
                }

                // A second, taller wall behind, so the canyon reads as deep from the walkway.
                for (int s = 0; s < 4; s++)
                {
                    float z = length * (s + kit.Range(0f, 1f)) / 4f;
                    float h = kit.Range(40f, 62f);
                    kit.Box(Role.Ground, new Vector3(side * kit.Range(24f, 32f), StructureBase + h * 0.5f, z), new Vector3(kit.Range(7f, 11f), h, kit.Range(6f, 10f)),
                        Quaternion.Euler(0f, kit.Range(0f, 30f), side * -kit.Range(2f, 8f)));
                }

                // Crystals growing low off the cliff foot.
                for (int c = 0; c < 3; c++)
                {
                    Vector3 at = new(side * kit.Range(10.5f, 12.5f), kit.Range(-1f, 1.5f), kit.Range(0f, length));
                    kit.Box(Role.Glow, at, new Vector3(0.7f, kit.Range(2f, 4.5f), 0.7f), Quaternion.Euler(kit.Range(-20f, 20f), kit.Range(0f, 90f), side * -kit.Range(10f, 35f)));
                }
            }

            kit.Beam(new Vector3(variant % 2 == 0 ? -22f : 22f, 40f, length * 0.6f), new Vector2(0.5f, 60f), Quaternion.identity);
            kit.Beam(new Vector3(variant % 2 == 0 ? -22f : 22f, 40f, length * 0.6f), new Vector2(0.5f, 60f), Quaternion.Euler(0f, 90f, 0f));
        }

        /// <summary>
        /// Rings around the walkway, an octagon of ribs with a light inside each. Variant 2 is a
        /// colonnade of a few far-apart rings, so a tunnel zone opens up now and then.
        /// </summary>
        private static void Tunnel(Kit kit, float length, int variant)
        {
            float radius = 12f, centreY = 3.5f;
            int rings = variant == 2 ? 2 : 6;
            for (int r = 0; r < rings; r++)
            {
                float z = length * (r + 0.5f) / rings;
                for (int k = 0; k < 8; k++)
                {
                    float angle = k * Mathf.PI / 4f + Mathf.PI / 8f;
                    if (Mathf.Sin(angle) < -0.5f)
                        continue;   // the walkway is the ring's floor

                    Vector3 at = new(Mathf.Cos(angle) * radius, centreY + Mathf.Sin(angle) * radius, z);
                    Quaternion turn = Quaternion.Euler(0f, 0f, angle * Mathf.Rad2Deg + 90f);
                    float chord = 2f * radius * Mathf.Sin(Mathf.PI / 8f) + 0.4f;
                    kit.Box(Role.Accent, at, new Vector3(chord, 1.3f, 1.1f), turn);
                    kit.Box(Role.Glow, at - at.normalized * 0.0f + (new Vector3(0f, centreY, z) - at).normalized * 0.7f, new Vector3(chord * 0.8f, 0.1f, 0.25f), turn);
                }

                // Feet the ring stands on, down past the walkway's edge.
                for (int side = -1; side <= 1; side += 2)
                    kit.Box(Role.Accent, new Vector3(side * radius * 0.93f, -6f, z), new Vector3(1.2f, 14f, 1.1f));
            }

            if (variant == 2)
                return;

            // Roof panels between rings, every other gap left open to the sky.
            for (int r = 0; r < rings; r++)
            {
                if ((r + variant) % 2 == 1)
                    continue;

                float z = length * (r + 1f) / rings;
                for (int k = 1; k < 7; k++)
                {
                    if (k == 3)
                        continue;   // a skylight down the middle
                    float angle = k * Mathf.PI / 4f + Mathf.PI / 8f;
                    if (Mathf.Sin(angle) < 0.1f)
                        continue;
                    Vector3 at = new(Mathf.Cos(angle) * (radius + 0.4f), centreY + Mathf.Sin(angle) * (radius + 0.4f), z - length / rings * 0.5f);
                    float chord = 2f * radius * Mathf.Sin(Mathf.PI / 8f) + 0.6f;
                    kit.Box(Role.Ground, at, new Vector3(chord, 0.5f, length / rings - 1.1f), Quaternion.Euler(0f, 0f, angle * Mathf.Rad2Deg + 90f));
                }
            }

            // Side walls low down, lit along their top.
            for (int side = -1; side <= 1; side += 2)
            {
                kit.Box(Role.Ground, new Vector3(side * 11.2f, 1.5f, length * 0.5f), new Vector3(0.8f, 4f, length));
                kit.Box(Role.Glow, new Vector3(side * 10.75f, 3.4f, length * 0.5f), new Vector3(0.1f, 0.1f, length));
            }
        }

        /// <summary>A suspension bridge: pylons and cables over a thick sea of cloud, islands floating far out.</summary>
        private static void SkyBridge(Kit kit, float length, int variant)
        {
            // One pair of pylons per segment, alternating where along it they stand.
            float pylonZ = variant == 1 ? length * 0.25f : length * 0.75f;
            for (int side = -1; side <= 1; side += 2)
            {
                float x = side * 11f;
                kit.Box(Role.Accent, new Vector3(x, 8f, pylonZ), new Vector3(1.4f, 34f, 1.4f));
                kit.Box(Role.Glow, new Vector3(x - side * 0.72f, 14f, pylonZ), new Vector3(0.08f, 18f, 0.3f));
                kit.Box(Role.Accent, new Vector3(x, 25.5f, pylonZ), new Vector3(2.2f, 1f, 2.2f));
                kit.Box(Role.Glow, new Vector3(x, 26.6f, pylonZ), new Vector3(0.7f, 1.2f, 0.7f));
                // Banded collars down the pylon.
                for (int collar = 0; collar < 3; collar++)
                    kit.Box(Role.Accent, new Vector3(x, 6f + collar * 6f, pylonZ), new Vector3(1.7f, 0.4f, 1.7f));

                // Cables fanning down to the walkway edge on both sides of the pylon.
                for (int c = 1; c <= 4; c++)
                for (int dir = -1; dir <= 1; dir += 2)
                {
                    Vector3 top = new(x, 24f - c * 0.6f, pylonZ);
                    Vector3 foot = new(side * (WalkwayHalfWidth + 0.3f), 0.6f, pylonZ + dir * c * 4.2f);
                    Vector3 mid = (top + foot) * 0.5f;
                    Quaternion along = Quaternion.LookRotation(foot - top);
                    kit.Box(Role.Glow, mid, new Vector3(0.07f, 0.07f, (foot - top).magnitude), along);
                }

                // Islands far out: a rock with a little spire or a platform on top.
                if (kit.Range(0f, 1f) < 0.8f)
                {
                    Vector3 centre = new(side * kit.Range(55f, 110f), kit.Range(-6f, 22f), kit.Range(-10f, length + 10f));
                    float k = kit.Range(1.2f, 2.4f);
                    FloatingPlatform(kit, centre, k);
                    kit.Box(Role.Accent, centre + new Vector3(0f, 6f * k, 0f), new Vector3(1.4f * k, 11f * k, 1.4f * k));
                    kit.Box(Role.Glow, centre + new Vector3(0f, 11.7f * k, 0f), new Vector3(1.6f * k, 0.3f, 1.6f * k));
                }
            }

            // A crossbeam high over the deck joins the pylon pair into a portal.
            kit.Box(Role.Accent, new Vector3(0f, 23.5f, pylonZ), new Vector3(22f, 1.1f, 1.2f));
            kit.Box(Role.Glow, new Vector3(0f, 22.9f, pylonZ), new Vector3(20f, 0.1f, 0.4f));

            // The cloud sea, thicker and closer than over the skyline.
            Clouds(kit, length);
            Clouds(kit, length);
        }

        /// <summary>Puts every district segment in Pool_Track under its key.</summary>
        private static void RegisterDistrictPools()
        {
            ScriptableObject pool = AssetDatabase.LoadAssetAtPath<ScriptableObject>(DataFolder + "/Pool_Track.asset");
            SerializedObject serialized = new(pool);
            SerializedProperty items = serialized.FindProperty("_items");
            foreach (District district in new[] { District.Canyon, District.Tunnel, District.SkyBridge })
            foreach (string key in TrackConstants.DistrictPoolKeys(district))
            {
                string name = "PB_TrackSegment_" + key.Substring("track.".Length).Replace("canyon", "Canyon").Replace("tunnel", "Tunnel").Replace("bridge", "Bridge");
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabFolder}/{name}.prefab");
                SerializedProperty item = null;
                for (int i = 0; i < items.arraySize; i++)
                    if (items.GetArrayElementAtIndex(i).FindPropertyRelative("PoolKey").stringValue == key)
                        item = items.GetArrayElementAtIndex(i);
                if (item == null)
                {
                    items.arraySize++;
                    item = items.GetArrayElementAtIndex(items.arraySize - 1);
                }

                item.FindPropertyRelative("PoolKey").stringValue = key;
                item.FindPropertyRelative("InitialCreateCount").intValue = 2;   // grows on demand; a district is only on screen for its own zone
                item.FindPropertyRelative("IsExtendable").boolValue = true;
                item.FindPropertyRelative("LazyLoad").boolValue = false;
                item.FindPropertyRelative("IsAddressable").boolValue = false;
                item.FindPropertyRelative("Prefab").objectReferenceValue = prefab;
            }
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(pool);
        }

        private static void BuildWalkway(Kit kit, GameObject root, float length)
        {
            int tiles = 8;
            float tile = length / tiles;
            for (int i = 0; i < tiles; i++)
            {
                float z = tile * (i + 0.5f);
                // Two halves either side of the stripe, with a stepped notch at alternate corners.
                for (int half = -1; half <= 1; half += 2)
                {
                    float x = half * (WalkwayHalfWidth * 0.5f + 0.4f);
                    kit.Box(Role.Ground, new Vector3(x, -0.35f, z), new Vector3(WalkwayHalfWidth - 0.8f, 0.7f, tile - 0.25f));
                    float notchZ = z + (i % 2 == 0 ? 1f : -1f) * (tile * 0.5f - 0.9f);
                    kit.Box(Role.Ground, new Vector3(x + half * 1.2f, -0.33f, notchZ), new Vector3(WalkwayHalfWidth - 3.2f, 0.72f, 1.2f));
                }
            }

            // Centre stripe, slightly sunk, with a thin light along it.
            kit.Box(Role.Accent, new Vector3(0f, -0.38f, length * 0.5f), new Vector3(1.6f, 0.7f, length));
            kit.Box(Role.Glow, new Vector3(0f, 0.0f, length * 0.5f), new Vector3(0.12f, 0.04f, length));

            for (int side = -1; side <= 1; side += 2)
            {
                float x = side * (WalkwayHalfWidth + 0.3f);
                kit.Box(Role.Accent, new Vector3(x, -0.05f, length * 0.5f), new Vector3(0.6f, 0.9f, length));
                kit.Box(Role.Glow, new Vector3(x - side * 0.32f, 0.22f, length * 0.5f), new Vector3(0.08f, 0.08f, length));
                kit.Box(Role.Ground, new Vector3(x + side * 0.15f, 0.45f, length * 0.5f), new Vector3(0.9f, 0.18f, length));
                for (int post = 0; post <= 8; post++)
                {
                    float postZ = length * post / 8f;
                    kit.Box(Role.Accent, new Vector3(x, 0.9f, postZ), new Vector3(0.34f, 1.1f, 0.34f));
                    kit.Box(Role.Glow, new Vector3(x - side * 0.19f, 0.95f, postZ), new Vector3(0.06f, 0.72f, 0.08f));
                }
            }

            // The underside narrows in steps, with fins under each tile.
            kit.Box(Role.Ground, new Vector3(0f, -1.2f, length * 0.5f), new Vector3(WalkwayHalfWidth * 1.5f, 1f, length));
            kit.Box(Role.Ground, new Vector3(0f, -2.1f, length * 0.5f), new Vector3(WalkwayHalfWidth * 0.8f, 0.8f, length));
            for (int i = 0; i < tiles; i++)
                kit.Box(Role.Accent, new Vector3(0f, -2.4f, tile * (i + 0.5f)), new Vector3(WalkwayHalfWidth * 1.3f, 0.5f, 0.4f));

            // The ball needs a floor; the rest of the segment has no collider.
            BoxCollider floor = root.AddComponent<BoxCollider>();
            floor.center = new Vector3(0f, -0.35f, length * 0.5f);
            floor.size = new Vector3(WalkwayHalfWidth * 2f, 0.7f, length);
        }

        private static void BuildBeams(Kit kit, float length, int variant)
        {
            // Two additive rail ribbons share one Beam draw call and sit just above the opaque glow strips.
            for (int side = -1; side <= 1; side += 2)
                kit.Beam(new Vector3(side * WalkwayHalfWidth, 0.31f, length * 0.5f),
                    new Vector2(0.13f, length), Quaternion.Euler(90f, 0f, 0f));

            // Crossed vertical quads read as distant tower-top lasers from every viewing angle.
            float sideX = variant % 2 == 0 ? -31f : 31f;
            kit.Beam(new Vector3(sideX, 37f, length * 0.32f), new Vector2(0.42f, 58f), Quaternion.identity);
            kit.Beam(new Vector3(sideX, 37f, length * 0.32f), new Vector2(0.42f, 58f), Quaternion.Euler(0f, 90f, 0f));
        }

        private static void Landmark(Kit kit, int kind, Vector3 position, float scale)
        {
            switch (kind % 5)
            {
                case 0: SteppedTower(kit, position, scale); break;
                case 1: ArchBridge(kit, position, scale); break;
                case 2: RibbedMonolith(kit, position, scale); break;
                case 3: SpiralColumn(kit, position, scale); break;
                default: SteppedTower(kit, position, scale * 0.8f); break;
            }
        }

        // ---------------------------------------------------------------- kit pieces

        private static void SteppedTower(Kit kit, Vector3 basePosition, float k)
        {
            float width = 9f * k;
            float y = basePosition.y;

            kit.Box(Role.Ground, new Vector3(basePosition.x, y + 3f * k, basePosition.z), new Vector3(width * 1.3f, 6f * k, width * 1.3f));
            kit.Box(Role.Glow, new Vector3(basePosition.x, y + 6.05f * k, basePosition.z), new Vector3(width * 1.32f, 0.2f, width * 1.32f));
            y += 6f * k;

            int tiers = 5;
            for (int t = 0; t < tiers; t++)
            {
                float w = width * (1f - t * 0.16f);
                float h = (7f - t * 0.6f) * k;
                Vector3 centre = new(basePosition.x, y + h * 0.5f, basePosition.z);
                kit.Box(Role.Ground, centre, new Vector3(w, h, w));

                // Lit window bands round each tier, so a tower reads as inhabited from afar.
                for (int band = 0; band < 2; band++)
                    kit.Box(Role.Glow, centre + new Vector3(0f, (band == 0 ? -0.18f : 0.2f) * h, 0f), new Vector3(w * 1.01f, 0.14f * k, w * 1.01f));

                // Grooved inset panels on all four faces.
                for (int face = 0; face < 4; face++)
                {
                    Quaternion turn = Quaternion.Euler(0f, face * 90f, 0f);
                    for (int g = -1; g <= 1; g++)
                    {
                        Vector3 offset = turn * new Vector3(g * w * 0.25f, 0f, w * 0.5f);
                        kit.Box(Role.Accent, centre + offset, new Vector3(w * 0.08f, h * 0.7f, 0.25f), turn);
                    }
                }

                y += h;
                kit.Box(Role.Glow, new Vector3(basePosition.x, y + 0.08f, basePosition.z), new Vector3(w * 0.92f, 0.16f, w * 0.92f));
                kit.Box(Role.Ground, new Vector3(basePosition.x, y + 0.3f, basePosition.z), new Vector3(w * 0.88f, 0.3f, w * 0.88f));
                for (int cornerX = -1; cornerX <= 1; cornerX += 2)
                for (int cornerZ = -1; cornerZ <= 1; cornerZ += 2)
                    kit.Box(Role.Accent, new Vector3(basePosition.x + cornerX * w * 0.42f, y - h * 0.3f, basePosition.z + cornerZ * w * 0.42f), new Vector3(0.28f * k, h * 0.42f, 0.28f * k));
                y += 0.4f;
            }

            for (int s = -1; s <= 1; s++)
            {
                float spire = (s == 0 ? 8f : 5f) * k;
                kit.Box(Role.Accent, new Vector3(basePosition.x + s * width * 0.18f, y + spire * 0.5f, basePosition.z), new Vector3(0.9f * k, spire, 0.9f * k));
                kit.Box(Role.Glow, new Vector3(basePosition.x + s * width * 0.18f, y + spire + 0.35f * k, basePosition.z), new Vector3(0.6f * k, 0.6f * k, 0.6f * k));
            }
        }

        private static void ArchBridge(Kit kit, Vector3 basePosition, float k)
        {
            float span = 9f * k, pillar = 2.4f * k, height = 32f * k, depth = 3f * k;
            int arches = 3;
            float total = arches * span + (arches + 1) * pillar;
            float startZ = basePosition.z - total * 0.5f;
            float top = basePosition.y + height;

            for (int p = 0; p <= arches; p++)
            {
                float z = startZ + pillar * 0.5f + p * (span + pillar);
                kit.Box(Role.Ground, new Vector3(basePosition.x, basePosition.y + height * 0.5f, z), new Vector3(depth, height, pillar));
                kit.Box(Role.Glow, new Vector3(basePosition.x - depth * 0.51f, top - 6f * k, z), new Vector3(0.1f, 4f * k, 0.25f));
            }

            kit.Box(Role.Ground, new Vector3(basePosition.x, top + 1.5f * k, basePosition.z), new Vector3(depth, 3f * k, total));
            kit.Box(Role.Accent, new Vector3(basePosition.x, top + 3.2f * k, basePosition.z), new Vector3(depth * 1.1f, 0.4f * k, total * 1.02f));

            // Each opening is closed at the top by a round arch made of short blocks.
            for (int a = 0; a < arches; a++)
            {
                float centreZ = startZ + pillar + span * 0.5f + a * (span + pillar);
                float radius = span * 0.5f;
                float springY = top - radius;
                for (int b = 0; b <= 8; b++)
                {
                    float angle = Mathf.PI * b / 8f;
                    Vector3 point = new(basePosition.x, springY + Mathf.Sin(angle) * radius, centreZ + Mathf.Cos(angle) * radius);
                    Quaternion tilt = Quaternion.Euler(-(angle * Mathf.Rad2Deg - 90f), 0f, 0f);
                    kit.Box(Role.Accent, point, new Vector3(depth * 0.9f, 1f * k, 2.2f * k), tilt);
                }

                kit.Box(Role.Ground, new Vector3(basePosition.x, top - radius * 0.35f, centreZ), new Vector3(depth * 0.95f, radius * 0.7f, span * 0.25f));
            }
        }

        private static void RibbedMonolith(Kit kit, Vector3 basePosition, float k)
        {
            float height = 46f * k, width = 10f * k, depth = 6f * k;
            kit.Box(Role.Ground, basePosition + new Vector3(0f, height * 0.5f, 0f), new Vector3(depth, height, width));

            // Ribs rising in steps towards the track side.
            for (int r = 0; r < 5; r++)
            {
                float ribHeight = height * (0.95f - r * 0.1f);
                float z = (r - 2) * width * 0.2f;
                kit.Box(Role.Accent, basePosition + new Vector3(-depth * 0.55f, ribHeight * 0.5f, z), new Vector3(depth * 0.25f, ribHeight, width * 0.08f));
            }

            kit.Box(Role.Glow, basePosition + new Vector3(-depth * 0.51f, height * 0.6f, width * 0.42f), new Vector3(0.1f, height * 0.5f, 0.3f));

            // Window rows on both long faces, and a cap that catches the light.
            for (int row = 0; row < 7; row++)
                kit.Box(Role.Glow, basePosition + new Vector3(0f, height * (0.55f + row * 0.06f), 0f), new Vector3(depth * 1.02f, 0.12f * k, width * 0.7f));
            kit.Box(Role.Accent, basePosition + new Vector3(0f, height + 0.4f * k, 0f), new Vector3(depth * 1.15f, 0.8f * k, width * 1.08f));
            kit.Box(Role.Accent, basePosition + new Vector3(0f, height * 0.25f, 0f), new Vector3(depth * 1.4f, height * 0.5f, width * 0.5f));
        }

        private static void SpiralColumn(Kit kit, Vector3 basePosition, float k)
        {
            float y = basePosition.y;
            for (int b = 0; b < 16; b++)
            {
                float h = 2.6f * k;
                Quaternion turn = Quaternion.Euler(0f, b * 14f, 0f);
                kit.Box(b % 4 == 3 ? Role.Accent : Role.Ground, new Vector3(basePosition.x, y + h * 0.5f, basePosition.z), new Vector3(4f * k, h, 4f * k), turn);
                if (b % 4 == 3)
                    kit.Box(Role.Glow, new Vector3(basePosition.x, y + h + 0.05f, basePosition.z), new Vector3(3.6f * k, 0.12f, 3.6f * k), turn);
                y += h;
            }
        }

        private static void FloatingPlatform(Kit kit, Vector3 centre, float k)
        {
            float w = 10f * k;
            kit.Box(Role.Ground, centre, new Vector3(w, 1f * k, w));
            kit.Box(Role.Glow, centre + new Vector3(0f, 0.52f * k, 0f), new Vector3(w * 0.98f, 0.06f, w * 0.98f));
            kit.Box(Role.Accent, centre + new Vector3(0f, 0.55f * k, 0f), new Vector3(w * 0.6f, 0.1f, w * 0.6f));
            kit.Box(Role.Glow, centre - new Vector3(0f, 0.65f * k, 0f), new Vector3(w * 0.36f, 0.9f * k, w * 0.36f));
            for (int s = 1; s <= 3; s++)
                kit.Box(Role.Ground, centre - new Vector3(0f, (0.5f + s * 0.9f) * k, 0f), new Vector3(w * (1f - s * 0.24f), 0.9f * k, w * (1f - s * 0.24f)));
        }

        private static void Fragments(Kit kit, Vector3 centre)
        {
            for (int f = 0; f < 4; f++)
            {
                Vector3 offset = new(kit.Range(-5f, 5f), kit.Range(-3f, 3f), kit.Range(-5f, 5f));
                Vector3 size = new(kit.Range(0.8f, 3f), kit.Range(0.4f, 1.2f), kit.Range(0.8f, 3f));
                Quaternion turn = Quaternion.Euler(kit.Range(-25f, 25f), kit.Range(0f, 90f), kit.Range(-25f, 25f));
                kit.Box(f == 0 ? Role.Accent : Role.Ground, centre + offset, size, turn);
            }
        }

        private static void Gate(Kit kit, float z)
        {
            for (int side = -1; side <= 1; side += 2)
            {
                kit.Box(Role.Ground, new Vector3(side * 11f, 5f, z), new Vector3(1.6f, 14f, 2f));
                kit.Box(Role.Glow, new Vector3(side * 10.15f, 5f, z), new Vector3(0.08f, 10f, 0.3f));
            }

            float radius = 11f;
            for (int b = 0; b <= 12; b++)
            {
                float angle = Mathf.PI * b / 12f;
                Vector3 point = new(Mathf.Cos(angle) * radius, 12f + Mathf.Sin(angle) * radius * 0.45f, z);
                Quaternion tilt = Quaternion.Euler(0f, 0f, angle * Mathf.Rad2Deg - 90f);
                kit.Box(Role.Accent, point, new Vector3(3.2f, 1.2f, 2.2f), tilt);
                if (b % 2 == 0)
                    kit.Box(Role.Glow, point + new Vector3(0f, 0f, -1.13f), new Vector3(1.6f, 0.14f, 0.08f), tilt);
            }

            kit.Box(Role.Glow, new Vector3(0f, 11.6f, z), new Vector3(18f, 0.1f, 0.3f));
        }

        private static void Clouds(Kit kit, float length)
        {
            int banks = 9;
            for (int c = 0; c < banks; c++)
            {
                float side = c % 2 == 0 ? -1f : 1f;
                Vector3 centre = new(side * kit.Range(10f, 85f), kit.Range(-9f, -4f), kit.Range(-4f, length + 4f));
                int puffs = 3 + kit.Next(3);
                for (int p = 0; p < puffs; p++)
                {
                    Vector3 offset = new(kit.Range(-9f, 9f), kit.Range(-1.5f, 2f), kit.Range(-6f, 6f));
                    float size = kit.Range(9f, 20f);
                    kit.Sphere(Role.Cloud, centre + offset, new Vector3(size, size * kit.Range(0.3f, 0.45f), size * kit.Range(0.7f, 1f)));
                }
            }
        }

        // ---------------------------------------------------------------- themes

        private static void BuildThemes()
        {
            CD_TrackThemes themes = AssetDatabase.LoadAssetAtPath<CD_TrackThemes>(ThemesPath);
            bool isNew = themes == null;
            if (isNew)
                themes = ScriptableObject.CreateInstance<CD_TrackThemes>();

            // A colour journey of eight zones, each paired with what it is built of: cool and open
            // first, then warm cliffs, a burning tunnel, a violet bridge, neon night and on.
            themes.Themes.Clear();
            themes.Themes.Add(Theme("Glacier", District.Skyline, C(0.86f, 0.93f, 0.96f), C(0.1f, 0.6f, 0.62f), C(0.25f, 1.8f, 1.9f), C(0.92f, 0.96f, 1f),
                C(0.52f, 0.76f, 0.92f), C(0.7f, 0.86f, 0.96f), C(0.62f, 0.78f, 0.86f), C(0.35f, 0.48f, 0.58f), C(1f, 0.98f, 0.94f)));
            themes.Themes.Add(Theme("Coral Canyon", District.Canyon, C(0.98f, 0.7f, 0.62f), C(0.78f, 0.2f, 0.42f), C(2.2f, 1.2f, 0.3f), C(1f, 0.82f, 0.75f),
                C(0.98f, 0.66f, 0.55f), C(1f, 0.76f, 0.65f), C(0.92f, 0.58f, 0.52f), C(0.42f, 0.2f, 0.25f), C(1f, 0.85f, 0.68f)));
            themes.Themes.Add(Theme("Ember Tunnel", District.Tunnel, C(0.24f, 0.18f, 0.2f), C(0.78f, 0.3f, 0.1f), C(3f, 0.95f, 0.15f), C(0.5f, 0.25f, 0.2f),
                C(0.5f, 0.16f, 0.1f), C(0.75f, 0.38f, 0.25f), C(0.55f, 0.25f, 0.18f), C(0.15f, 0.06f, 0.05f), C(1f, 0.6f, 0.35f)));
            themes.Themes.Add(Theme("Violet Bridge", District.SkyBridge, C(0.74f, 0.64f, 0.94f), C(0.32f, 0.2f, 0.68f), C(2.2f, 0.5f, 1.8f), C(0.82f, 0.68f, 0.95f),
                C(0.42f, 0.28f, 0.66f), C(0.7f, 0.55f, 0.88f), C(0.55f, 0.4f, 0.72f), C(0.2f, 0.12f, 0.32f), C(1f, 0.75f, 0.9f)));
            themes.Themes.Add(Theme("Neon Night", District.Skyline, C(0.13f, 0.15f, 0.3f), C(0.1f, 0.4f, 0.85f), C(2.4f, 0.3f, 1.8f), C(0.18f, 0.2f, 0.42f),
                C(0.03f, 0.04f, 0.13f), C(0.2f, 0.24f, 0.5f), C(0.14f, 0.15f, 0.34f), C(0.04f, 0.04f, 0.1f), C(0.5f, 0.6f, 1f)));
            themes.Themes.Add(Theme("Aurora Canyon", District.Canyon, C(0.3f, 0.4f, 0.5f), C(0.08f, 0.62f, 0.46f), C(0.3f, 2.3f, 1.1f), C(0.32f, 0.48f, 0.56f),
                C(0.06f, 0.22f, 0.3f), C(0.25f, 0.48f, 0.52f), C(0.2f, 0.32f, 0.42f), C(0.05f, 0.1f, 0.12f), C(0.6f, 1f, 0.85f)));
            themes.Themes.Add(Theme("Gold Tunnel", District.Tunnel, C(0.96f, 0.82f, 0.56f), C(0.72f, 0.36f, 0.18f), C(2.4f, 1.5f, 0.4f), C(1f, 0.9f, 0.72f),
                C(0.95f, 0.74f, 0.45f), C(1f, 0.85f, 0.62f), C(0.85f, 0.66f, 0.45f), C(0.4f, 0.26f, 0.15f), C(1f, 0.9f, 0.7f)));
            themes.Themes.Add(Theme("Storm Bridge", District.SkyBridge, C(0.5f, 0.56f, 0.64f), C(0.22f, 0.26f, 0.32f), C(2.4f, 1.9f, 0.3f), C(0.55f, 0.6f, 0.68f),
                C(0.32f, 0.38f, 0.46f), C(0.5f, 0.56f, 0.64f), C(0.4f, 0.44f, 0.5f), C(0.12f, 0.13f, 0.15f), C(0.9f, 0.92f, 1f)));
            themes.ThemeLength = 250f;
            themes.BlendShare = 0.3f;


            if (isNew)
                AssetDatabase.CreateAsset(themes, ThemesPath);
            else
                EditorUtility.SetDirty(themes);
        }

        private static Color C(float r, float g, float b) => new(r, g, b);

        private static TrackThemeCVO Theme(string name, District district, Color ground, Color accent, Color glow, Color cloud,
            Color sky, Color ambientSky, Color ambientEquator, Color ambientGround, Color sun) => new()
        {
            Name = name, District = district, Ground = ground, Accent = accent, Glow = glow, Cloud = cloud, Sky = sky,
            AmbientSky = ambientSky, AmbientEquator = ambientEquator, AmbientGround = ambientGround, Sun = sun,
        };

        // ---------------------------------------------------------------- helpers

        private static Material LitMaterial(string name, float smoothness, float metallic, bool emissive)
        {
            string path = $"{ArtFolder}/{name}.mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                AssetDatabase.CreateAsset(material, path);
            }

            material.SetColor("_BaseColor", Color.white);
            material.SetFloat("_Smoothness", smoothness);
            material.SetFloat("_Metallic", metallic);
            material.EnableKeyword("_ENVIRONMENTREFLECTIONS_OFF");
            material.DisableKeyword("_ENVIRONMENTREFLECTIONS_OFF");
            if (emissive)
            {
                material.EnableKeyword("_EMISSION");
                material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
                material.SetColor("_EmissionColor", Color.white);
            }

            EditorUtility.SetDirty(material);
            return material;
        }

        private static Material BeamMaterial()
        {
            string path = $"{ArtFolder}/MT_Track_Beam.mat";
            Shader shader = AssetDatabase.LoadAssetAtPath<Shader>($"{ArtFolder}/Shader_TrackBeam.shader");
            if (shader == null)
                throw new System.InvalidOperationException("Shader_TrackBeam is missing.");

            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(shader) { name = "MT_Track_Beam" };
                AssetDatabase.CreateAsset(material, path);
            }
            else
            {
                material.shader = shader;
            }

            material.SetFloat("_PulseSpeed", 1.15f);
            material.SetFloat("_Core", 0.24f);
            material.enableInstancing = true;
            EditorUtility.SetDirty(material);
            return material;
        }

        private static Mesh BeamQuad()
        {
            Mesh mesh = new() { name = "SM_Track_BeamQuad" };
            mesh.vertices = new[]
            {
                new Vector3(-0.5f, -0.5f, 0f), new Vector3(0.5f, -0.5f, 0f),
                new Vector3(-0.5f, 0.5f, 0f), new Vector3(0.5f, 0.5f, 0f),
            };
            mesh.uv = new[] { new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, 1f), new Vector2(1f, 1f) };
            mesh.triangles = new[] { 0, 2, 1, 1, 2, 3 };
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        /// <summary>A unit-diameter sphere with few vertices, smooth-shaded.</summary>
        private static Mesh LowSphere(int longitude, int latitude)
        {
            List<Vector3> vertices = new();
            List<int> triangles = new();

            for (int lat = 0; lat <= latitude; lat++)
            {
                float theta = Mathf.PI * lat / latitude;
                for (int lon = 0; lon <= longitude; lon++)
                {
                    float phi = 2f * Mathf.PI * lon / longitude;
                    vertices.Add(new Vector3(Mathf.Sin(theta) * Mathf.Cos(phi), Mathf.Cos(theta), Mathf.Sin(theta) * Mathf.Sin(phi)) * 0.5f);
                }
            }

            for (int lat = 0; lat < latitude; lat++)
            for (int lon = 0; lon < longitude; lon++)
            {
                int a = lat * (longitude + 1) + lon;
                int b = a + longitude + 1;
                triangles.AddRange(new[] { a, a + 1, b, b, a + 1, b + 1 });
            }

            Mesh mesh = new();
            mesh.SetVertices(vertices);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static void EnsureFolder(string path, string name)
        {
            if (!AssetDatabase.IsValidFolder(path))
                AssetDatabase.CreateFolder(ModuleFolder, name);
        }

        internal enum Role
        {
            Ground = 0,
            Accent = 1,
            Glow = 2,
            Cloud = 3,
            Beam = 4,
        }

        /// <summary>Collects boxes and spheres per role, then merges each role into one mesh.</summary>
        internal class Kit
        {
            private static readonly string[] RoleNames = { "Ground", "Accent", "Glow", "Cloud", "Beam" };

            private readonly Mesh _cube;
            private readonly Mesh _sphere;
            private readonly Mesh _beam;
            private readonly System.Random _random;
            private readonly List<CombineInstance>[] _parts = { new(), new(), new(), new(), new() };

            public Kit(Mesh cube, Mesh sphere, Mesh beam, System.Random random)
            {
                _cube = cube;
                _sphere = sphere;
                _beam = beam;
                _random = random;
            }

            public float Range(float min, float max) => min + (float) _random.NextDouble() * (max - min);

            public int Next(int max) => _random.Next(max);

            public void Box(Role role, Vector3 position, Vector3 size, Quaternion? rotation = null) =>
                Add(role, _cube, position, size, rotation ?? Quaternion.identity);

            public void Sphere(Role role, Vector3 position, Vector3 size) => Add(role, _sphere, position, size, Quaternion.identity);

            public void Beam(Vector3 position, Vector2 size, Quaternion rotation) =>
                Add(Role.Beam, _beam, position, new Vector3(size.x, size.y, 1f), rotation);

            private void Add(Role role, Mesh mesh, Vector3 position, Vector3 size, Quaternion rotation) =>
                _parts[(int) role].Add(new CombineInstance
                {
                    mesh = mesh,
                    transform = Matrix4x4.TRS(position, rotation, new Vector3(Mathf.Abs(size.x), Mathf.Abs(size.y), Mathf.Abs(size.z))),
                });

            /// <summary>Writes one mesh per role into <paramref name="meshPath"/> and hangs a renderer for each under the root.</summary>
            public void Save(GameObject root, string meshPath, Material[] materials)
            {
                AssetDatabase.DeleteAsset(meshPath);
                Renderer[][] roles = new Renderer[_parts.Length][];
                bool first = true;

                for (int r = 0; r < _parts.Length; r++)
                {
                    Mesh merged = new() { name = $"SM_{root.name.Substring(3)}_{RoleNames[r]}", indexFormat = IndexFormat.UInt32 };
                    merged.CombineMeshes(_parts[r].ToArray(), true, true);
                    merged.RecalculateBounds();

                    if (first) AssetDatabase.CreateAsset(merged, meshPath);
                    else AssetDatabase.AddObjectToAsset(merged, meshPath);
                    first = false;

                    GameObject child = new(RoleNames[r]);
                    child.transform.SetParent(root.transform, false);
                    child.AddComponent<MeshFilter>().sharedMesh = merged;
                    MeshRenderer renderer = child.AddComponent<MeshRenderer>();
                    renderer.sharedMaterial = materials[r];
                    renderer.shadowCastingMode = r == (int) Role.Cloud || r == (int) Role.Beam
                        ? ShadowCastingMode.Off
                        : ShadowCastingMode.On;
                    renderer.receiveShadows = r != (int) Role.Beam;
                    roles[r] = new Renderer[] { renderer };
                }

                TrackSegment segment = root.AddComponent<TrackSegment>();
                SerializedObject serialized = new(segment);
                Fill(serialized.FindProperty("_ground"), roles[(int) Role.Ground]);
                Fill(serialized.FindProperty("_accent"), roles[(int) Role.Accent]);
                Fill(serialized.FindProperty("_glow"), roles[(int) Role.Glow]);
                Fill(serialized.FindProperty("_cloud"), roles[(int) Role.Cloud]);
                Fill(serialized.FindProperty("_beams"), roles[(int) Role.Beam]);
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }

            private static void Fill(SerializedProperty array, Renderer[] renderers)
            {
                array.arraySize = renderers.Length;
                for (int i = 0; i < renderers.Length; i++)
                    array.GetArrayElementAtIndex(i).objectReferenceValue = renderers[i];
            }
        }
    }
}
#endif
