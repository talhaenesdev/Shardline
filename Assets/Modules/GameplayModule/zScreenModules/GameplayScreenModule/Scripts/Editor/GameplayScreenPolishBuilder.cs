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
                CreateRunOverUi(root.transform, out var runOverRoot, out var runOverCanvas,
                    out var resultPanel, out var actions, out var outOfBalls, out var title,
                    out var resultDistance, out var best, out var maxCombo, out var panes,
                    out var newBest, out var retry, out var menu);

                var serializedView = new SerializedObject(view);
                serializedView.FindProperty("_distanceLabel").objectReferenceValue = distance;
                serializedView.FindProperty("_comboLabel").objectReferenceValue = combo;
                serializedView.FindProperty("_audioButton").objectReferenceValue = audioButton;
                serializedView.FindProperty("_qualityButton").objectReferenceValue = qualityButton;
                serializedView.FindProperty("_qualityLabel").objectReferenceValue = qualityLabel;
                serializedView.FindProperty("_runOverRoot").objectReferenceValue = runOverRoot;
                serializedView.FindProperty("_runOverCanvas").objectReferenceValue = runOverCanvas;
                serializedView.FindProperty("_resultPanel").objectReferenceValue = resultPanel;
                serializedView.FindProperty("_actions").objectReferenceValue = actions;
                serializedView.FindProperty("_outOfBallsLabel").objectReferenceValue = outOfBalls;
                serializedView.FindProperty("_titleLabel").objectReferenceValue = title;
                serializedView.FindProperty("_distanceResultLabel").objectReferenceValue = resultDistance;
                serializedView.FindProperty("_bestLabel").objectReferenceValue = best;
                serializedView.FindProperty("_comboResultLabel").objectReferenceValue = maxCombo;
                serializedView.FindProperty("_panesLabel").objectReferenceValue = panes;
                serializedView.FindProperty("_newBestLabel").objectReferenceValue = newBest;
                serializedView.FindProperty("_retryButton").objectReferenceValue = retry;
                serializedView.FindProperty("_menuButton").objectReferenceValue = menu;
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

        private static void CreateRunOverUi(Transform parent, out GameObject root, out CanvasGroup canvas,
            out RectTransform panel, out RectTransform actions, out Text outOfBalls, out Text title,
            out Text distance, out Text best, out Text combo, out Text panes, out Text newBest,
            out Button retry, out Button menu)
        {
            Transform old = parent.Find("RunOverRoot");
            if (old != null)
                Object.DestroyImmediate(old.gameObject);

            root = new GameObject("RunOverRoot", typeof(RectTransform), typeof(CanvasGroup), typeof(Image));
            root.transform.SetParent(parent, false);
            var rootRect = (RectTransform)root.transform;
            Stretch(rootRect);
            canvas = root.GetComponent<CanvasGroup>();
            var shade = root.GetComponent<Image>();
            shade.color = new Color(0.015f, 0.035f, 0.075f, 0.48f);
            shade.raycastTarget = true;

            outOfBalls = CreateLabel(root.transform, "OutOfBalls", new Vector2(0.5f, 0.5f), Vector2.zero,
                new Vector2(800f, 130f), 54, new Color(0.78f, 0.97f, 1f));
            outOfBalls.text = "OUT OF BALLS";

            var panelGo = new GameObject("ResultPanel", typeof(RectTransform), typeof(Image), typeof(Outline));
            panelGo.transform.SetParent(root.transform, false);
            panel = panelGo.GetComponent<RectTransform>();
            panel.anchorMin = panel.anchorMax = new Vector2(0.5f, 0.56f);
            panel.sizeDelta = new Vector2(690f, 460f);
            var panelImage = panelGo.GetComponent<Image>();
            panelImage.color = new Color(0.035f, 0.1f, 0.16f, 0.84f);
            panelImage.raycastTarget = false;
            var panelOutline = panelGo.GetComponent<Outline>();
            panelOutline.effectColor = new Color(0.25f, 0.95f, 1f, 0.9f);
            panelOutline.effectDistance = new Vector2(3f, -3f);

            newBest = PanelLabel(panel, "NewBest", 172f, 27, new Color(0.35f, 1f, 1f), "NEW BEST");
            title = PanelLabel(panel, "Title", 122f, 38, Color.white, "RUN OVER");
            distance = PanelLabel(panel, "Distance", 48f, 78, Color.white, "1240 m");
            best = PanelLabel(panel, "Best", -38f, 27, new Color(0.72f, 0.93f, 1f), "BEST 2310 m");
            combo = PanelLabel(panel, "MaxCombo", -82f, 27, new Color(0.72f, 0.93f, 1f), "MAX COMBO x12");
            panes = PanelLabel(panel, "Panes", -136f, 25, new Color(0.45f, 0.95f, 1f), "◇  PANES 86");

            var actionsGo = new GameObject("Actions", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            actionsGo.transform.SetParent(root.transform, false);
            actions = actionsGo.GetComponent<RectTransform>();
            actions.anchorMin = actions.anchorMax = new Vector2(0.5f, 0.14f);
            actions.sizeDelta = new Vector2(620f, 120f);
            var layout = actionsGo.GetComponent<HorizontalLayoutGroup>();
            layout.spacing = 24f;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = false;
            layout.childControlHeight = false;

            retry = CreateGlassButton(actions, "RetryButton", "↻  RETRY", new Vector2(410f, 105f), true);
            menu = CreateGlassButton(actions, "MenuButton", "⌂  MENU", new Vector2(180f, 105f), false);
            root.SetActive(false);
        }

        private static Text PanelLabel(Transform parent, string name, float y, int size, Color color, string value)
        {
            Text label = CreateLabel(parent, name, new Vector2(0.5f, 0.5f), new Vector2(0f, y),
                new Vector2(620f, size + 32f), size, color);
            label.text = value;
            label.resizeTextForBestFit = true;
            label.resizeTextMinSize = 18;
            label.resizeTextMaxSize = size;
            return label;
        }

        private static Button CreateGlassButton(Transform parent, string name, string caption, Vector2 size, bool primary)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Outline), typeof(Button), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            var rect = go.GetComponent<RectTransform>();
            rect.sizeDelta = size;
            var layout = go.GetComponent<LayoutElement>();
            layout.preferredWidth = size.x;
            layout.preferredHeight = size.y;
            var image = go.GetComponent<Image>();
            image.color = primary ? new Color(0.04f, 0.28f, 0.36f, 0.94f) : new Color(0.03f, 0.1f, 0.17f, 0.9f);
            var outline = go.GetComponent<Outline>();
            outline.effectColor = new Color(0.25f, 0.96f, 1f, primary ? 1f : 0.72f);
            outline.effectDistance = new Vector2(3f, -3f);
            var button = go.GetComponent<Button>();
            button.targetGraphic = image;
            ColorBlock colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1f, 1f, 1f, 1f);
            colors.pressedColor = new Color(0.65f, 1f, 1f, 1f);
            colors.colorMultiplier = 1.25f;
            colors.fadeDuration = 0.08f;
            button.colors = colors;
            Text label = CreateLabel(go.transform, "Label", new Vector2(0.5f, 0.5f), Vector2.zero,
                Vector2.zero, primary ? 34 : 28, Color.white);
            Stretch(label.rectTransform);
            label.text = caption;
            return button;
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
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
