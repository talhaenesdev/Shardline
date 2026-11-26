#if UNITY_EDITOR
using Modules.GameplayModule.GameplayScreenModule.ViewsMediators;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Modules.GameplayModule.GameplayScreenModule.Editor
{
    public static class GameplayScreenPolishBuilder
    {
        private const string PrefabPath = "Assets/Modules/GameplayModule/zScreenModules/GameplayScreenModule/Prefabs/GameplayScreen.prefab";

        [MenuItem("Tools/Shardline/Apply Gameplay HUD Polish")]
        public static void Apply()
        {
            var root = PrefabUtility.LoadPrefabContents(PrefabPath);
            try
            {
                var view = root.GetComponent<GameplayScreenView>();
                var distance = CreateLabel(root.transform, "DistanceLabel", new Vector2(0.5f, 1f),
                    new Vector2(0f, -70f), new Vector2(460f, 90f), 46, new Color(0.73f, 0.94f, 1f));
                var combo = CreateLabel(root.transform, "ComboLabel", new Vector2(0.5f, 0.72f),
                    Vector2.zero, new Vector2(680f, 110f), 58, new Color(0.25f, 0.95f, 1f));

                var serializedView = new SerializedObject(view);
                serializedView.FindProperty("_distanceLabel").objectReferenceValue = distance;
                serializedView.FindProperty("_comboLabel").objectReferenceValue = combo;
                serializedView.ApplyModifiedPropertiesWithoutUndo();
                PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }

            AssetDatabase.SaveAssets();
            Debug.Log("Shardline gameplay HUD polish applied.");
        }

        private static Text CreateLabel(Transform parent, string name, Vector2 anchor, Vector2 position,
            Vector2 size, int fontSize, Color color)
        {
            var existing = parent.Find(name);
            var go = existing != null ? existing.gameObject : new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);

            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = anchor;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;

            var text = go.GetComponent<Text>() ?? go.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = fontSize;
            text.fontStyle = FontStyle.Bold;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = color;
            text.raycastTarget = false;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;

            var outline = go.GetComponent<Outline>() ?? go.AddComponent<Outline>();
            outline.effectColor = new Color(0f, 0.03f, 0.08f, 0.8f);
            outline.effectDistance = new Vector2(3f, -3f);
            return text;
        }
    }
}
#endif
