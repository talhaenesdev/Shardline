using System;
using System.Collections.Generic;
using FlowIoC.BaseModule.Injectable.Components;
using FlowIoC.ScreenModule.ViewsMediators.Screen;
using Modules.GameplayModule.Shared.Data.UnityObjects;
using Modules.GameplayModule.Shared.Data.ValueObjects;
using UnityEngine;
using UnityEngine.UI;

namespace Modules.GameplayModule.CollectionScreenModule.ViewsMediators
{
    /// <summary>
    /// The collection popup: the shard balance, today's three missions with a bar each, and a row
    /// of ball skins showing their price, or a tick on the one worn.
    /// </summary>
    [RequireComponent(typeof(ViewInjector))]
    public class CollectionScreenView : ScreenView
    {
        [SerializeField] private Button   _closeButton;
        [SerializeField] private Text     _shardsLabel;
        [SerializeField] private Text[]   _missionLabels;
        [SerializeField] private Text[]   _missionProgress;
        [SerializeField] private Image[]  _missionFills;
        [SerializeField] private Button[] _skinButtons;
        [SerializeField] private Image[]  _skinSwatches;
        [SerializeField] private Text[]   _skinLabels;
        [SerializeField] private Image[]  _skinFrames;
        [SerializeField] private Button[] _upgradeButtons;
        [SerializeField] private Text[]   _upgradeNames;
        [SerializeField] private Text[]   _upgradeCosts;
        [SerializeField] private Image[]  _upgradePips;

        private static readonly Color DoneColor = new(0.45f, 1f, 0.6f);
        private static readonly Color BarColor  = new(0.4f, 0.9f, 1f);
        private readonly List<BallSkinCVO> _skins = new();
        private readonly List<Action> _skinHandlers = new();

        private float[] _fillTargets;
        private float   _open;

        public Action Close;

        private void Awake()
        {
            _fillTargets = new float[_missionFills.Length];
            AddFeedback(_closeButton);
            foreach (Button button in _skinButtons) AddFeedback(button);
            foreach (Button button in _upgradeButtons) AddFeedback(button);
        }

        private static void AddFeedback(Button button)
        {
            if (button != null && button.GetComponent<ButtonPressFeedback>() == null)
                button.gameObject.AddComponent<ButtonPressFeedback>();
        }

        /// <summary>
        /// The popup swells in from slightly small, its cards pop in one after another, and the
        /// mission bars fill from empty to where they stand.
        /// </summary>
        public override void BeforeScreenActivation()
        {
            base.BeforeScreenActivation();
            _open = 0f;
            transform.localScale = Vector3.one * 0.9f;
            for (int i = 0; i < _missionFills.Length; i++)
                _missionFills[i].fillAmount = 0f;
            float delay = 0.12f;
            foreach (Button button in _upgradeButtons)
                if (button != null) { button.GetComponent<ButtonPressFeedback>().PopIn(delay); delay += 0.05f; }
            foreach (Button button in _skinButtons)
                if (button != null) { button.GetComponent<ButtonPressFeedback>().PopIn(delay); delay += 0.04f; }
        }

        private void Update()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            if (_open < 1f)
            {
                _open = Mathf.Min(1f, _open + dt / 0.28f);
                float u = _open - 1f;
                transform.localScale = Vector3.one * Mathf.Lerp(0.9f, 1f, 1f + u * u * (2.7f * u + 1.7f));
            }

            for (int i = 0; i < _missionFills.Length; i++)
                _missionFills[i].fillAmount = Mathf.MoveTowards(
                    _missionFills[i].fillAmount, _fillTargets[i], dt * 1.6f);
        }
        public Action<int> SkinClicked;
        public Action<int> UpgradeClicked;

        private void OnEnable()
        {
            _closeButton.onClick.AddListener(OnCloseClicked);
            _skinHandlers.Clear();
            for (int i = 0; i < _skinButtons.Length; i++)
            {
                int index = i;
                Action handler = () => SkinClicked?.Invoke(index);
                _skinHandlers.Add(handler);
                _skinButtons[i].onClick.AddListener(handler.Invoke);
            }

            for (int i = 0; i < _upgradeButtons.Length; i++)
            {
                int index = i;
                _upgradeButtons[i].onClick.AddListener(() => UpgradeClicked?.Invoke(index));
            }
        }

        private void OnDisable()
        {
            _closeButton.onClick.RemoveListener(OnCloseClicked);
            foreach (Button button in _skinButtons)
                button.onClick.RemoveAllListeners();
            foreach (Button button in _upgradeButtons)
                button.onClick.RemoveAllListeners();
        }

        private void OnCloseClicked() => Close?.Invoke();

        public void ShowSkins(IReadOnlyList<BallSkinCVO> skins)
        {
            _skins.Clear();
            _skins.AddRange(skins);
            for (int i = 0; i < _skinButtons.Length; i++)
            {
                bool shown = i < _skins.Count;
                _skinButtons[i].gameObject.SetActive(shown);
                if (shown)
                    _skinSwatches[i].color = _skins[i].Ball;
            }
        }

        public void ShowCollection(RD_GameplayRecord record)
        {
            _shardsLabel.text = record.Shards.ToString();

            for (int i = 0; i < _missionLabels.Length; i++)
            {
                bool shown = i < record.Missions.Count;
                _missionLabels[i].transform.parent.gameObject.SetActive(shown);
                if (!shown)
                    continue;

                MissionRVO mission = record.Missions[i];
                _missionLabels[i].text = mission.Text;
                _missionProgress[i].text = mission.IsDone ? $"DONE  +{mission.Reward}" : $"{mission.Progress}/{mission.Target}   +{mission.Reward}";
                _fillTargets[i] = mission.Target > 0 ? Mathf.Clamp01((float) mission.Progress / mission.Target) : 0f;
                _missionFills[i].color = mission.IsDone ? DoneColor : BarColor;
            }

            // Five pips per upgrade, lit up to its level; pips past its last level stay hidden.
            const int pipsEach = 5;
            for (int i = 0; i < _upgradeButtons.Length; i++)
            {
                bool shown = i < record.Upgrades.Count;
                _upgradeButtons[i].gameObject.SetActive(shown);
                if (!shown)
                    continue;

                UpgradeRVO upgrade = record.Upgrades[i];
                bool full = upgrade.Level >= upgrade.MaxLevel;
                _upgradeNames[i].text = upgrade.Name.ToUpperInvariant();
                _upgradeCosts[i].text = full ? "MAX" : $"{upgrade.Gain}   {upgrade.Cost}";
                _upgradeCosts[i].color = full || record.Shards >= upgrade.Cost ? Color.white : new Color(1f, 1f, 1f, 0.45f);
                for (int p = 0; p < pipsEach; p++)
                {
                    Image pip = _upgradePips[i * pipsEach + p];
                    pip.gameObject.SetActive(p < upgrade.MaxLevel);
                    pip.color = p < upgrade.Level ? BarColor : new Color(0.05f, 0.2f, 0.3f, 0.55f);
                }
            }

            for (int i = 0; i < _skinButtons.Length && i < _skins.Count; i++)
            {
                bool owned = i == 0 || record.OwnedSkins.Contains(i);
                bool worn = record.SelectedSkin == i;
                _skinLabels[i].text = worn ? "WORN" : owned ? _skins[i].Name.ToUpperInvariant() : _skins[i].Price.ToString();
                _skinFrames[i].color = worn ? Color.white : owned ? new Color(1f, 1f, 1f, 0.45f) : new Color(1f, 1f, 1f, 0.15f);
            }
        }
    }
}
