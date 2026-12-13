#if UNITY_EDITOR
using System.Collections.Generic;
using FlowIoC.PoolModule.Data.UnityObjects;
using Modules.GlassModule.Constants;
using UnityEditor;
using UnityEngine;

namespace Modules.GlassModule.Editor
{
    /// <summary>
    /// Breaks each crystal pickup into its own facets, so a crystal bursts into crystal pieces
    /// rather than the flat shards of a pane. Every facet of the double pyramid becomes a wedge
    /// reaching to the crystal's core, in the crystal's own material and size, listed in Pool_Glass.
    /// </summary>
    internal class GlassCrystalShardsBuilder
    {
        private const string PrefabFolder = "Assets/Modules/GlassModule/Prefabs";
        private const string ArtFolder    = "Assets/Modules/GlassModule/Art";
        private const string PoolPath     = "Assets/Modules/GlassModule/Scriptables/Pool_Glass.asset";

        [MenuItem("Tools/FlowIoC-Modules/Glass/Build Crystal Shards")]
        private static void BuildFromMenu() => new GlassCrystalShardsBuilder().Build();

        public void Build()
        {
            var pool = AssetDatabase.LoadAssetAtPath<CD_PoolGroup>(PoolPath);
            var serialized = new SerializedObject(pool);
            SerializedProperty items = serialized.FindProperty("_items");

            Write("PB_GlassCrystal", GlassConstants.CrystalShardsPoolKey, items);
            Write("PB_GlassCrystal_Triple", GlassConstants.PowerCrystalShardsPoolKey(1), items);
            Write("PB_GlassCrystal_Slow", GlassConstants.PowerCrystalShardsPoolKey(2), items);
            Write("PB_GlassCrystal_Shield", GlassConstants.PowerCrystalShardsPoolKey(3), items);

            serialized.ApplyModifiedProperties();
            AssetDatabase.SaveAssets();
            Debug.Log("GlassCrystalShardsBuilder - wrote four crystal shard prefabs and listed them in Pool_Glass.");
        }

        private static void Write(string crystalName, string poolKey, SerializedProperty items)
        {
            var crystal = AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabFolder}/{crystalName}.prefab");
            var body = crystal.GetComponentInChildren<MeshRenderer>();
            Mesh source = body.GetComponent<MeshFilter>().sharedMesh;
            float scale = body.transform.localScale.x;

            string meshPath = $"{ArtFolder}/SM_{crystalName.Substring(3)}_Shards.asset";
            AssetDatabase.DeleteAsset(meshPath);
            List<Mesh> meshes = Facets(source, scale, out List<Vector3> centres);
            AssetDatabase.CreateAsset(meshes[0], meshPath);
            for (int i = 1; i < meshes.Count; i++)
                AssetDatabase.AddObjectToAsset(meshes[i], meshPath);

            string prefabPath = $"{PrefabFolder}/{crystalName}_Shattered.prefab";
            GlassShardsBuilder.SaveShardsPrefab(meshes, centres, body.sharedMaterial, Vector3.one * scale, prefabPath);
            SetPoolItem(items, poolKey, AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath), 2);
        }

        /// <summary>One closed wedge per facet: the facet itself and three sides down to a point inside.</summary>
        private static List<Mesh> Facets(Mesh source, float scale, out List<Vector3> centres)
        {
            Vector3[] v = source.vertices;
            int[] t = source.triangles;
            var meshes = new List<Mesh>();
            centres = new List<Vector3>();
            Vector3 core = new(0f, 0.1f * scale, 0f);

            for (int f = 0; f < t.Length; f += 3)
            {
                Vector3 a = v[t[f]] * scale, b = v[t[f + 1]] * scale, c = v[t[f + 2]] * scale;
                Vector3 inner = Vector3.Lerp((a + b + c) / 3f, core, 0.8f);
                Vector3 centre = (a + b + c + inner) / 4f;
                a -= centre; b -= centre; c -= centre; inner -= centre;

                var vertices = new List<Vector3>();
                var triangles = new List<int>();
                void Face(Vector3 p, Vector3 q, Vector3 r)
                {
                    int start = vertices.Count;
                    vertices.Add(p); vertices.Add(q); vertices.Add(r);
                    triangles.Add(start); triangles.Add(start + 1); triangles.Add(start + 2);
                }
                Face(a, b, c);
                Face(a, inner, b);
                Face(b, inner, c);
                Face(c, inner, a);

                var mesh = new Mesh { name = $"CrystalShard_{f / 3:00}" };
                mesh.SetVertices(vertices);
                mesh.SetTriangles(triangles, 0);
                mesh.RecalculateNormals();
                mesh.RecalculateBounds();
                meshes.Add(mesh);
                centres.Add(centre);
            }
            return meshes;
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
    }
}
#endif
