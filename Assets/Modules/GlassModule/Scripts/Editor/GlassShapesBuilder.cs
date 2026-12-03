#if UNITY_EDITOR
using System.Collections.Generic;
using FlowIoC.PoolModule.Data.UnityObjects;
using Modules.GlassModule.Constants;
using Modules.GlassModule.Entities;
using UnityEditor;
using UnityEngine;

namespace Modules.GlassModule.Editor
{
    /// <summary>
    /// Writes a pane prefab for every glass shape, a glowing rim along its outline, and a shattered
    /// prefab cut to that same outline, and lists both in Pool_Glass. A shape is a few convex
    /// pieces extruded and merged, because the extruder fans each cap from its first corner; a
    /// concave outline - a plus, stairs, an arch, a ring - is cut into convex parts first. Every
    /// shape fits inside PaneSize, so the one trigger size serves all.
    /// </summary>
    internal class GlassShapesBuilder
    {
        private const string MaterialPath = "Assets/Modules/GlassModule/Art/MT_Glass.mat";
        private const string FramePath    = "Assets/Modules/GlassModule/Art/MT_GlassFrame.mat";
        private const string MeshesPath   = "Assets/Modules/GlassModule/Art/SM_GlassShapes.asset";
        private const string ShardsPath   = "Assets/Modules/GlassModule/Art/SM_GlassShapeShards.asset";
        private const string PrefabFolder = "Assets/Modules/GlassModule/Prefabs";
        private const string PoolPath     = "Assets/Modules/GlassModule/Scriptables/Pool_Glass.asset";

        /// <summary>How wide the glowing rim along a shape's outline is, in metres.</summary>
        private const float FrameWidth = 0.07f;

        /// <summary>How many Voronoi seeds each shape is cut around.</summary>
        private const int ShardSeeds = 20;

        [MenuItem("Tools/FlowIoC-Modules/Glass/Build Glass Shapes")]
        private static void BuildFromMenu() => new GlassShapesBuilder().Build();

        public void Build()
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            Material frameMaterial = BuildFrameMaterial();
            float depth = GlassConstants.PaneSize.z;

            var shapes = new List<(string name, List<List<Vector2>> parts)>
            {
                ("Hexagon",  new() { Ellipse(6, 0.8f, 1.05f, 90f) }),
                ("Disc",     new() { Ellipse(28, 0.85f, 0.85f, 0f) }),
                ("Diamond",  new() { Poly(0f, 1.1f, -0.8f, 0f, 0f, -1.1f, 0.8f, 0f) }),
                ("Triangle", new() { Poly(0f, 1.05f, -0.8f, -1.05f, 0.8f, -1.05f) }),
                ("Cone",     new() { Poly(-0.22f, 1.1f, -0.8f, -1.1f, 0.8f, -1.1f, 0.22f, 1.1f) }),
                ("Plus",     Plus()),
                ("Stairs",   Stairs()),
                ("Arch",     Arch()),
                ("Ring",     Ring()),
            };

            AssetDatabase.DeleteAsset(MeshesPath);
            AssetDatabase.DeleteAsset(ShardsPath);
            var meshes = new List<Mesh>();
            var frames = new List<Mesh>();
            var shards = new List<(List<Mesh> meshes, List<Vector3> centres)>();
            bool shardsAssetMade = false;

            foreach (var shape in shapes)
            {
                var combine = new List<CombineInstance>();
                foreach (List<Vector2> part in shape.parts)
                    combine.Add(new CombineInstance { mesh = GlassShardsBuilder.Extrude(part, Vector2.zero, depth), transform = Matrix4x4.identity });

                var mesh = new Mesh { name = $"SM_GlassPane_{shape.name}" };
                mesh.CombineMeshes(combine.ToArray(), true, true);
                mesh.RecalculateBounds();
                foreach (CombineInstance piece in combine)
                    Object.DestroyImmediate(piece.mesh);

                if (meshes.Count == 0) AssetDatabase.CreateAsset(mesh, MeshesPath);
                else AssetDatabase.AddObjectToAsset(mesh, MeshesPath);
                meshes.Add(mesh);

                Mesh frame = BuildFrame(shape.parts, depth);
                frame.name = $"SM_GlassFrame_{shape.name}";
                AssetDatabase.AddObjectToAsset(frame, MeshesPath);
                frames.Add(frame);

                var pieces = CutShards(shape.parts, depth, ShardSeeds, 31 + meshes.Count * 17);
                for (int n = 0; n < pieces.meshes.Count; n++)
                {
                    pieces.meshes[n].name = $"SM_GlassShard_{shape.name}_{n:00}";
                    if (!shardsAssetMade) AssetDatabase.CreateAsset(pieces.meshes[n], ShardsPath);
                    else AssetDatabase.AddObjectToAsset(pieces.meshes[n], ShardsPath);
                    shardsAssetMade = true;
                }
                shards.Add(pieces);
            }
            AssetDatabase.SaveAssets();

            var pool = AssetDatabase.LoadAssetAtPath<CD_PoolGroup>(PoolPath);
            var serialized = new SerializedObject(pool);
            SerializedProperty items = serialized.FindProperty("_items");

            for (int i = 0; i < shapes.Count; i++)
            {
                string path = $"{PrefabFolder}/PB_GlassPane_{shapes[i].name}.prefab";
                GameObject prefab = SavePrefab(meshes[i], frames[i], material, frameMaterial, path, shapes[i].parts);
                SetPoolItem(items, GlassConstants.ShapePoolKey(shapes[i].name), prefab, 6);

                string shardsPrefabPath = $"{PrefabFolder}/PB_GlassPane_{shapes[i].name}_Shattered.prefab";
                GlassShardsBuilder.SaveShardsPrefab(shards[i].meshes, shards[i].centres, material, GlassConstants.PaneSize, shardsPrefabPath);
                SetPoolItem(items, GlassConstants.ShapeShardsPoolKey(shapes[i].name),
                    AssetDatabase.LoadAssetAtPath<GameObject>(shardsPrefabPath), 3);
            }
            serialized.ApplyModifiedProperties();
            AssetDatabase.SaveAssets();
            Debug.Log($"GlassShapesBuilder - wrote {shapes.Count} glass shapes with their rims and shards, and listed them in Pool_Glass.");
        }

        private static void SetPoolItem(SerializedProperty items, string key, GameObject prefab, int count)
        {
            SerializedProperty item = null;
            for (int n = 0; n < items.arraySize; n++)
                if (items.GetArrayElementAtIndex(n).FindPropertyRelative("PoolKey").stringValue == key)
                    item = items.GetArrayElementAtIndex(n);
            if (item == null)
            {
                items.arraySize++;
                item = items.GetArrayElementAtIndex(items.arraySize - 1);
            }
            item.FindPropertyRelative("PoolKey").stringValue = key;
            item.FindPropertyRelative("InitialCreateCount").intValue = count;
            item.FindPropertyRelative("IsExtendable").boolValue = true;
            item.FindPropertyRelative("LazyLoad").boolValue = false;
            item.FindPropertyRelative("IsAddressable").boolValue = false;
            item.FindPropertyRelative("Prefab").objectReferenceValue = prefab;
        }

        private static GameObject SavePrefab(Mesh mesh, Mesh frameMesh, Material material, Material frameMaterial, string path, List<List<Vector2>> parts)
        {
            var pane = new GameObject(System.IO.Path.GetFileNameWithoutExtension(path));
            pane.AddComponent<MeshFilter>().sharedMesh = mesh;
            pane.AddComponent<MeshRenderer>().sharedMaterial = material;

            var frame = new GameObject("Frame");
            frame.transform.SetParent(pane.transform, false);
            frame.AddComponent<MeshFilter>().sharedMesh = frameMesh;
            var frameRenderer = frame.AddComponent<MeshRenderer>();
            frameRenderer.sharedMaterial = frameMaterial;
            frameRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            var collider = pane.AddComponent<BoxCollider>();
            collider.size = new Vector3(GlassConstants.PaneSize.x, GlassConstants.PaneSize.y, 1.2f);
            collider.isTrigger = true;
            var points = new List<Vector2>();
            var counts = new List<int>();
            foreach (List<Vector2> part in parts)
            {
                points.AddRange(part);
                counts.Add(part.Count);
            }
            pane.AddComponent<GlassPane>().SetOutline(points.ToArray(), counts.ToArray());
            GameObject saved = PrefabUtility.SaveAsPrefabAsset(pane, path);
            Object.DestroyImmediate(pane);
            return saved;
        }

        /// <summary>
        /// A bright unlit rim, so a shape reads at a glance however the light falls. It is an asset
        /// the prefabs reference, which is what puts its shader into the build.
        /// </summary>
        private static Material BuildFrameMaterial()
        {
            var frame = AssetDatabase.LoadAssetAtPath<Material>(FramePath);
            if (frame != null)
                return frame;

            frame = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            frame.SetFloat("_Surface", 1f);
            frame.SetFloat("_Blend", 0f);
            frame.SetFloat("_Cull", 0f);
            frame.SetFloat("_SrcBlend", (float) UnityEngine.Rendering.BlendMode.SrcAlpha);
            frame.SetFloat("_DstBlend", (float) UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            frame.SetFloat("_ZWrite", 0f);
            frame.SetColor("_BaseColor", new Color(0.2f, 0.85f, 1f, 0.95f));
            frame.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            frame.SetOverrideTag("RenderType", "Transparent");
            frame.renderQueue = (int) UnityEngine.Rendering.RenderQueue.Transparent + 30;
            AssetDatabase.CreateAsset(frame, FramePath);
            return frame;
        }

        /// <summary>
        /// A strip along the outer outline, on both faces. A shape made of several parts shares
        /// edges inside it; those are found by stepping just outside each edge and asking whether
        /// another part is there, and get no rim.
        /// </summary>
        private static Mesh BuildFrame(List<List<Vector2>> parts, float depth)
        {
            var vertices = new List<Vector3>();
            var triangles = new List<int>();
            const float step = 0.04f;

            foreach (List<Vector2> part in parts)
            {
                for (int e = 0; e < part.Count; e++)
                {
                    Vector2 a = part[e], b = part[(e + 1) % part.Count];
                    Vector2 edge = b - a;
                    Vector2 outward = new Vector2(edge.y, -edge.x).normalized;
                    int count = Mathf.Max(1, Mathf.CeilToInt(edge.magnitude / step));
                    for (int k = 0; k < count; k++)
                    {
                        Vector2 s0 = Vector2.Lerp(a, b, (float) k / count);
                        Vector2 s1 = Vector2.Lerp(a, b, (float) (k + 1) / count);
                        if (InsideAny(parts, (s0 + s1) * 0.5f + outward * 0.01f))
                            continue;

                        Vector2 i0 = s0 - outward * FrameWidth, i1 = s1 - outward * FrameWidth;
                        foreach (float z in new[] { -depth * 0.5f - 0.002f, depth * 0.5f + 0.002f })
                        {
                            int start = vertices.Count;
                            vertices.Add(new Vector3(s0.x, s0.y, z));
                            vertices.Add(new Vector3(s1.x, s1.y, z));
                            vertices.Add(new Vector3(i1.x, i1.y, z));
                            vertices.Add(new Vector3(i0.x, i0.y, z));
                            triangles.AddRange(new[] { start, start + 1, start + 2, start, start + 2, start + 3 });
                        }
                    }
                }
            }

            var mesh = new Mesh();
            mesh.SetVertices(vertices);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        /// <summary>
        /// Cuts the shape the way the rectangle is cut: Voronoi cells around seeds scattered inside
        /// it, each cell clipped by every convex part, so the shards add up to the shape.
        /// </summary>
        private static (List<Mesh> meshes, List<Vector3> centres) CutShards(List<List<Vector2>> parts, float depth, int seedCount, int seed)
        {
            var random = new System.Random(seed);
            Vector2 half = new(GlassConstants.PaneSize.x * 0.5f, GlassConstants.PaneSize.y * 0.5f);
            var seeds = new List<Vector2>();
            for (int guard = 0; seeds.Count < seedCount && guard < 5000; guard++)
            {
                Vector2 p = new(Mathf.Lerp(-half.x, half.x, (float) random.NextDouble()), Mathf.Lerp(-half.y, half.y, (float) random.NextDouble()));
                if (InsideAny(parts, p))
                    seeds.Add(p);
            }

            var meshes = new List<Mesh>();
            var centres = new List<Vector3>();
            for (int i = 0; i < seeds.Count; i++)
            {
                List<Vector2> cell = Rect(-half.x - 0.1f, -half.y - 0.1f, half.x + 0.1f, half.y + 0.1f);
                for (int j = 0; j < seeds.Count && cell.Count >= 3; j++)
                    if (i != j)
                        cell = GlassShardsBuilder.ClipCloserTo(cell, seeds[i], seeds[j]);

                foreach (List<Vector2> part in parts)
                {
                    List<Vector2> piece = ClipConvex(cell, part);
                    if (piece.Count < 3 || Area(piece) < 0.004f)
                        continue;

                    Vector2 centre = GlassShardsBuilder.Centroid(piece);
                    meshes.Add(GlassShardsBuilder.Extrude(piece, centre, depth));
                    centres.Add(centre);
                }
            }
            return (meshes, centres);
        }

        /// <summary>Keeps the part of the polygon inside a convex outline that runs counter-clockwise.</summary>
        private static List<Vector2> ClipConvex(List<Vector2> polygon, List<Vector2> convex)
        {
            for (int e = 0; e < convex.Count && polygon.Count >= 3; e++)
            {
                Vector2 a = convex[e], b = convex[(e + 1) % convex.Count];
                var result = new List<Vector2>();
                for (int i = 0; i < polygon.Count; i++)
                {
                    Vector2 p = polygon[i], q = polygon[(i + 1) % polygon.Count];
                    float dp = Cross(b - a, p - a), dq = Cross(b - a, q - a);
                    if (dp >= 0f)
                        result.Add(p);
                    if ((dp < 0f && dq > 0f) || (dp > 0f && dq < 0f))
                        result.Add(Vector2.Lerp(p, q, dp / (dp - dq)));
                }
                polygon = result;
            }
            return polygon;
        }

        private static bool InsideAny(List<List<Vector2>> parts, Vector2 point)
        {
            foreach (List<Vector2> part in parts)
                if (Inside(part, point))
                    return true;
            return false;
        }

        private static bool Inside(List<Vector2> convex, Vector2 point)
        {
            for (int i = 0; i < convex.Count; i++)
            {
                Vector2 a = convex[i], b = convex[(i + 1) % convex.Count];
                if (Cross(b - a, point - a) < 0f)
                    return false;
            }
            return true;
        }

        private static float Cross(Vector2 u, Vector2 v) => u.x * v.y - u.y * v.x;

        private static float Area(List<Vector2> polygon)
        {
            float area = 0f;
            for (int i = 0; i < polygon.Count; i++)
                area += Cross(polygon[i], polygon[(i + 1) % polygon.Count]);
            return Mathf.Abs(area) * 0.5f;
        }

        // Every outline is counter-clockwise seen from the front (-z), matching the rectangle the shards use.
        private static List<Vector2> Poly(params float[] xy)
        {
            var points = new List<Vector2>();
            for (int i = 0; i < xy.Length; i += 2)
                points.Add(new Vector2(xy[i], xy[i + 1]));
            return Wind(points);
        }

        private static List<Vector2> Rect(float x0, float y0, float x1, float y1) => Poly(x0, y0, x0, y1, x1, y1, x1, y0);

        private static List<Vector2> Ellipse(int sides, float rx, float ry, float startDegrees)
        {
            var points = new List<Vector2>();
            for (int i = 0; i < sides; i++)
            {
                float a = (startDegrees + 360f * i / sides) * Mathf.Deg2Rad;
                points.Add(new Vector2(Mathf.Cos(a) * rx, Mathf.Sin(a) * ry));
            }
            return Wind(points);
        }

        private static List<List<Vector2>> Plus() => new()
        {
            Rect(-0.27f, -1.1f, 0.27f, 1.1f),
            Rect(-0.8f, -0.05f, -0.27f, 0.5f),
            Rect(0.27f, -0.05f, 0.8f, 0.5f),
        };

        private static List<List<Vector2>> Stairs() => new()
        {
            Rect(-0.8f, -1.1f, -0.27f, -0.35f),
            Rect(-0.27f, -1.1f, 0.27f, 0.38f),
            Rect(0.27f, -1.1f, 0.8f, 1.1f),
        };

        private static List<List<Vector2>> Arch()
        {
            var parts = new List<List<Vector2>>
            {
                Rect(-0.8f, -1.1f, -0.4f, 0.3f),
                Rect(0.4f, -1.1f, 0.8f, 0.3f),
            };
            parts.AddRange(Band(0.4f, 0.8f, 0f, 180f, 8, new Vector2(0f, 0.3f)));
            return parts;
        }

        private static List<List<Vector2>> Ring() => Band(0.5f, 0.9f, 0f, 360f, 16, Vector2.zero);

        /// <summary>A curved band cut into convex quads, one per step.</summary>
        private static List<List<Vector2>> Band(float inner, float outer, float from, float to, int steps, Vector2 centre)
        {
            var parts = new List<List<Vector2>>();
            for (int i = 0; i < steps; i++)
            {
                float a0 = Mathf.Lerp(from, to, (float)i / steps) * Mathf.Deg2Rad;
                float a1 = Mathf.Lerp(from, to, (float)(i + 1) / steps) * Mathf.Deg2Rad;
                Vector2 d0 = new(Mathf.Cos(a0), Mathf.Sin(a0));
                Vector2 d1 = new(Mathf.Cos(a1), Mathf.Sin(a1));
                parts.Add(Wind(new List<Vector2> { centre + d0 * inner, centre + d0 * outer, centre + d1 * outer, centre + d1 * inner }));
            }
            return parts;
        }

        /// <summary>Puts an outline in the winding the rectangle uses, whichever way it was written.</summary>
        private static List<Vector2> Wind(List<Vector2> points)
        {
            float area = 0f;
            for (int i = 0; i < points.Count; i++)
            {
                Vector2 a = points[i], b = points[(i + 1) % points.Count];
                area += a.x * b.y - b.x * a.y;
            }
            // The shard builder's rectangle runs counter-clockwise; every shape matches it.
            if (area > 0f)
                return points;
            points.Reverse();
            return points;
        }
    }
}
#endif
