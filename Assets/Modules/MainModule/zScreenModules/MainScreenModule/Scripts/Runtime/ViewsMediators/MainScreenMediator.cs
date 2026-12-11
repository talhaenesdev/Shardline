using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.BaseModule.ViewsMediators.Mediator;
using FlowIoC.ScreenModule.Enums;
using FlowIoC.ScreenModule.Extensions;
using FlowIoC.ScreenModule.ViewsMediators.Screen;
using Modules.MainModule.MainScreenModule.Signals;

namespace Modules.MainModule.MainScreenModule.ViewsMediators
{
    public class MainScreenMediator : IMediator
    {
        [Inject]       private MainScreenView    _view    { get; set; }
        [InjectSignal] private MainScreenSignals _signals { get; set; }

        public virtual void OnRegister()
        {
            _view.PlayClicked += OnPlayClicked;
            _view.SoundClicked += OnSoundClicked;
            _view.VibrationClicked += OnVibrationClicked;
            _view.CameraClicked += OnCameraClicked;
            _view.CollectionClicked += OnCollectionClicked;
            _view.QualityClicked += OnQualityClicked;
            _view.LeaderboardClicked += OnLeaderboardClicked;
            _view.AchievementsClicked += OnAchievementsClicked;
            _view.PreviousZoneClicked += OnPreviousZoneClicked;
            _view.NextZoneClicked += OnNextZoneClicked;
            _view.ShowCompleted += OnScreenShown;
            _view.HideCompleted += OnScreenHidden;
        }

        public virtual void OnRemove()
        {
            _view.PlayClicked -= OnPlayClicked;
            _view.SoundClicked -= OnSoundClicked;
            _view.VibrationClicked -= OnVibrationClicked;
            _view.CameraClicked -= OnCameraClicked;
            _view.CollectionClicked -= OnCollectionClicked;
            _view.QualityClicked -= OnQualityClicked;
            _view.LeaderboardClicked -= OnLeaderboardClicked;
            _view.AchievementsClicked -= OnAchievementsClicked;
            _view.PreviousZoneClicked -= OnPreviousZoneClicked;
            _view.NextZoneClicked -= OnNextZoneClicked;
            _view.ShowCompleted -= OnScreenShown;
            _view.HideCompleted -= OnScreenHidden;
            OnScreenHidden(null);
        }

        private void OnScreenShown(IScreenBody screen)
        {
            _signals.Incoming.ShowMuted.AddListener(_view.ShowMuted);
            _signals.Incoming.ShowVibration.AddListener(_view.ShowVibration);
            _signals.Incoming.ShowCameraMotion.AddListener(_view.ShowCameraMotion);
            _signals.Incoming.ShowGraphicsQuality.AddListener(_view.ShowGraphicsQuality);
            _signals.Incoming.ShowStartZone.AddListener(_view.ShowStartZone);
        }

        private void OnScreenHidden(IScreenBody screen)
        {
            _signals.Incoming.ShowMuted.RemoveListener(_view.ShowMuted);
            _signals.Incoming.ShowVibration.RemoveListener(_view.ShowVibration);
            _signals.Incoming.ShowCameraMotion.RemoveListener(_view.ShowCameraMotion);
            _signals.Incoming.ShowGraphicsQuality.RemoveListener(_view.ShowGraphicsQuality);
            _signals.Incoming.ShowStartZone.RemoveListener(_view.ShowStartZone);
        }

        private void OnPlayClicked()
        {
            if (!_view.Data.HasState(ScreenState.AvailableToSendSignal))
                return;

            _view.Hide();
            _signals.Outgoing.PlayClicked.Dispatch();
        }

        private void OnSoundClicked()
        {
            if (_view.Data.HasState(ScreenState.AvailableToSendSignal))
                _signals.Outgoing.ToggleAudioClicked.Dispatch();
        }

        private void OnVibrationClicked()
        {
            if (_view.Data.HasState(ScreenState.AvailableToSendSignal))
                _signals.Outgoing.ToggleVibrationClicked.Dispatch();
        }

        private void OnCollectionClicked()
        {
            if (_view.Data.HasState(ScreenState.AvailableToSendSignal))
                _signals.Outgoing.CollectionClicked.Dispatch();
        }

        private void OnCameraClicked()
        {
            if (_view.Data.HasState(ScreenState.AvailableToSendSignal))
                _signals.Outgoing.ToggleCameraMotionClicked.Dispatch();
        }

        private void OnQualityClicked()
        {
            if (_view.Data.HasState(ScreenState.AvailableToSendSignal))
                _signals.Outgoing.CycleGraphicsQualityClicked.Dispatch();
        }
    
        private void OnLeaderboardClicked()
        {
            if (_view.Data.HasState(ScreenState.AvailableToSendSignal))
                _signals.Outgoing.LeaderboardClicked.Dispatch();
        }

        private void OnPreviousZoneClicked()
        {
            if (_view.Data.HasState(ScreenState.AvailableToSendSignal))
                _signals.Outgoing.PreviousZoneClicked.Dispatch();
        }

        private void OnNextZoneClicked()
        {
            if (_view.Data.HasState(ScreenState.AvailableToSendSignal))
                _signals.Outgoing.NextZoneClicked.Dispatch();
        }

        private void OnAchievementsClicked()
        {
            if (_view.Data.HasState(ScreenState.AvailableToSendSignal))
                _signals.Outgoing.AchievementsClicked.Dispatch();
        }
    }
}
