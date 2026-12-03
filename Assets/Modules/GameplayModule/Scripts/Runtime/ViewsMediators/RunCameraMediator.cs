using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.BaseModule.ViewsMediators.Mediator;
using Modules.GameplayModule.Signals;

namespace Modules.GameplayModule.ViewsMediators
{
    public class RunCameraMediator : IMediator
    {
        [Inject]       private RunCameraView           _view            { get; set; }
        [InjectSignal] private GameplayInternalSignals _internalSignals { get; set; }

        public void OnRegister()
        {
            _internalSignals.DrawCamera.AddListener(_view.PlaceAt);
            _internalSignals.ImpactFeedback.AddListener(_view.PlayImpact);
            _internalSignals.ApplyCameraMotion.AddListener(_view.SetMotion);
        }

        public void OnRemove()
        {
            _internalSignals.DrawCamera.RemoveListener(_view.PlaceAt);
            _internalSignals.ImpactFeedback.RemoveListener(_view.PlayImpact);
            _internalSignals.ApplyCameraMotion.RemoveListener(_view.SetMotion);
        }
    }
}
