using System.Collections;
using FlowIoC.BaseModule.Injectable.Components;
using FlowIoC.ScreenModule.ViewsMediators.Screen;
using Modules.GameplayModule.Shared.Data.ValueObjects;
using UnityEngine;
using UnityEngine.UI;

namespace Modules.GameplayModule.GameplayScreenModule.ViewsMediators
{
    /// <summary>The run's HUD: how many balls the player has left.</summary>
    [RequireComponent(typeof(ViewInjector))]
    public class GameplayScreenView : ScreenView
    {
        [SerializeField] private Text _ballsLabel;
        [SerializeField] private Text _distanceLabel;
        [SerializeField] private Text _comboLabel;
        [SerializeField] private Text _nearMissLabel;
        [SerializeField] private Button _audioButton;
        [SerializeField] private Button _qualityButton;
        [SerializeField] private Text _qualityLabel;
        [SerializeField] private Image _soundIcon;
        [SerializeField] private Sprite _soundOnSprite;
        [SerializeField] private Sprite _soundOffSprite;
        [Header("Lives")]
        [SerializeField] private Image[] _lifeIcons;
        [SerializeField] private CanvasGroup _crashFlash;
        [Header("Power-up")]
        [SerializeField] private GameObject _powerRoot;
        [SerializeField] private Text _powerLabel;
        [SerializeField] private Image _powerFill;
        [Header("Pause")]
        [SerializeField] private CanvasGroup _checkpointBanner;
        [SerializeField] private Text _checkpointLabel;

        [SerializeField] private Button _pauseButton;
        [SerializeField] private GameObject _pauseRoot;
        [SerializeField] private Button _resumeButton;
        [SerializeField] private Button _restartButton;
        [SerializeField] private Button _quitButton;
        [Header("Run Over")]
        [SerializeField] private GameObject _runOverRoot;
        [SerializeField] private CanvasGroup _runOverCanvas;
        [SerializeField] private RectTransform _resultPanel;
        [SerializeField] private RectTransform _actions;
        [SerializeField] private Text _outOfBallsLabel;
        [SerializeField] private Text _titleLabel;
        [SerializeField] private Text _distanceResultLabel;
        [SerializeField] private Text _bestLabel;
        [SerializeField] private Text _comboResultLabel;
        [SerializeField] private Text _panesLabel;
        [SerializeField] private Text _newBestLabel;
        [SerializeField] private GameObject _newBestBadge;
        [SerializeField] private Button _retryButton;
        [SerializeField] private Button _menuButton;

        private float _comboPulse;
        private float _nearMissAge = NearMissLength;
        private Vector2 _nearMissHome;
        private const float NearMissLength = 0.8f;
        private float _powerSeconds;
        private float _powerLeft;
        private static readonly string[] PowerNames = { "", "TRIPLE SHOT", "SLOW MOTION", "SHIELD" };
        private static readonly Color[] PowerColors =
        {
            Color.white, new(1f, 0.82f, 0.3f), new(0.78f, 0.55f, 1f), new(0.45f, 1f, 0.6f),
        };
        private int _shownLives;
        private float _flash;
        private int _shownBalls = -1;
        private float _ballsPunch;
        private float _lowAmmoTime;
        private float _lifeShake;
        private int _lostLife = -1;
        private float _pausePop = 1f;
        private Color _ballsColor = Color.white;
        private const int LowAmmo = 5;
        private const int CriticalAmmo = 2;
        private static readonly Color WarningColor  = new(1f, 0.72f, 0.25f);
        private static readonly Color CriticalColor = new(1f, 0.3f, 0.25f);

        private void Awake()
        {
            _ballsColor = _ballsLabel.color;
            _nearMissHome = _nearMissLabel.rectTransform.anchoredPosition;
            foreach (Button button in new[] { _pauseButton, _resumeButton, _restartButton, _quitButton, _audioButton, _qualityButton, _retryButton, _menuButton })
                if (button != null && button.GetComponent<ButtonPressFeedback>() == null)
                    button.gameObject.AddComponent<ButtonPressFeedback>();
        }
        public System.Action ToggleAudio;
        public System.Action CycleGraphicsQuality;
        public System.Action Retry;
        public System.Action Menu;
        public System.Action Pause;
        public System.Action Resume;
        public System.Action Restart;
        public System.Action Quit;

        private void OnEnable()
        {
            _audioButton.onClick.AddListener(AudioClicked);
            _qualityButton.onClick.AddListener(QualityClicked);
            _retryButton.onClick.AddListener(RetryClicked);
            _menuButton.onClick.AddListener(MenuClicked);
            _pauseButton.onClick.AddListener(PauseClicked);
            _resumeButton.onClick.AddListener(ResumeClicked);
            _restartButton.onClick.AddListener(RestartClicked);
            _quitButton.onClick.AddListener(QuitClicked);
        }

        private void OnDisable()
        {
            _audioButton.onClick.RemoveListener(AudioClicked);
            _qualityButton.onClick.RemoveListener(QualityClicked);
            _retryButton.onClick.RemoveListener(RetryClicked);
            _menuButton.onClick.RemoveListener(MenuClicked);
            _pauseButton.onClick.RemoveListener(PauseClicked);
            _resumeButton.onClick.RemoveListener(ResumeClicked);
            _restartButton.onClick.RemoveListener(RestartClicked);
            _quitButton.onClick.RemoveListener(QuitClicked);
        }

        private void AudioClicked() => ToggleAudio?.Invoke();
        private void QualityClicked() => CycleGraphicsQuality?.Invoke();
        private void RetryClicked() => Retry?.Invoke();
        private void MenuClicked() => Menu?.Invoke();
        private void PauseClicked() => Pause?.Invoke();
        private void ResumeClicked() => Resume?.Invoke();
        private void RestartClicked() => Restart?.Invoke();
        private void QuitClicked() => Quit?.Invoke();

        /// <summary>The pause panel replaces the pause button while the run is frozen.</summary>
        public void ShowPaused(bool paused)
        {
            _pauseRoot.SetActive(paused);
            _pauseButton.gameObject.SetActive(!paused);
            if (paused)
            {
                _pausePop = 0f;
                _pauseRoot.transform.localScale = Vector3.one * 0.85f;
                _resumeButton.GetComponent<ButtonPressFeedback>().PopIn(0.08f);
                _restartButton.GetComponent<ButtonPressFeedback>().PopIn(0.14f);
                _quitButton.GetComponent<ButtonPressFeedback>().PopIn(0.2f);
            }
        }
        public void ShowGraphicsQuality(int level) => _qualityLabel.text = level == 0 ? "BATTERY" : level == 2 ? "ULTRA" : "BALANCED";

        public void ShowMuted(bool muted)
        {
            if (_soundIcon != null)
                _soundIcon.sprite = muted ? _soundOffSprite : _soundOnSprite;
        }

        public override void BeforeScreenActivation()
        {
            base.BeforeScreenActivation();
            _distanceLabel.text = "0 m";
            _comboLabel.text = string.Empty;
            _comboLabel.transform.localScale = Vector3.one;
            _comboPulse = 0f;
            StopAllCoroutines();
            SetHudVisible(true);
            _runOverRoot.SetActive(false);
            _pauseRoot.SetActive(false);
            _shownLives = _lifeIcons.Length;
            foreach (Image icon in _lifeIcons)
            {
                icon.color = Color.white;
                icon.transform.localRotation = Quaternion.identity;
                icon.transform.localScale = Vector3.one;
            }
            _flash = 0f;
            _crashFlash.alpha = 0f;
            _shownBalls = -1;
            _ballsPunch = 0f;
            _lifeShake = 0f;
            _lostLife = -1;
            _pausePop = 1f;
            _ballsLabel.color = _ballsColor;
            _ballsLabel.transform.localScale = Vector3.one;
            _pauseButton.GetComponent<ButtonPressFeedback>().PopIn(0.25f);
            ShowPowerUp(0, 0f);
            ResetBanner();
            _nearMissAge = NearMissLength;
            AnimateNearMiss();
        }

        /// <summary>A banner naming the zone just reached; it pops in and fades out on its own.</summary>
        public void ShowCheckpoint(int checkpoint, string zoneName, bool isNew)
        {
            if (_checkpointBanner == null)
                return;

            ShowBanner(string.IsNullOrEmpty(zoneName)
                ? $"ZONE {checkpoint}\n<size=40>CHECKPOINT  +10</size>"
                : isNew
                    ? $"<size=40>NEW ZONE UNLOCKED</size>\n{zoneName.ToUpperInvariant()}\n<size=40>ZONE {checkpoint}   +10</size>"
                    : $"{zoneName.ToUpperInvariant()}\n<size=40>ZONE {checkpoint}   CHECKPOINT  +10</size>");
        }

        public void ShowBossDefeated(int balls) => ShowBanner($"BOSS DOWN\n<size=40>+{balls}</size>");

        private void ShowBanner(string text)
        {
            if (_checkpointBanner == null)
                return;

            _checkpointLabel.text = text;
            // A second banner restarts the animation rather than fighting the first one.
            if (_bannerRoutine != null)
                StopCoroutine(_bannerRoutine);
            _bannerRoutine = StartCoroutine(FadeCheckpoint());
        }

        private System.Collections.IEnumerator FadeCheckpoint()
        {
            // Slams in a little oversized and settles with a bounce, holds, then drifts up and away.
            const float duration = 2.4f;
            var rect = (RectTransform)_checkpointBanner.transform;
            _bannerHome ??= rect.anchoredPosition;
            Vector2 home = _bannerHome.Value;
            for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
            {
                float enter = Mathf.Clamp01(t / 0.35f);
                float leave = Mathf.Clamp01((t - 1.75f) / 0.65f);
                float settle = EaseOutBack(enter, 2.4f);
                _checkpointBanner.alpha = Mathf.Clamp01(t / 0.12f) * (1f - leave);
                _checkpointBanner.transform.localScale = new Vector3(Mathf.Lerp(1.6f, 1f, settle), Mathf.Lerp(0.4f, 1f, settle), 1f);
                rect.anchoredPosition = home + new Vector2(0f, leave * leave * 140f);
                yield return null;
            }
            ResetBanner();
        }

        /// <summary>A banner cut short - by the run ending, or the screen going back to the pool - must not stay up.</summary>
        private void ResetBanner()
        {
            if (_checkpointBanner == null)
                return;
            _checkpointBanner.alpha = 0f;
            _checkpointBanner.transform.localScale = Vector3.one;
            if (_bannerHome != null)
                ((RectTransform)_checkpointBanner.transform).anchoredPosition = _bannerHome.Value;
        }

        private Vector2? _bannerHome;
        private Coroutine _bannerRoutine;

        private static float EaseOutBack(float t, float overshoot)
        {
            float u = t - 1f;
            return 1f + u * u * ((overshoot + 1f) * u + overshoot);
        }

        /// <summary>The power-up in effect, with a bar running down its seconds. A shield shows a full bar.</summary>
        public void ShowPowerUp(int power, float seconds)
        {
            if (_powerRoot == null)
                return;

            bool on = power > 0 && power < PowerNames.Length;
            _powerRoot.SetActive(on);
            if (!on)
                return;

            _powerLabel.text = PowerNames[power];
            _powerLabel.color = PowerColors[power];
            _powerFill.color = PowerColors[power];
            _powerSeconds = seconds;
            _powerLeft = seconds;
            _powerFill.fillAmount = 1f;
        }

        /// <summary>How many lives this run starts with: that many icons, all full; the rest hidden.</summary>
        public void ShowLifeSlots(int lives)
        {
            for (int i = 0; i < _lifeIcons.Length; i++)
            {
                _lifeIcons[i].gameObject.SetActive(i < lives);
                _lifeIcons[i].color = Color.white;
            }
            _shownLives = lives;
        }

        /// <summary>Lives left: lost ones fade to a ghost, and losing one flashes the screen.</summary>
        public void ShowLives(int lives)
        {
            for (int i = 0; i < _lifeIcons.Length; i++)
                _lifeIcons[i].color = i < lives ? Color.white : new Color(1f, 1f, 1f, 0.18f);

            if (lives < _shownLives)
            {
                _flash = 1f;
                _lifeShake = 1f;
                _lostLife = Mathf.Clamp(lives, 0, _lifeIcons.Length - 1);
            }
            _shownLives = lives;
        }

        /// <summary>The count punches up when it changes - harder on a gain - and pulses red when low.</summary>
        public void ShowBalls(int balls)
        {
            _ballsLabel.text = balls.ToString();
            if (_shownBalls >= 0 && balls != _shownBalls)
                _ballsPunch = balls > _shownBalls ? 1f : 0.45f;
            _shownBalls = balls;
        }
        public void ShowDistance(float distance) => _distanceLabel.text = $"{Mathf.FloorToInt(distance)} m";
        public void ShowCombo(int combo)
        {
            _comboLabel.text = combo > 1 ? $"x{combo} COMBO" : string.Empty;
            _comboPulse = combo > 1 ? 1f : 0f;
        }

        /// <summary>CLOSE! snaps in, hangs for a moment, then rises and fades. Another one starts it over.</summary>
        public void ShowNearMiss(int balls)
        {
            _nearMissLabel.text = $"CLOSE!  +{balls}";
            _nearMissAge = 0f;
            AnimateNearMiss();
        }

        private void AnimateNearMiss()
        {
            float enter = Mathf.Clamp01(_nearMissAge / 0.18f);
            float leave = Mathf.Clamp01((_nearMissAge - 0.45f) / (NearMissLength - 0.45f));
            _nearMissLabel.transform.localScale = Vector3.one * Mathf.Lerp(0.5f, 1f, EaseOutBack(enter, 2.6f));
            _nearMissLabel.rectTransform.anchoredPosition = _nearMissHome + new Vector2(0f, leave * 70f);
            Color color = _nearMissLabel.color;
            color.a = 1f - leave;
            _nearMissLabel.color = color;
        }

        public void ShowRunResult(RunResultVO result)
        {
            StopAllCoroutines();
            ResetBanner();
            _resultDistance = result.Distance;
            _distanceResultLabel.text = "0 m";
            _bestLabel.text = $"BEST  {Mathf.FloorToInt(result.BestDistance)} m";
            _comboResultLabel.text = $"MAX COMBO  x{result.MaxCombo}";
            _panesLabel.text = $"PANES  {result.PanesBroken}";
            _titleLabel.text = "R U N    O V E R";
            _outOfBallsLabel.text = result.Crashed ? "C R A S H E D" : "O U T    O F    B A L L S";
            (_newBestBadge != null ? _newBestBadge : _newBestLabel.gameObject).SetActive(result.IsNewBest);
            _distanceResultLabel.color = result.IsNewBest
                ? new Color(0.55f, 1f, 1f, 1f)
                : Color.white;
            (_newBestBadge != null ? _newBestBadge : _newBestLabel.gameObject).transform.localScale = Vector3.one;
            ApplyResponsiveLayout();
            StartCoroutine(PlayRunOverSequence());
        }

        private IEnumerator PlayRunOverSequence()
        {
            SetHudVisible(false);
            _runOverRoot.SetActive(true);
            _runOverCanvas.alpha = 1f;
            _outOfBallsLabel.gameObject.SetActive(true);
            _resultPanel.gameObject.SetActive(false);
            _actions.gameObject.SetActive(false);
            yield return FadeLabel(_outOfBallsLabel, 0f, 1f, 0.18f);
            yield return new WaitForSecondsRealtime(0.32f);
            yield return FadeLabel(_outOfBallsLabel, 1f, 0f, 0.18f);
            _outOfBallsLabel.gameObject.SetActive(false);

            _resultPanel.gameObject.SetActive(true);
            _actions.gameObject.SetActive(true);
            Vector3 finalScale = _resultPanel.localScale;
            _resultPanel.localScale = new Vector3(finalScale.x, 0.015f, 1f);
            float elapsed = 0f;
            const float duration = 0.28f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / duration));
                _resultPanel.localScale = new Vector3(finalScale.x, Mathf.Lerp(0.015f, finalScale.y, t), 1f);
                yield return null;
            }
            _resultPanel.localScale = finalScale;
            _retryButton.GetComponent<ButtonPressFeedback>().PopIn(0f);
            _menuButton.GetComponent<ButtonPressFeedback>().PopIn(0.08f);

            // The distance counts up to the result rather than appearing at once.
            float target = _resultDistance;
            const float countLength = 0.7f;
            for (float t = 0f; t < countLength; t += Time.unscaledDeltaTime)
            {
                float k = 1f - Mathf.Pow(1f - t / countLength, 3f);
                _distanceResultLabel.text = $"{Mathf.FloorToInt(target * k)} m";
                yield return null;
            }
            _distanceResultLabel.text = $"{Mathf.FloorToInt(target)} m";

            // A new best keeps its badge throbbing for as long as the panel is up.
            GameObject badge = _newBestBadge != null ? _newBestBadge : _newBestLabel.gameObject;
            for (float t = 0f; badge.activeSelf; t += Time.unscaledDeltaTime)
            {
                badge.transform.localScale = Vector3.one * (1f + Mathf.Abs(Mathf.Sin(t * 4f)) * 0.12f);
                yield return null;
            }
        }

        private float _resultDistance;

        private static IEnumerator FadeLabel(Text label, float from, float to, float duration)
        {
            float elapsed = 0f;
            Color color = label.color;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                color.a = Mathf.Lerp(from, to, Mathf.Clamp01(elapsed / duration));
                label.color = color;
                yield return null;
            }
            color.a = to;
            label.color = color;
        }

        private void SetHudVisible(bool visible)
        {
            // The ball count sits in a counter with its icon; hide the whole counter.
            Transform counter = _ballsLabel.transform.parent;
            (counter != null && counter != transform ? counter.gameObject : _ballsLabel.gameObject).SetActive(visible);
            _distanceLabel.gameObject.SetActive(visible);
            _comboLabel.gameObject.SetActive(visible);
            _nearMissLabel.gameObject.SetActive(visible);
            if (!visible && _powerRoot != null)
                _powerRoot.SetActive(false);
            // Sound and quality live on the pause panel; during play only the pause button shows.
            _pauseButton.gameObject.SetActive(visible);
            if (_lifeIcons.Length > 0)
                _lifeIcons[0].transform.parent.gameObject.SetActive(visible);
            if (!visible)
                _pauseRoot.SetActive(false);
        }

        private void ApplyResponsiveLayout()
        {
            bool wide = (float)Screen.width / Screen.height >= 2f;
            // Wide phones (20:9 and wider): the panel on the left, Retry over Menu on the right.
            // Anything narrower: the panel centred with the two buttons in a row underneath.
            if (wide)
            {
                _resultPanel.anchorMin = _resultPanel.anchorMax = new Vector2(0.38f, 0.52f);
                _resultPanel.anchoredPosition = Vector2.zero;
                _actions.anchorMin = _actions.anchorMax = new Vector2(0.78f, 0.5f);
                _actions.anchoredPosition = Vector2.zero;
                _actions.sizeDelta = new Vector2(960f, 1000f);
                var layout = _actions.GetComponent<HorizontalLayoutGroup>();
                layout.enabled = false;
                PlaceWideButton(_retryButton, 190f, new Vector2(900f, 330f));
                PlaceWideButton(_menuButton, -260f, new Vector2(400f, 446f));
            }
            else
            {
                _resultPanel.anchorMin = _resultPanel.anchorMax = new Vector2(0.5f, 0.6f);
                _resultPanel.anchoredPosition = Vector2.zero;
                _actions.anchorMin = _actions.anchorMax = new Vector2(0.5f, 0.16f);
                _actions.anchoredPosition = Vector2.zero;
                _actions.sizeDelta = new Vector2(1500f, 460f);
                _actions.GetComponent<HorizontalLayoutGroup>().enabled = true;
            }
        }

        private static void PlaceWideButton(Button button, float y, Vector2 size)
        {
            var rect = (RectTransform)button.transform;
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(0f, y);
            rect.sizeDelta = size;
        }

        private void Update()
        {
            if (_powerSeconds > 0f && _powerLeft > 0f && _powerFill != null && Time.timeScale > 0f)
            {
                _powerLeft -= Time.unscaledDeltaTime;
                _powerFill.fillAmount = Mathf.Clamp01(_powerLeft / _powerSeconds);
            }

            if (_flash > 0f)
            {
                _flash = Mathf.Max(0f, _flash - Time.unscaledDeltaTime * 2.6f);
                _crashFlash.alpha = _flash * 0.55f;
            }

            AnimateBalls();
            AnimateLives();
            if (_nearMissAge < NearMissLength)
            {
                _nearMissAge += Time.unscaledDeltaTime;
                AnimateNearMiss();
            }
            if (_pausePop < 1f)
            {
                _pausePop = Mathf.Min(1f, _pausePop + Time.unscaledDeltaTime / 0.3f);
                _pauseRoot.transform.localScale = Vector3.one * Mathf.Lerp(0.85f, 1f, EaseOutBack(_pausePop, 1.8f));
            }

            if (_comboPulse <= 0f)
                return;

            _comboPulse = Mathf.Max(0f, _comboPulse - Time.unscaledDeltaTime * 5.5f);
            var bounce = Mathf.Sin(_comboPulse * Mathf.PI) * 0.22f;
            _comboLabel.transform.localScale = Vector3.one * (1f + bounce);
        }

        private void AnimateBalls()
        {
            float dt = Time.unscaledDeltaTime;
            _ballsPunch = Mathf.Max(0f, _ballsPunch - dt * 4f);
            bool low = _shownBalls >= 0 && _shownBalls <= LowAmmo;
            _lowAmmoTime = low ? _lowAmmoTime + dt : 0f;
            // Amber from five balls left, red and faster from two: the count itself is the warning.
            bool critical = low && _shownBalls <= CriticalAmmo;
            float warn = low ? (Mathf.Sin(_lowAmmoTime * (critical ? 18f : 12f)) * 0.5f + 0.5f) : 0f;
            float punch = Mathf.Sin(_ballsPunch * Mathf.PI) * 0.3f;
            _ballsLabel.transform.localScale = Vector3.one * (1f + punch + warn * 0.06f);
            _ballsLabel.color = low
                ? Color.Lerp(_ballsColor, critical ? CriticalColor : WarningColor, 0.5f + warn * 0.5f)
                : _ballsColor;
        }

        private void AnimateLives()
        {
            if (_lifeShake <= 0f || _lostLife < 0)
                return;
            _lifeShake = Mathf.Max(0f, _lifeShake - Time.unscaledDeltaTime * 2.5f);
            Transform icon = _lifeIcons[_lostLife].transform;
            icon.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(_lifeShake * 40f) * 22f * _lifeShake);
            icon.localScale = Vector3.one * (1f + _lifeShake * 0.5f);
        }

        protected override void PlayShowAnimation() => ShowCompleted?.Invoke(this);

        protected override void PlayHideAnimation() => HideCompleted?.Invoke(this);
    }
}
