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
        }

        public void OnRemove()
        {
            _view.ShowCompleted -= OnScreenShown;
            _view.HideCompleted -= OnScreenHidden;
            _signals.Incoming.ShowBalls.RemoveListener(_view.ShowBalls);
        }

        private void OnScreenShown(IScreenBody screen) => _signals.Incoming.ShowBalls.AddListener(_view.ShowBalls);

        private void OnScreenHidden(IScreenBody screen) => _signals.Incoming.ShowBalls.RemoveListener(_view.ShowBalls);
    }
}
