using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.BaseModule.ViewsMediators.Mediator;
using Modules.TrackModule.Signals;

namespace Modules.TrackModule.ViewsMediators
{
    public class AirMediator : IMediator
    {
        [Inject]       private AirView              _view            { get; set; }
        [InjectSignal] private TrackInternalSignals _internalSignals { get; set; }

        public void OnRegister() => _internalSignals.DrawAir.AddListener(_view.Draw);

        public void OnRemove() => _internalSignals.DrawAir.RemoveListener(_view.Draw);
    }
}
