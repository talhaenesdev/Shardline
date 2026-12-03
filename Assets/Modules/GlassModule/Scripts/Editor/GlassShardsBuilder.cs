#if UNITY_EDITOR
using System.Collections.Generic;
using Modules.GlassModule.Constants;
using Modules.GlassModule.Entities;
using UnityEditor;
using UnityEngine;

namespace Modules.GlassModule.Editor
{
    /// <summary>
    /// Writes the glass material, the whole pane mesh and the pre-fractured pane. The pane is cut
    /// with a 2D Voronoi diagram in its own plane and each cell is extruded to the pane's thickness,
    /// so every shard is a convex prism its MeshCollider can take as it is.
    /// </summary>
    internal class GlassShardsBuilder
    {
        private const string ArtFolder      = "Assets/Modules/GlassModule/Art";
        private const string MaterialPath   = ArtFolder + "/MT_Glass.mat";
        private const string MeshesPath     = ArtFolder + "/SM_GlassShards.asset";
        private const string ShardsPrefab   = "Assets/Modules/GlassModule/Prefabs/PB_GlassPane_Shattered.prefab";
        private const string PanePrefab     = "Assets/Modules/GlassModule/Prefabs/PB_GlassPane.prefab";

        /// <summary>
        /// The shatter shockwave's material. It has to be an asset the prefab references: that
        /// reference is what puts its particle shader into the build.
        /// </summary>
        private const string ShockwaveMaterialPath = "Assets/Modules/GlassModule/Art/MT_FX_Shockwave.mat";

        private readonly int _cellCount;
        private readonly int _seed;

        public GlassShardsBuilder(int cellCount, int seed)
        {
            _cellCount = cellCount;
            _seed = seed;
        }

        [MenuItem("Tools/FlowIoC-Modules/Glass/Build Glass Prefabs")]
        private static void BuildFromMenu() => new GlassShardsBuilder(18, 7).Build();

        public static void BuildPolished() => new GlassShardsBuilder(24, 7).Build();

        public void Build()
        {
            if (!AssetDatabase.IsValidFolder(ArtFolder))
                AssetDatabase.CreateFolder("Assets/Modules/GlassModule", "Art");

            Material material = BuildMaterial();
            Vector3 size = GlassConstants.PaneSize;

            List<Mesh> meshes = new();
            List<Vector3> centres = new();
            foreach (List<Vector2> cell in CutCells(size))
            {
                Vector2 centre = Centroid(cell);
                Mesh mesh = Extrude(cell, centre, size.z);
                mesh.name = $"SM_GlassShard_{meshes.Count:00}";
                meshes.Add(mesh);
                centres.Add(centre);
            }

            Mesh whole = Extrude(Rectangle(size), Vector2.zero, size.z);
            whole.name = "SM_GlassPane";

            AssetDatabase.DeleteAsset(MeshesPath);
            AssetDatabase.CreateAsset(whole, MeshesPath);
            foreach (Mesh mesh in meshes)
                AssetDatabase.AddObjectToAsset(mesh, MeshesPath);
            AssetDatabase.SaveAssets();

            SaveShardsPrefab(meshes, centres, material, size, ShardsPrefab);
            SavePanePrefab(whole, material);
            SaveCrystalPrefab();

            AssetDatabase.SaveAssets();
            Debug.Log($"GlassShardsBuilder - wrote {meshes.Count} shards to {ShardsPrefab} and the pane to {PanePrefab}.");
        }

        private static Material BuildMaterial()
        {
            Material material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (material != null)
                return material;

            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            material.SetFloat("_Surface", 1f);
            material.SetFloat("_Blend", 0f);
            material.SetFloat("_SrcBlend", (float) UnityEngine.Rendering.BlendMode.SrcAlpha);
            material.SetFloat("_DstBlend", (float) UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            material.SetFloat("_ZWrite", 0f);
            material.SetFloat("_Cull", 0f);
            material.SetFloat("_Smoothness", 0.95f);
            material.SetFloat("_Metallic", 0f);
            material.SetColor("_BaseColor", new Color(0.72f, 0.9f, 1f, 0.28f));
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.SetOverrideTag("RenderType", "Transparent");
            material.renderQueue = (int) UnityEngine.Rendering.RenderQueue.Transparent;

            AssetDatabase.CreateAsset(material, MaterialPath);
            return material;
        }

        private IEnumerable<List<Vector2>> CutCells(Vector3 size)
        {
            System.Random random = new(_seed);
            Vector2 half = new(size.x * 0.5f, size.y * 0.5f);

            Vector2[] seeds = new Vector2[_cellCount];
            for (int i = 0; i < seeds.Length; i++)
                seeds[i] = new Vector2(Lerp(random, -half.x, half.x), Lerp(random, -half.y, half.y));

            for (int i = 0; i < seeds.Length; i++)
            {
                List<Vector2> cell = Rectangle(size);
                for (int j = 0; j < seeds.Length && cell.Count >= 3; j++)
                {
                    if (i != j)
                        cell = ClipCloserTo(cell, seeds[i], seeds[j]);
                }

                if (cell.Count >= 3)
                    yield return cell;
            }
        }

        private static float Lerp(System.Random random, float a, float b) => a + (float) random.NextDouble() * (b - a);

        private static List<Vector2> Rectangle(Vector3 size)
        {
            float x = size.x * 0.5f, y = size.y * 0.5f;
            float bevel = Mathf.Min(x, y) * 0.18f;
            return new List<Vector2>
            {
                new(-x + bevel, -y), new(x - bevel, -y), new(x, -y + bevel), new(x, y - bevel),
                new(x - bevel, y), new(-x + bevel, y), new(-x, y - bevel), new(-x, -y + bevel),
            };
        }

        /// <summary>Keeps the part of the polygon nearer <paramref name="own"/> than <paramref name="other"/>.</summary>
        internal static List<Vector2> ClipCloserTo(List<Vector2> polygon, Vector2 own, Vector2 other)
        {
            Vector2 normal = other - own;
            float limit = Vector2.Dot(normal, (own + other) * 0.5f);
            List<Vector2> result = new();

            for (int i = 0; i < polygon.Count; i++)
            {
                Vector2 a = polygon[i];
                Vector2 b = polygon[(i + 1) % polygon.Count];
                float da = Vector2.Dot(normal, a) - limit;
                float db = Vector2.Dot(normal, b) - limit;

                if (da <= 0f)
                    result.Add(a);
                if ((da < 0f && db > 0f) || (da > 0f && db < 0f))
                    result.Add(Vector2.Lerp(a, b, da / (da - db)));
            }

            return result;
        }

        internal static Vector2 Centroid(List<Vector2> polygon)
        {
            Vector2 sum = Vector2.zero;
            foreach (Vector2 point in polygon)
                sum += point;
            return sum / polygon.Count;
        }

        /// <summary>
        /// A prism of the polygon, centred on <paramref name="centre"/>, with flat-shaded faces. UVs
        /// span the whole pane, so a shard carries the part of the pane it was cut from and a
        /// shader's edge glow sits on the pane's border rather than everywhere.
        /// </summary>
        internal static Mesh Extrude(List<Vector2> polygon, Vector2 centre, float thickness)
        {
            float front = -thickness * 0.5f, back = thickness * 0.5f;
            Vector3 paneSize = GlassConstants.PaneSize;
            List<Vector3> vertices = new();
            List<Vector3> normals = new();
            List<Vector2> uvs = new();
            List<int> triangles = new();

            Vector2 PaneUv(Vector2 local) => new(local.x / paneSize.x + 0.5f, local.y / paneSize.y + 0.5f);

            void Cap(float z, Vector3 normal, bool flip)
            {
                int start = vertices.Count;
                foreach (Vector2 point in polygon)
                {
                    vertices.Add(new Vector3(point.x - centre.x, point.y - centre.y, z));
                    normals.Add(normal);
                    uvs.Add(PaneUv(point));
                }

                for (int i = 1; i < polygon.Count - 1; i++)
                {
                    if (flip) triangles.AddRange(new[] { start, start + i + 1, start + i });
                    else      triangles.AddRange(new[] { start, start + i, start + i + 1 });
                }
            }

            Cap(front, Vector3.back, true);
            Cap(back, Vector3.forward, false);

            for (int i = 0; i < polygon.Count; i++)
            {
                Vector2 a = polygon[i] - centre;
                Vector2 b = polygon[(i + 1) % polygon.Count] - centre;
                Vector2 edge = b - a;
                Vector3 normal = new Vector3(edge.y, -edge.x, 0f).normalized;

                int start = vertices.Count;
                vertices.Add(new Vector3(a.x, a.y, front));
                vertices.Add(new Vector3(b.x, b.y, front));
                vertices.Add(new Vector3(b.x, b.y, back));
                vertices.Add(new Vector3(a.x, a.y, back));
                for (int n = 0; n < 4; n++)
                    normals.Add(normal);

                // Side faces are cut edges: give them the pane border's UV so they glow as rims.
                uvs.Add(Vector2.zero);
                uvs.Add(Vector2.zero);
                uvs.Add(Vector2.zero);
                uvs.Add(Vector2.zero);

                triangles.AddRange(new[] { start, start + 2, start + 1, start, start + 3, start + 2 });
            }

            Mesh mesh = new();
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            return mesh;
        }

        internal static void SaveShardsPrefab(List<Mesh> meshes, List<Vector3> centres, Material material, Vector3 size, string path)
        {
            GameObject root = new(System.IO.Path.GetFileNameWithoutExtension(path));
            GlassShards shards = root.AddComponent<GlassShards>();
            SerializedObject serializedShards = new(shards);
            serializedShards.FindProperty("_shockwaveMaterial").objectReferenceValue =
                AssetDatabase.LoadAssetAtPath<Material>(ShockwaveMaterialPath);
            serializedShards.ApplyModifiedPropertiesWithoutUndo();
            float paneArea = size.x * size.y;

            for (int i = 0; i < meshes.Count; i++)
            {
                GameObject piece = new(meshes[i].name);
                piece.transform.SetParent(root.transform, false);
                piece.transform.localPosition = centres[i];
                piece.AddComponent<MeshFilter>().sharedMesh = meshes[i];
                piece.AddComponent<MeshRenderer>().sharedMaterial = material;

                MeshCollider collider = piece.AddComponent<MeshCollider>();
                collider.sharedMesh = meshes[i];
                collider.convex = true;

                Rigidbody body = piece.AddComponent<Rigidbody>();
                Vector3 extent = meshes[i].bounds.size;
                body.mass = Mathf.Max(0.02f, extent.x * extent.y / paneArea);
                body.interpolation = RigidbodyInterpolation.Interpolate;
            }

            PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
        }

        private const string CrystalPrefab   = "Assets/Modules/GlassModule/Prefabs/PB_GlassCrystal.prefab";
        private const string CrystalMesh     = "Assets/Modules/GlassModule/Art/SM_GlassCrystal.asset";
        private const string CrystalMaterial = "Assets/Modules/GlassModule/Art/MT_GlassCrystal.mat";

        /// <summary>
        /// The crystal pickup after the Art Brief 2 reference: a faceted double pyramid that glows
        /// cyan from inside, spinning and bobbing on a generous trigger so it is easy to hit.
        /// </summary>
        private static void SaveCrystalPrefab()
        {
            Mesh mesh = CrystalShape();
            AssetDatabase.DeleteAsset(CrystalMesh);
            AssetDatabase.CreateAsset(mesh, CrystalMesh);

            Material material = AssetDatabase.LoadAssetAtPath<Material>(CrystalMaterial);
            if (material == null)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                material.SetColor("_BaseColor", new Color(0.55f, 0.95f, 1f, 1f));
                material.SetFloat("_Smoothness", 0.95f);
                material.SetFloat("_Metallic", 0.2f);
                material.EnableKeyword("_EMISSION");
                material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
                material.SetColor("_EmissionColor", new Color(0.2f, 1.6f, 2.2f));
                AssetDatabase.CreateAsset(material, CrystalMaterial);
            }

            GameObject root = new("PB_GlassCrystal");
            SphereCollider trigger = root.AddComponent<SphereCollider>();
            trigger.radius = 0.75f;
            trigger.isTrigger = true;
            root.AddComponent<GlassPane>();

            GameObject body = new("Body");
            body.transform.SetParent(root.transform, false);
            body.AddComponent<MeshFilter>().sharedMesh = mesh;
            body.AddComponent<MeshRenderer>().sharedMaterial = material;

            CrystalSpin spin = root.AddComponent<CrystalSpin>();
            SerializedObject serializedSpin = new(spin);
            serializedSpin.FindProperty("_body").objectReferenceValue = body.transform;
            serializedSpin.ApplyModifiedPropertiesWithoutUndo();

            PrefabUtility.SaveAsPrefabAsset(root, CrystalPrefab);
            Object.DestroyImmediate(root);
        }

        /// <summary>A six-sided double pyramid, taller than wide, flat-shaded so every facet catches light.</summary>
        private static Mesh CrystalShape()
        {
            const int sides = 6;
            Vector3 top = new(0f, 0.7f, 0f), bottom = new(0f, -0.45f, 0f);
            List<Vector3> vertices = new();
            List<int> triangles = new();

            void Face(Vector3 a, Vector3 b, Vector3 c)
            {
                int start = vertices.Count;
                vertices.Add(a); vertices.Add(b); vertices.Add(c);
                triangles.AddRange(new[] { start, start + 1, start + 2 });
            }

            for (int i = 0; i < sides; i++)
            {
                float a0 = Mathf.PI * 2f * i / sides, a1 = Mathf.PI * 2f * (i + 1) / sides;
                Vector3 p0 = new(Mathf.Cos(a0) * 0.38f, 0.05f, Mathf.Sin(a0) * 0.38f);
                Vector3 p1 = new(Mathf.Cos(a1) * 0.38f, 0.05f, Mathf.Sin(a1) * 0.38f);
                Face(top, p1, p0);
                Face(bottom, p0, p1);
            }

            Mesh mesh = new() { name = "SM_GlassCrystal" };
            mesh.SetVertices(vertices);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static void SavePanePrefab(Mesh whole, Material material)
        {
            GameObject pane = new("PB_GlassPane");
            pane.AddComponent<MeshFilter>().sharedMesh = whole;
            MeshRenderer renderer = pane.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;

            BoxCollider collider = pane.AddComponent<BoxCollider>();
            // Deep on purpose: a ball covers most of a metre each physics step, and a trigger as
            // thin as the glass would let it pass between two steps without a hit.
            collider.size = new Vector3(GlassConstants.PaneSize.x, GlassConstants.PaneSize.y, 1.2f);
            collider.isTrigger = true;

            List<Vector2> outline = Rectangle(GlassConstants.PaneSize);
            pane.AddComponent<GlassPane>().SetOutline(outline.ToArray(), new[] { outline.Count });

            PrefabUtility.SaveAsPrefabAsset(pane, PanePrefab);
            Object.DestroyImmediate(pane);
        }
    }
}
#endif
