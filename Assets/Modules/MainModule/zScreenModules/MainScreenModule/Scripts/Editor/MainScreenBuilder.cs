#if UNITY_EDITOR
using Modules.MainModule.MainScreenModule.ViewsMediators;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Modules.MainModule.MainScreenModule.Editor
{
    /// <summary>
    /// Lays out the glass main menu after Art Brief 3: logo, breathing Play button, best distance,
    /// and round sound and graphics-quality buttons over a soft vignette. Art comes from the
    /// module's Art folder, cut out of the brief's references.
    /// </summary>
    internal class MainScreenBuilder
    {
        private const string PrefabPath = "Assets/Modules/MainModule/zScreenModules/MainScreenModule/Prefabs/MainScreen.prefab";
        private const string ArtFolder  = "Assets/Modules/MainModule/zScreenModules/MainScreenModule/Art";

        private static readonly Color TextColor = new(0.86f, 0.97f, 1f);

        [MenuItem("Tools/FlowIoC-Modules/Main/Build Main Menu")]
        private static void BuildFromMenu() => new MainScreenBuilder().Build();

        public void Build()
        {
            ImportSprites();
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            GameObject root = PrefabUtility.LoadPrefabContents(PrefabPath);
            try
            {
                foreach (string old in new[] { "Buttons", "Vignette", "Logo", "PlayButton", "BestLabel", "SoundButton", "VibrationButton", "QualityButton", "LeaderboardButton", "AchievementsButton" })
                {
                    Transform child = root.transform.Find(old);
                    if (child != null)
                        Object.DestroyImmediate(child.gameObject);
                }

                Image vignette = NewImage(root.transform, "Vignette", Sprite("SPR_UI_Vignette"));
                Stretch(vignette.rectTransform);
                vignette.raycastTarget = false;

                Image logo = NewImage(root.transform, "Logo", Sprite("SPR_UI_Logo_Shardline"));
                Place(logo.rectTransform, new Vector2(0.5f, 0.7f), Vector2.zero, new Vector2(2400f, 0f));
                FitHeight(logo);
                logo.raycastTarget = false;
                // The logo floats inside a holder, so its bobbing never fights the layout.
                RectTransform logoHolder = new GameObject("LogoHolder", typeof(RectTransform)).GetComponent<RectTransform>();
                logoHolder.SetParent(root.transform, false);
                Place(logoHolder, new Vector2(0.5f, 0.7f), Vector2.zero, logo.rectTransform.sizeDelta);
                logo.rectTransform.SetParent(logoHolder, false);
                Place(logo.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, logoHolder.sizeDelta);
                logoHolder.name = "Logo";

                Image play = NewImage(root.transform, "PlayButton", Sprite("SPR_UI_Button_Play"));
                Place(play.rectTransform, new Vector2(0.5f, 0.37f), Vector2.zero, new Vector2(1000f, 0f));
                FitHeight(play);
                Button playButton = play.gameObject.AddComponent<Button>();
                Tint(playButton);

                Text best = NewText(root.transform, "BestLabel", font, 64, TextAnchor.MiddleCenter);
                Place(best.rectTransform, new Vector2(0.5f, 0.235f), Vector2.zero, new Vector2(1400f, 110f));
                best.text = "BEST  1240 m";

                Button sound = NewIconButton(root.transform, "SoundButton", Sprite("SPR_UI_Icon_SoundOn"), new Vector2(230f, 230f), out Image soundIcon);
                Button vibration = NewIconButton(root.transform, "VibrationButton", Sprite("SPR_UI_Icon_VibrationOff"), new Vector2(810f, 230f), out Image vibrationIcon);
                Button quality = NewIconButton(root.transform, "QualityButton", Sprite("SPR_UI_Icon_Quality"), new Vector2(520f, 230f), out _);
                Button leaderboard = NewIconButton(root.transform, "LeaderboardButton", Sprite("SPR_UI_Icon_Leaderboard"), new Vector2(-520f, 230f), out _, 1f);
                Button achievements = NewIconButton(root.transform, "AchievementsButton", Sprite("SPR_UI_Icon_Achievements"), new Vector2(-230f, 230f), out _, 1f);
                Text qualityLabel = NewText(quality.transform, "Label", font, 38, TextAnchor.UpperCenter);
                Place(qualityLabel.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, -34f), new Vector2(400f, 56f));
                qualityLabel.text = "BALANCED";

                MainScreenView view = root.GetComponent<MainScreenView>();
                SerializedObject serialized = new(view);
                serialized.FindProperty("_playButton").objectReferenceValue = playButton;
                serialized.FindProperty("_soundButton").objectReferenceValue = sound;
                serialized.FindProperty("_soundIcon").objectReferenceValue = soundIcon;
                serialized.FindProperty("_soundOnSprite").objectReferenceValue = Sprite("SPR_UI_Icon_SoundOn");
                serialized.FindProperty("_soundOffSprite").objectReferenceValue = Sprite("SPR_UI_Icon_SoundOff");
                serialized.FindProperty("_vibrationButton").objectReferenceValue = vibration;
                serialized.FindProperty("_vibrationIcon").objectReferenceValue = vibrationIcon;
                serialized.FindProperty("_vibrationOnSprite").objectReferenceValue = Sprite("SPR_UI_Icon_VibrationOn");
                serialized.FindProperty("_vibrationOffSprite").objectReferenceValue = Sprite("SPR_UI_Icon_VibrationOff");
                serialized.FindProperty("_qualityButton").objectReferenceValue = quality;
                serialized.FindProperty("_qualityLabel").objectReferenceValue = qualityLabel;
                serialized.FindProperty("_leaderboardButton").objectReferenceValue = leaderboard;
                serialized.FindProperty("_achievementsButton").objectReferenceValue = achievements;
                serialized.FindProperty("_bestLabel").objectReferenceValue = best;
                serialized.FindProperty("_logo").objectReferenceValue = logo.rectTransform;
                serialized.ApplyModifiedPropertiesWithoutUndo();

                PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }

            AssetDatabase.SaveAssets();
            Debug.Log("MainScreenBuilder - built the glass main menu.");
        }

        private static void ImportSprites()
        {
            foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { ArtFolder }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (AssetImporter.GetAtPath(path) is not TextureImporter importer || importer.textureType == TextureImporterType.Sprite)
                    continue;

                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false;
                importer.maxTextureSize = 2048;
                importer.SaveAndReimport();
            }
        }

        private static Sprite Sprite(string name) => AssetDatabase.LoadAssetAtPath<Sprite>($"{ArtFolder}/{name}.png");

        private static Image NewImage(Transform parent, string name, Sprite sprite)
        {
            GameObject go = new(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            Image image = go.GetComponent<Image>();
            image.sprite = sprite;
            image.preserveAspect = true;
            return image;
        }

        private static Text NewText(Transform parent, string name, Font font, int size, TextAnchor anchor)
        {
            GameObject go = new(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            go.transform.SetParent(parent, false);
            Text text = go.GetComponent<Text>();
            text.font = font;
            text.fontSize = size;
            text.fontStyle = FontStyle.Bold;
            text.alignment = anchor;
            text.color = TextColor;
            text.raycastTarget = false;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            Outline outline = go.AddComponent<Outline>();
            outline.effectColor = new Color(0f, 0.08f, 0.18f, 0.45f);
            outline.effectDistance = new Vector2(3f, -3f);
            return text;
        }

        private static Button NewIconButton(Transform parent, string name, Sprite sprite, Vector2 position, out Image icon, float anchorX = 0f)
        {
            icon = NewImage(parent, name, sprite);
            RectTransform rect = icon.rectTransform;
            rect.anchorMin = rect.anchorMax = new Vector2(anchorX, 0f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(230f, 230f);
            Button button = icon.gameObject.AddComponent<Button>();
            Tint(button);
            return button;
        }

        private static void Tint(Button button)
        {
            ColorBlock colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1f, 1f, 1f, 1f);
            colors.pressedColor = new Color(0.75f, 0.95f, 1f, 1f);
            colors.fadeDuration = 0.06f;
            button.colors = colors;
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }

        private static void Place(RectTransform rect, Vector2 anchor, Vector2 position, Vector2 size)
        {
            rect.anchorMin = rect.anchorMax = anchor;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }

        private static void FitHeight(Image image)
        {
            if (image.sprite == null)
                return;

            Vector2 size = image.rectTransform.sizeDelta;
            size.y = size.x * image.sprite.rect.height / image.sprite.rect.width;
            image.rectTransform.sizeDelta = size;
        }
    }
}
#endif
