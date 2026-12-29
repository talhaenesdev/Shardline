using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.BaseModule.ViewsMediators.Mediator;
using FlowIoC.ScreenModule.ViewsMediators.Screen;
using FlowIoC.ScreenModule.Enums;
using Modules.GameplayModule.GameplayScreenModule.Signals;

namespace Modules.GameplayModule.GameplayScreenModule.ViewsMediators
{
    public class GameplayScreenMediator : IMediator
    {
        private enum ExitAction { None, Retry, Menu, Quit }
        [Inject]       private GameplayScreenView    _view    { get; set; }
        [InjectSignal] private GameplayScreenSignals _signals { get; set; }
        private ExitAction _exitAction;

        public void OnRegister()
        {
            _view.ShowCompleted += OnScreenShown;
            _view.HideCompleted += OnScreenHidden;
        }

        public void OnRemove()
        {
            _view.ShowCompleted -= OnScreenShown;
            _view.HideCompleted -= OnScreenHidden;
            _signals.Incoming.ShowBalls.RemoveListener(_view.ShowBalls);
            _signals.Incoming.ShowDistance.RemoveListener(_view.ShowDistance);
            _signals.Incoming.ShowCombo.RemoveListener(_view.ShowCombo);
            _signals.Incoming.ShowGraphicsQuality.RemoveListener(_view.ShowGraphicsQuality);
            _signals.Incoming.ShowMuted.RemoveListener(_view.ShowMuted);
            _signals.Incoming.ShowRunResult.RemoveListener(_view.ShowRunResult);
            _signals.Incoming.ShowPaused.RemoveListener(_view.ShowPaused);
            _signals.Incoming.ShowLives.RemoveListener(_view.ShowLives);
            _signals.Incoming.ShowPowerUp.RemoveListener(_view.ShowPowerUp);
            _signals.Incoming.ShowCheckpoint.RemoveListener(_view.ShowCheckpoint);
            _signals.Incoming.ShowBossDefeated.RemoveListener(_view.ShowBossDefeated);
            _signals.Incoming.ShowNearMiss.RemoveListener(_view.ShowNearMiss);
        }

        private void OnToggleAudio()
        {
            if (_view.Data.State == ScreenState.AvailableToSendSignal)
                _signals.Outgoing.ToggleAudio.Dispatch();
        }

        private void OnCycleGraphicsQuality()
        {
            if (_view.Data.State == ScreenState.AvailableToSendSignal)
                _signals.Outgoing.CycleGraphicsQuality.Dispatch();
        }

        private void OnRetry() => RequestExit(ExitAction.Retry);
        private void OnRestart() => RequestExit(ExitAction.Retry);
        private void OnQuit() => RequestExit(ExitAction.Quit);

        private void OnPause()
        {
            if (_view.Data.State == ScreenState.AvailableToSendSignal)
                _signals.Outgoing.Pause.Dispatch();
        }

        private void OnResume()
        {
            if (_view.Data.State == ScreenState.AvailableToSendSignal)
                _signals.Outgoing.Resume.Dispatch();
        }
        private void OnMenu() => RequestExit(ExitAction.Menu);

        private void RequestExit(ExitAction action)
        {
            if (_view.Data.State != ScreenState.AvailableToSendSignal)
                return;
            _exitAction = action;
            _view.Hide();
        }

        private void OnScreenShown(IScreenBody screen)
        {
            _signals.Incoming.ShowBalls.AddListener(_view.ShowBalls);
            _signals.Incoming.ShowDistance.AddListener(_view.ShowDistance);
            _signals.Incoming.ShowCombo.AddListener(_view.ShowCombo);
            _signals.Incoming.ShowGraphicsQuality.AddListener(_view.ShowGraphicsQuality);
            _signals.Incoming.ShowMuted.AddListener(_view.ShowMuted);
            _signals.Incoming.ShowRunResult.AddListener(_view.ShowRunResult);
            _view.ToggleAudio += OnToggleAudio;
            _view.CycleGraphicsQuality += OnCycleGraphicsQuality;
            _view.Retry += OnRetry;
            _view.Menu += OnMenu;
            _view.Pause += OnPause;
            _view.Resume += OnResume;
            _view.Restart += OnRestart;
            _view.Quit += OnQuit;
            _signals.Incoming.ShowPaused.AddListener(_view.ShowPaused);
            _signals.Incoming.ShowLives.AddListener(_view.ShowLives);
            _signals.Incoming.ShowPowerUp.AddListener(_view.ShowPowerUp);
            _signals.Incoming.ShowCheckpoint.AddListener(_view.ShowCheckpoint);
            _signals.Incoming.ShowBossDefeated.AddListener(_view.ShowBossDefeated);
            _signals.Incoming.ShowNearMiss.AddListener(_view.ShowNearMiss);
        }

        private void OnScreenHidden(IScreenBody screen)
        {
            _signals.Incoming.ShowBalls.RemoveListener(_view.ShowBalls);
            _signals.Incoming.ShowDistance.RemoveListener(_view.ShowDistance);
            _signals.Incoming.ShowCombo.RemoveListener(_view.ShowCombo);
            _signals.Incoming.ShowGraphicsQuality.RemoveListener(_view.ShowGraphicsQuality);
            _signals.Incoming.ShowMuted.RemoveListener(_view.ShowMuted);
            _signals.Incoming.ShowRunResult.RemoveListener(_view.ShowRunResult);
            _view.ToggleAudio -= OnToggleAudio;
            _view.CycleGraphicsQuality -= OnCycleGraphicsQuality;
            _view.Retry -= OnRetry;
            _view.Menu -= OnMenu;
            _view.Pause -= OnPause;
            _view.Resume -= OnResume;
            _view.Restart -= OnRestart;
            _view.Quit -= OnQuit;
            _signals.Incoming.ShowPaused.RemoveListener(_view.ShowPaused);
            _signals.Incoming.ShowLives.RemoveListener(_view.ShowLives);
            _signals.Incoming.ShowPowerUp.RemoveListener(_view.ShowPowerUp);
            _signals.Incoming.ShowCheckpoint.RemoveListener(_view.ShowCheckpoint);
            _signals.Incoming.ShowBossDefeated.RemoveListener(_view.ShowBossDefeated);
            _signals.Incoming.ShowNearMiss.RemoveListener(_view.ShowNearMiss);

            ExitAction action = _exitAction;
            _exitAction = ExitAction.None;
            if (action == ExitAction.Retry)
                _signals.Outgoing.Retry.Dispatch();
            else if (action == ExitAction.Menu)
                _signals.Outgoing.Menu.Dispatch();
            else if (action == ExitAction.Quit)
                _signals.Outgoing.QuitToMenu.Dispatch();
        }
    }
}
