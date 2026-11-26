using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.BaseModule.ViewsMediators.Mediator;
using FlowIoC.ScreenModule.ViewsMediators.Screen;
using Modules.GameplayModule.GameplayScreenModule.Signals;

namespace Modules.GameplayModule.GameplayScreenModule.ViewsMediators
{
    public class GameplayScreenMediator : IMediator
    {
        [Inject]       private GameplayScreenView    _view    { get; set; }
        [InjectSignal] private GameplayScreenSignals _signals { get; set; }

        public void OnRegister()
        {
            _view.ShowCompleted += OnScreenShown;
            _view.HideCompleted += OnScreenHidden;
            _view.ToggleAudio += OnToggleAudio;
            _view.CycleGraphicsQuality += OnCycleGraphicsQuality;
        }

        public void OnRemove()
        {
            _view.ShowCompleted -= OnScreenShown;
            _view.HideCompleted -= OnScreenHidden;
            _view.ToggleAudio -= OnToggleAudio;
            _view.CycleGraphicsQuality -= OnCycleGraphicsQuality;
            _signals.Incoming.ShowBalls.RemoveListener(_view.ShowBalls);
            _signals.Incoming.ShowDistance.RemoveListener(_view.ShowDistance);
            _signals.Incoming.ShowCombo.RemoveListener(_view.ShowCombo);
            _signals.Incoming.ShowGraphicsQuality.RemoveListener(_view.ShowGraphicsQuality);
        }

        private void OnToggleAudio() => _signals.Outgoing.ToggleAudio.Dispatch();
        private void OnCycleGraphicsQuality() => _signals.Outgoing.CycleGraphicsQuality.Dispatch();

        private void OnScreenShown(IScreenBody screen)
        {
            _signals.Incoming.ShowBalls.AddListener(_view.ShowBalls);
            _signals.Incoming.ShowDistance.AddListener(_view.ShowDistance);
            _signals.Incoming.ShowCombo.AddListener(_view.ShowCombo);
            _signals.Incoming.ShowGraphicsQuality.AddListener(_view.ShowGraphicsQuality);
        }

        private void OnScreenHidden(IScreenBody screen)
        {
            _signals.Incoming.ShowBalls.RemoveListener(_view.ShowBalls);
            _signals.Incoming.ShowDistance.RemoveListener(_view.ShowDistance);
            _signals.Incoming.ShowCombo.RemoveListener(_view.ShowCombo);
            _signals.Incoming.ShowGraphicsQuality.RemoveListener(_view.ShowGraphicsQuality);
        }
    }
}
