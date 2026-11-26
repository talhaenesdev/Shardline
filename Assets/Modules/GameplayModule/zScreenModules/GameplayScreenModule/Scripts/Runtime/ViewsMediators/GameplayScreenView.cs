using FlowIoC.BaseModule.Injectable.Components;
using FlowIoC.ScreenModule.ViewsMediators.Screen;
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
        [SerializeField] private Button _audioButton;
        [SerializeField] private Button _qualityButton;
        [SerializeField] private Text _qualityLabel;

        private float _comboPulse;
        public System.Action ToggleAudio;
        public System.Action CycleGraphicsQuality;

        private void OnEnable()
        {
            _audioButton.onClick.AddListener(AudioClicked);
            _qualityButton.onClick.AddListener(QualityClicked);
        }

        private void OnDisable()
        {
            _audioButton.onClick.RemoveListener(AudioClicked);
            _qualityButton.onClick.RemoveListener(QualityClicked);
        }

        private void AudioClicked() => ToggleAudio?.Invoke();
        private void QualityClicked() => CycleGraphicsQuality?.Invoke();
        public void ShowGraphicsQuality(int level) => _qualityLabel.text = level == 0 ? "BATTERY" : level == 2 ? "ULTRA" : "BALANCED";

        public override void BeforeScreenActivation()
        {
            base.BeforeScreenActivation();
            _distanceLabel.text = "0 m";
            _comboLabel.text = string.Empty;
            _comboLabel.transform.localScale = Vector3.one;
            _comboPulse = 0f;
        }

        public void ShowBalls(int balls) => _ballsLabel.text = balls.ToString();
        public void ShowDistance(float distance) => _distanceLabel.text = $"{Mathf.FloorToInt(distance)} m";
        public void ShowCombo(int combo)
        {
            _comboLabel.text = combo > 1 ? $"x{combo} COMBO" : string.Empty;
            _comboPulse = combo > 1 ? 1f : 0f;
        }

        private void Update()
        {
            if (_comboPulse <= 0f)
                return;

            _comboPulse = Mathf.Max(0f, _comboPulse - Time.unscaledDeltaTime * 5.5f);
            var bounce = Mathf.Sin(_comboPulse * Mathf.PI) * 0.22f;
            _comboLabel.transform.localScale = Vector3.one * (1f + bounce);
        }

        protected override void PlayShowAnimation() => ShowCompleted?.Invoke(this);

        protected override void PlayHideAnimation() => HideCompleted?.Invoke(this);
    }
}
