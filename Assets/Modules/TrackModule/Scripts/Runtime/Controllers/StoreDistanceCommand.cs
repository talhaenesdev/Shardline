using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.TrackModule.Models;

namespace Modules.TrackModule.Controllers
{
    internal class StoreDistanceCommand : Command
    {
        [Inject]      private ITrackModel _trackModel { get; set; }
        [SignalParam] private float       _distance   { get; set; }

        public override void Execute() => _trackModel.SetDistance(_distance);
    }
}
