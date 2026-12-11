using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.TrackModule.Models;
using Modules.TrackModule.Signals;

namespace Modules.TrackModule.Controllers
{
    /// <summary>The camera passed the end of a theme band: the next zone begins and is announced.</summary>
    internal class AnnounceZoneCommand : Command
    {
        [Inject]       private ITrackModel  _trackModel { get; set; }
        [InjectSignal] private TrackSignals _signals    { get; set; }

        public override void Execute()
        {
            int zone = _trackModel.ZoneAt(_trackModel.Distance);
            if (zone <= _trackModel.Zone)
                return;

            _trackModel.SetZone(zone);
            _signals.Outgoing.ZoneEntered.Dispatch(zone, _trackModel.ZoneName(zone));
        }
    }
}
