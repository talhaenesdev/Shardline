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
    /// Writes a pane prefab for every glass shape and lists each in Pool_Glass. A shape is a few
    /// convex pieces extruded and merged, because the extruder fans each cap from its first corner;
    /// a concave outline - a plus, stairs, an arch, a ring - is cut into convex parts first. Every
    /// shape fits inside PaneSize, so the one shattered prefab and the one trigger size serve all.
    /// </summary>
    internal class GlassShapesBuilder
    {
        private const string MaterialPath = "Assets/Modules/GlassModule/Art/MT_Glass.mat";
        private const string MeshesPath   = "Assets/Modules/GlassModule/Art/SM_GlassShapes.asset";
        private const string PrefabFolder = "Assets/Modules/GlassModule/Prefabs";
        private const string PoolPath     = "Assets/Modules/GlassModule/Scriptables/Pool_Glass.asset";

        [MenuItem("Tools/FlowIoC-Modules/Glass/Build Glass Shapes")]
        private static void BuildFromMenu() => new GlassShapesBuilder().Build();

        public void Build()
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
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
            var meshes = new List<Mesh>();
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
            }
            AssetDatabase.SaveAssets();

            var pool = AssetDatabase.LoadAssetAtPath<CD_PoolGroup>(PoolPath);
            var serialized = new SerializedObject(pool);
            SerializedProperty items = serialized.FindProperty("_items");

            for (int i = 0; i < shapes.Count; i++)
            {
                string path = $"{PrefabFolder}/PB_GlassPane_{shapes[i].name}.prefab";
                GameObject prefab = SavePrefab(meshes[i], material, path);
                string key = GlassConstants.ShapePoolKey(shapes[i].name);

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
                item.FindPropertyRelative("InitialCreateCount").intValue = 6;
                item.FindPropertyRelative("IsExtendable").boolValue = true;
                item.FindPropertyRelative("LazyLoad").boolValue = false;
                item.FindPropertyRelative("IsAddressable").boolValue = false;
                item.FindPropertyRelative("Prefab").objectReferenceValue = prefab;
            }
            serialized.ApplyModifiedProperties();
            AssetDatabase.SaveAssets();
            Debug.Log($"GlassShapesBuilder - wrote {shapes.Count} glass shapes and listed them in Pool_Glass.");
        }

        private static GameObject SavePrefab(Mesh mesh, Material material, string path)
        {
            var pane = new GameObject(System.IO.Path.GetFileNameWithoutExtension(path));
            pane.AddComponent<MeshFilter>().sharedMesh = mesh;
            pane.AddComponent<MeshRenderer>().sharedMaterial = material;
            var collider = pane.AddComponent<BoxCollider>();
            collider.size = new Vector3(GlassConstants.PaneSize.x, GlassConstants.PaneSize.y, 1.2f);
            collider.isTrigger = true;
            pane.AddComponent<GlassPane>();
            GameObject saved = PrefabUtility.SaveAsPrefabAsset(pane, path);
            Object.DestroyImmediate(pane);
            return saved;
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
