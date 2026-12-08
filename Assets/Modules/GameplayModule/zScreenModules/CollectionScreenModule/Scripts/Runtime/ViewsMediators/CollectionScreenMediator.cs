using Modules.GameplayModule.CollectionScreenModule.Signals;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.BaseModule.ViewsMediators.Mediator;
using FlowIoC.ScreenModule.Enums;
using FlowIoC.ScreenModule.ViewsMediators.Screen;

namespace Modules.GameplayModule.CollectionScreenModule.ViewsMediators
{
    public class CollectionScreenMediator : IMediator
    {
        [Inject]       private CollectionScreenView    _view    { get; set; }
        [InjectSignal] private CollectionScreenSignals _signals { get; set; }

        public virtual void OnRegister()
        {
            _view.ShowCompleted += OnScreenShown;
            _view.HideCompleted += OnScreenHidden;
        }

        public virtual void OnRemove()
        {
            _view.ShowCompleted -= OnScreenShown;
            _view.HideCompleted -= OnScreenHidden;
        }

        private void OnScreenShown(IScreenBody screen)
        {
            _view.Close += OnClose;
            _view.SkinClicked += OnSkinClicked;
            _view.UpgradeClicked += OnUpgradeClicked;
            _signals.Incoming.ShowCollection.AddListener(_view.ShowCollection);
        }

        private void OnScreenHidden(IScreenBody screen)
        {
            _view.Close -= OnClose;
            _view.SkinClicked -= OnSkinClicked;
            _view.UpgradeClicked -= OnUpgradeClicked;
            _signals.Incoming.ShowCollection.RemoveListener(_view.ShowCollection);
        }

        private void OnClose()
        {
            if (_view.Data.State == ScreenState.AvailableToSendSignal)
                _view.Hide();
        }

        private void OnUpgradeClicked(int upgrade)
        {
            if (_view.Data.State == ScreenState.AvailableToSendSignal)
                _signals.Outgoing.UpgradeClicked.Dispatch(upgrade);
        }

        private void OnSkinClicked(int skin)
        {
            if (_view.Data.State == ScreenState.AvailableToSendSignal)
                _signals.Outgoing.SkinClicked.Dispatch(skin);
        }
    }
}
