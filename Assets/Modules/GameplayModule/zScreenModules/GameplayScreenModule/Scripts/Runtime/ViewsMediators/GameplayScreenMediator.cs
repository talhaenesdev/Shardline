using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.BaseModule.ViewsMediators.Mediator;
using FlowIoC.ScreenModule.ViewsMediators.Screen;
using FlowIoC.ScreenModule.Enums;
using Modules.GameplayModule.GameplayScreenModule.Signals;

namespace Modules.GameplayModule.GameplayScreenModule.ViewsMediators
{
    public class GameplayScreenMediator : IMediator
    {
        private enum ExitAction { None, Retry, Menu }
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

            ExitAction action = _exitAction;
            _exitAction = ExitAction.None;
            if (action == ExitAction.Retry)
                _signals.Outgoing.Retry.Dispatch();
            else if (action == ExitAction.Menu)
                _signals.Outgoing.Menu.Dispatch();
        }
    }
}
