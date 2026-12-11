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
            _startZoneLabel.text = $"START  ZONE {startZone + 1}";
            _previousZoneButton.interactable = startZone > 0;
            _nextZoneButton.interactable = startZone < bestZone;
        }

        public void ShowBest(float bestDistance) =>
            _bestLabel.text = bestDistance >= 1f ? $"BEST  {Mathf.FloorToInt(bestDistance)} m" : string.Empty;

        public void ShowMuted(bool muted) => _soundIcon.sprite = muted ? _soundOffSprite : _soundOnSprite;

        public void ShowVibration(bool on) => _vibrationIcon.sprite = on ? _vibrationOnSprite : _vibrationOffSprite;

        public void ShowCameraMotion(bool on) => _cameraIcon.sprite = on ? _cameraOnSprite : _cameraOffSprite;

        public void ShowGraphicsQuality(int level) => _qualityLabel.text = QualityNames[Mathf.Clamp(level, 0, QualityNames.Length - 1)];

        private void Update()
        {
            // The Play button breathes and the logo floats a little: the menu is never quite still.
            _time += Time.unscaledDeltaTime;
            _playButton.transform.localScale = Vector3.one * (1f + Mathf.Sin(_time * 2.4f) * 0.025f);
            _logo.anchoredPosition = new Vector2(0f, Mathf.Sin(_time * 0.9f) * 12f);
        }

        protected override void PlayShowAnimation() => ShowCompleted?.Invoke(this);

        protected override void PlayHideAnimation() => HideCompleted?.Invoke(this);
    }
}
