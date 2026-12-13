using System;
using FlowIoC.BaseModule.Injectable.Components;
using FlowIoC.ScreenModule.ViewsMediators.Screen;
using UnityEngine;
using UnityEngine.UI;

namespace Modules.MainModule.MainScreenModule.ViewsMediators
{
    /// <summary>
    /// The glass main menu over the live sky city: the Shardline logo, a Play button that breathes,
    /// the best distance, and round sound and graphics-quality buttons.
    /// </summary>
    [RequireComponent(typeof(ViewInjector))]
    public class MainScreenView : ScreenView
    {
        private static readonly string[] QualityNames = { "BATTERY", "BALANCED", "ULTRA" };

        [SerializeField] private Button        _playButton;
        [SerializeField] private Button        _soundButton;
        [SerializeField] private Image         _soundIcon;
        [SerializeField] private Sprite        _soundOnSprite;
        [SerializeField] private Sprite        _soundOffSprite;
        [SerializeField] private Button        _vibrationButton;
        [SerializeField] private Image         _vibrationIcon;
        [SerializeField] private Sprite        _vibrationOnSprite;
        [SerializeField] private Sprite        _vibrationOffSprite;
        [SerializeField] private Button        _cameraButton;
        [SerializeField] private Image         _cameraIcon;
        [SerializeField] private Sprite        _cameraOnSprite;
        [SerializeField] private Sprite        _cameraOffSprite;
        [SerializeField] private Button        _collectionButton;
        [SerializeField] private Button        _qualityButton;
        [SerializeField] private Text          _qualityLabel;
        [SerializeField] private Button        _leaderboardButton;
        [SerializeField] private Button        _achievementsButton;
        [SerializeField] private Text          _bestLabel;
        [SerializeField] private GameObject    _startZone;
        [SerializeField] private Button        _previousZoneButton;
        [SerializeField] private Button        _nextZoneButton;
        [SerializeField] private Text          _startZoneLabel;
        [SerializeField] private RectTransform _logo;

        public Action PlayClicked;
        public Action SoundClicked;
        public Action VibrationClicked;
        public Action CameraClicked;
        public Action CollectionClicked;
        public Action QualityClicked;
        public Action LeaderboardClicked;
        public Action AchievementsClicked;
        public Action PreviousZoneClicked;
        public Action NextZoneClicked;

        private float _time;
        private float _intro;
        private CanvasGroup _bestGroup;
        private CanvasGroup _startZoneGroup;
        private Button[] _roundButtons;

        private const float IntroLength = 1.1f;
        private int _shownStartZone = -1;
        private float _zoneSlide;
        private Vector2 _zoneLabelHome;

        private void Awake()
        {
            _roundButtons = new[]
            {
                _soundButton, _vibrationButton, _cameraButton, _collectionButton,
                _qualityButton, _leaderboardButton, _achievementsButton,
                _previousZoneButton, _nextZoneButton,
            };
            foreach (Button button in _roundButtons)
                if (button != null && button.GetComponent<ButtonPressFeedback>() == null)
                    button.gameObject.AddComponent<ButtonPressFeedback>();

            _bestGroup = GroupOf(BestPlate);
            if (_startZoneLabel != null)
                _zoneLabelHome = _startZoneLabel.rectTransform.anchoredPosition;
            if (_startZone != null)
                _startZoneGroup = GroupOf(_startZone);
        }

        private static CanvasGroup GroupOf(GameObject target) =>
            target.TryGetComponent(out CanvasGroup group) ? group : target.AddComponent<CanvasGroup>();

        /// <summary>
        /// Every opening plays the menu in: the logo drops from above, Play bounces up from nothing,
        /// the best distance and the zone picker fade up, then the round buttons pop in one by one.
        /// The screen is usable throughout - this is the look of it, not a gate.
        /// </summary>
        public override void BeforeScreenActivation()
        {
            base.BeforeScreenActivation();
            _intro = 0f;
            _time = 0f;
            for (int i = 0; i < _roundButtons.Length; i++)
                if (_roundButtons[i] != null)
                    _roundButtons[i].GetComponent<ButtonPressFeedback>().PopIn(0.42f + i * 0.045f);
            ApplyIntro();
        }

        private void ApplyIntro()
        {
            float logo = EaseOutCubic(Phase(0f, 0.55f));
            float play = EaseOutBack(Phase(0.15f, 0.5f), 2.2f);
            float info = EaseOutCubic(Phase(0.3f, 0.45f));

            _logo.anchoredPosition = new Vector2(0f, Mathf.Sin(_time * 0.9f) * 12f + (1f - logo) * 260f);
            float breathe = 1f + Mathf.Sin(_time * 2.4f) * 0.025f * play;
            _playButton.transform.localScale = Vector3.one * (play * breathe);
            _bestGroup.alpha = info;
            _bestGroup.transform.localScale = Vector3.one * Mathf.Lerp(0.85f, 1f, info);
            if (_startZoneGroup != null)
                _startZoneGroup.alpha = info;

            if (_startZoneLabel != null)
            {
                _zoneSlide = Mathf.MoveTowards(_zoneSlide, 0f, Time.unscaledDeltaTime * 5f);
                float slide = _zoneSlide * Mathf.Abs(_zoneSlide);
                _startZoneLabel.rectTransform.anchoredPosition = _zoneLabelHome + new Vector2(slide * 60f, 0f);
                var c = _startZoneLabel.color;
                c.a = 1f - Mathf.Abs(slide);
                _startZoneLabel.color = c;
            }
        }

        private float Phase(float delay, float duration) => Mathf.Clamp01((_intro - delay) / duration);

        private static float EaseOutCubic(float t) => 1f - Mathf.Pow(1f - t, 3f);

        private static float EaseOutBack(float t, float overshoot)
        {
            float u = t - 1f;
            return 1f + u * u * ((overshoot + 1f) * u + overshoot);
        }

        private void OnEnable()
        {
            _playButton.onClick.AddListener(OnPlayClicked);
            _soundButton.onClick.AddListener(OnSoundClicked);
            _vibrationButton.onClick.AddListener(OnVibrationClicked);
            _cameraButton.onClick.AddListener(OnCameraClicked);
            _collectionButton.onClick.AddListener(OnCollectionClicked);
            _qualityButton.onClick.AddListener(OnQualityClicked);
            _leaderboardButton.onClick.AddListener(OnLeaderboardClicked);
            _achievementsButton.onClick.AddListener(OnAchievementsClicked);
            if (_previousZoneButton != null) _previousZoneButton.onClick.AddListener(OnPreviousZoneClicked);
            if (_nextZoneButton != null) _nextZoneButton.onClick.AddListener(OnNextZoneClicked);
        }

        private void OnDisable()
        {
            _playButton.onClick.RemoveListener(OnPlayClicked);
            _soundButton.onClick.RemoveListener(OnSoundClicked);
            _vibrationButton.onClick.RemoveListener(OnVibrationClicked);
            _cameraButton.onClick.RemoveListener(OnCameraClicked);
            _collectionButton.onClick.RemoveListener(OnCollectionClicked);
            _qualityButton.onClick.RemoveListener(OnQualityClicked);
            _leaderboardButton.onClick.RemoveListener(OnLeaderboardClicked);
            _achievementsButton.onClick.RemoveListener(OnAchievementsClicked);
            if (_previousZoneButton != null) _previousZoneButton.onClick.RemoveListener(OnPreviousZoneClicked);
            if (_nextZoneButton != null) _nextZoneButton.onClick.RemoveListener(OnNextZoneClicked);
        }

        private void OnPlayClicked() => PlayClicked?.Invoke();
        private void OnSoundClicked() => SoundClicked?.Invoke();
        private void OnVibrationClicked() => VibrationClicked?.Invoke();
        private void OnCameraClicked() => CameraClicked?.Invoke();
        private void OnCollectionClicked() => CollectionClicked?.Invoke();
        private void OnQualityClicked() => QualityClicked?.Invoke();
        private void OnLeaderboardClicked() => LeaderboardClicked?.Invoke();
        private void OnAchievementsClicked() => AchievementsClicked?.Invoke();
        private void OnPreviousZoneClicked() => PreviousZoneClicked?.Invoke();
        private void OnNextZoneClicked() => NextZoneClicked?.Invoke();

        /// <summary>
        /// The zone the next run starts in, counted from zero, out of the furthest one reached. The
        /// picker stays hidden until a second zone has been reached, and each arrow dims at its end.
        /// </summary>
        public void ShowStartZone(int startZone, int bestZone)
        {
            if (_startZone == null)
                return;

            _startZone.SetActive(bestZone > 0);
            // Paging slides the new number in from the side the arrow points to.
            if (_shownStartZone >= 0 && startZone != _shownStartZone)
                _zoneSlide = startZone > _shownStartZone ? 1f : -1f;
            _shownStartZone = startZone;
            // Where the next run picks up, and under it how far the map has been opened.
            _startZoneLabel.supportRichText = true;
            _startZoneLabel.text = startZone == bestZone
                ? $"CONTINUE  ZONE {startZone + 1}"
                : $"START  ZONE {startZone + 1}\n<size={_startZoneLabel.fontSize * 6 / 10}>FURTHEST  ZONE {bestZone + 1}</size>";
            _previousZoneButton.interactable = startZone > 0;
            _nextZoneButton.interactable = startZone < bestZone;
        }

        public void ShowBest(float bestDistance)
        {
            bool any = bestDistance >= 1f;
            _bestLabel.text = any ? $"BEST  {Mathf.FloorToInt(bestDistance)} m" : string.Empty;
            BestPlate.SetActive(any);
        }

        /// <summary>The glass plate the best distance sits on, or the label itself where there is none.</summary>
        private GameObject BestPlate =>
            _bestLabel.transform.parent != transform ? _bestLabel.transform.parent.gameObject : _bestLabel.gameObject;

        public void ShowMuted(bool muted) => _soundIcon.sprite = muted ? _soundOffSprite : _soundOnSprite;

        public void ShowVibration(bool on) => _vibrationIcon.sprite = on ? _vibrationOnSprite : _vibrationOffSprite;

        public void ShowCameraMotion(bool on) => _cameraIcon.sprite = on ? _cameraOnSprite : _cameraOffSprite;

        public void ShowGraphicsQuality(int level) => _qualityLabel.text = QualityNames[Mathf.Clamp(level, 0, QualityNames.Length - 1)];

        private void Update()
        {
            // The Play button breathes and the logo floats a little: the menu is never quite still.
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            _time += dt;
            _intro = Mathf.Min(_intro + dt, IntroLength);
            ApplyIntro();
        }

        protected override void PlayShowAnimation() => ShowCompleted?.Invoke(this);

        protected override void PlayHideAnimation() => HideCompleted?.Invoke(this);
    }
}
