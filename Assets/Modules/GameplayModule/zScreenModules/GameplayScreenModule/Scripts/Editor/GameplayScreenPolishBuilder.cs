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
                var audioButton = CreateAudioButton(root.transform);
                var qualityButton = CreateQualityButton(root.transform, out var qualityLabel);

                var serializedView = new SerializedObject(view);
                serializedView.FindProperty("_distanceLabel").objectReferenceValue = distance;
                serializedView.FindProperty("_comboLabel").objectReferenceValue = combo;
                serializedView.FindProperty("_audioButton").objectReferenceValue = audioButton;
                serializedView.FindProperty("_qualityButton").objectReferenceValue = qualityButton;
                serializedView.FindProperty("_qualityLabel").objectReferenceValue = qualityLabel;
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

        private static Button CreateAudioButton(Transform parent)
        {
            var existing = parent.Find("AudioButton");
            var go = existing != null ? existing.gameObject : new GameObject("AudioButton", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(1f, 1f);
            rect.anchoredPosition = new Vector2(-34f, -34f);
            rect.sizeDelta = new Vector2(190f, 68f);

            var image = go.GetComponent<Image>() ?? go.AddComponent<Image>();
            image.color = new Color(0.02f, 0.1f, 0.17f, 0.72f);
            var button = go.GetComponent<Button>() ?? go.AddComponent<Button>();
            button.targetGraphic = image;

            var label = CreateLabel(go.transform, "Label", new Vector2(0.5f, 0.5f), Vector2.zero,
                Vector2.zero, 26, new Color(0.65f, 0.94f, 1f));
            var labelRect = label.rectTransform;
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.sizeDelta = Vector2.zero;
            label.text = "SOUND";
            return button;
        }

        private static Button CreateQualityButton(Transform parent, out Text label)
        {
            var existing = parent.Find("QualityButton");
            var go = existing != null ? existing.gameObject : new GameObject("QualityButton", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(1f, 1f);
            rect.anchoredPosition = new Vector2(-34f, -112f);
            rect.sizeDelta = new Vector2(190f, 68f);

            var image = go.GetComponent<Image>() ?? go.AddComponent<Image>();
            image.color = new Color(0.02f, 0.1f, 0.17f, 0.72f);
            var button = go.GetComponent<Button>() ?? go.AddComponent<Button>();
            button.targetGraphic = image;
            label = CreateLabel(go.transform, "Label", new Vector2(0.5f, 0.5f), Vector2.zero,
                Vector2.zero, 22, new Color(0.65f, 0.94f, 1f));
            label.rectTransform.anchorMin = Vector2.zero;
            label.rectTransform.anchorMax = Vector2.one;
            label.rectTransform.sizeDelta = Vector2.zero;
            label.text = "BALANCED";
            return button;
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
