using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.TrackModule.Data.ValueObjects;
using Modules.TrackModule.Models;
using Modules.TrackModule.Signals;

namespace Modules.TrackModule.Controllers
{
    internal class DrawAirCommand : Command
    {
        [Inject]       private ITrackModel          _trackModel      { get; set; }
        [InjectSignal] private TrackInternalSignals _internalSignals { get; set; }

        public override void Execute()
        {
            TrackThemeCVO air = _trackModel.ThemeAt(_trackModel.Distance);
            if (air != null)
                _internalSignals.DrawAir.Dispatch(air);
        }
    }
}
