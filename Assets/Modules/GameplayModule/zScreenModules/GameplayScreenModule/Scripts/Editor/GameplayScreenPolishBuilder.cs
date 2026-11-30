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
                serializedView.FindProperty("_newBestBadge").objectReferenceValue = newBest.transform.parent.gameObject;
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

        private const string ArtFolder = "Assets/Modules/GameplayModule/zScreenModules/GameplayScreenModule/Art";

        /// <summary>
        /// The Run Over screen after Art Brief 5: a frosted glass panel with the distance large in
        /// the middle, best and max combo on one row, panes under it, and the brief's own RETRY and
        /// round MENU buttons. Sizes are for the ScreenManager canvas (reference 1080x2400, so a
        /// landscape phone sees a canvas about 4800 units wide).
        /// </summary>
        private static void CreateRunOverUi(Transform parent, out GameObject root, out CanvasGroup canvas,
            out RectTransform panel, out RectTransform actions, out Text outOfBalls, out Text title,
            out Text distance, out Text best, out Text combo, out Text panes, out Text newBest,
            out Button retry, out Button menu)
        {
            ImportSprites();

            Transform old = parent.Find("RunOverRoot");
            if (old != null)
                Object.DestroyImmediate(old.gameObject);

            root = new GameObject("RunOverRoot", typeof(RectTransform), typeof(CanvasGroup));
            root.transform.SetParent(parent, false);
            Stretch((RectTransform)root.transform);
            canvas = root.GetComponent<CanvasGroup>();

            // The screen sits inside the safe area; the shade reaches well past it so its edges
            // never show as a hard frame on wide phones.
            Image shade = NewImage(root.transform, "Shade", Art("SPR_UI_RunOverShade"), false);
            Stretch(shade.rectTransform);
            shade.rectTransform.offsetMin = new Vector2(-2400f, -1200f);
            shade.rectTransform.offsetMax = new Vector2(2400f, 1200f);
            shade.raycastTarget = true;

            outOfBalls = CreateLabel(root.transform, "OutOfBalls", new Vector2(0.5f, 0.5f), Vector2.zero,
                new Vector2(2600f, 260f), 110, new Color(0.82f, 0.98f, 1f));
            outOfBalls.text = "O U T    O F    B A L L S";

            Image panelImage = NewImage(root.transform, "ResultPanel", Art("SPR_UI_GlassPanel"), false);
            panelImage.type = Image.Type.Sliced;
            panelImage.pixelsPerUnitMultiplier = 0.35f;
            panelImage.raycastTarget = false;
            panel = panelImage.rectTransform;
            panel.anchorMin = panel.anchorMax = new Vector2(0.5f, 0.6f);
            panel.sizeDelta = new Vector2(1560f, 1080f);

            // The view shows and hides _newBestLabel's GameObject, so the ribbon itself carries the
            // label's Text and appears and disappears as one piece.
            Image ribbon = NewImage(panel, "NewBest", Art("SPR_UI_GlassPanel"), false);
            ribbon.type = Image.Type.Sliced;
            ribbon.pixelsPerUnitMultiplier = 0.9f;
            ribbon.color = new Color(0.55f, 1f, 1f, 1f);
            ribbon.raycastTarget = false;
            ribbon.rectTransform.anchorMin = ribbon.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            ribbon.rectTransform.anchoredPosition = new Vector2(0f, 300f);
            ribbon.rectTransform.sizeDelta = new Vector2(560f, 110f);
            Text ribbonText = CreateLabel(ribbon.transform, "Label", new Vector2(0.5f, 0.5f), Vector2.zero,
                new Vector2(560f, 110f), 50, new Color(0.75f, 1f, 1f));
            ribbonText.text = "N E W   B E S T";
            newBest = ribbonText;

            title = PanelLabel(panel, "Title", 410f, 68, Color.white, "R U N    O V E R");
            distance = PanelLabel(panel, "Distance", 140f, 250, Color.white, "1240 m");

            Image divider = NewImage(panel, "Divider", null, false);
            divider.color = new Color(0.55f, 0.95f, 1f, 0.55f);
            divider.raycastTarget = false;
            divider.rectTransform.anchorMin = divider.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            divider.rectTransform.anchoredPosition = new Vector2(0f, -30f);
            divider.rectTransform.sizeDelta = new Vector2(1200f, 5f);

            best = PanelLabel(panel, "Best", -150f, 60, new Color(0.78f, 0.95f, 1f), "BEST  2310 m");
            best.rectTransform.anchoredPosition = new Vector2(-330f, -150f);
            best.rectTransform.sizeDelta = new Vector2(620f, 100f);
            Text separator = PanelLabel(panel, "Separator", -150f, 60, new Color(0.55f, 0.95f, 1f, 0.7f), "|");
            separator.rectTransform.sizeDelta = new Vector2(60f, 100f);
            combo = PanelLabel(panel, "MaxCombo", -150f, 60, new Color(0.78f, 0.95f, 1f), "MAX COMBO  x12");
            combo.rectTransform.anchoredPosition = new Vector2(330f, -150f);
            combo.rectTransform.sizeDelta = new Vector2(620f, 100f);
            panes = PanelLabel(panel, "Panes", -300f, 58, new Color(0.5f, 0.97f, 1f), "PANES  86");

            GameObject actionsGo = new("Actions", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            actionsGo.transform.SetParent(root.transform, false);
            actions = actionsGo.GetComponent<RectTransform>();
            actions.anchorMin = actions.anchorMax = new Vector2(0.5f, 0.16f);
            actions.sizeDelta = new Vector2(1500f, 460f);
            HorizontalLayoutGroup layout = actionsGo.GetComponent<HorizontalLayoutGroup>();
            layout.spacing = 60f;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = false;
            layout.childControlHeight = false;

            retry = CreateGlassButton(actions, "RetryButton", Art("SPR_UI_Button_Retry"), new Vector2(900f, 330f));
            menu = CreateGlassButton(actions, "MenuButton", Art("SPR_UI_Button_Menu"), new Vector2(400f, 446f));
            root.SetActive(false);
        }

        private static Text PanelLabel(Transform parent, string name, float y, int size, Color color, string value)
        {
            Text label = CreateLabel(parent, name, new Vector2(0.5f, 0.5f), new Vector2(0f, y),
                new Vector2(1400f, size + 60f), size, color);
            label.text = value;
            label.resizeTextForBestFit = true;
            label.resizeTextMinSize = 24;
            label.resizeTextMaxSize = size;
            return label;
        }

        private static Button CreateGlassButton(Transform parent, string name, Sprite sprite, Vector2 size)
        {
            GameObject go = new(name, typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            go.GetComponent<RectTransform>().sizeDelta = size;
            LayoutElement layout = go.GetComponent<LayoutElement>();
            layout.preferredWidth = size.x;
            layout.preferredHeight = size.y;
            Image image = go.GetComponent<Image>();
            image.sprite = sprite;
            image.preserveAspect = true;
            Button button = go.GetComponent<Button>();
            button.targetGraphic = image;
            ColorBlock colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = Color.white;
            colors.pressedColor = new Color(0.7f, 0.95f, 1f, 1f);
            colors.fadeDuration = 0.06f;
            button.colors = colors;
            return button;
        }

        private static Image NewImage(Transform parent, string name, Sprite sprite, bool preserveAspect)
        {
            GameObject go = new(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            Image image = go.GetComponent<Image>();
            image.sprite = sprite;
            image.preserveAspect = preserveAspect;
            return image;
        }

        private static Sprite Art(string name) => AssetDatabase.LoadAssetAtPath<Sprite>($"{ArtFolder}/{name}.png");

        private static void ImportSprites()
        {
            foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { ArtFolder }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (AssetImporter.GetAtPath(path) is not TextureImporter importer)
                    continue;

                Vector4 border = path.EndsWith("SPR_UI_GlassPanel.png") ? new Vector4(80f, 80f, 80f, 80f) : Vector4.zero;
                if (importer.textureType == TextureImporterType.Sprite && importer.spriteBorder == border)
                    continue;

                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false;
                importer.spriteBorder = border;
                importer.SaveAndReimport();
            }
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
