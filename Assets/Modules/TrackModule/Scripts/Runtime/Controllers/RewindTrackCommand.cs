using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.TrackModule.Data.ValueObjects;
using Modules.TrackModule.Models;
using Modules.TrackModule.Signals;

namespace Modules.TrackModule.Controllers
{
    /// <summary>
    /// The camera went back: a new run began. Every segment goes back to the pool, the track starts
    /// again from zero and the clearing is announced.
    /// </summary>
    internal class RewindTrackCommand : Command
    {
        [Inject]       private ITrackModel  _trackModel { get; set; }
        [InjectSignal] private TrackSignals _signals    { get; set; }
        [SignalParam]  private float        _distance   { get; set; }

        public override void Execute()
        {
            if (_distance >= _trackModel.Distance)
                return;

            foreach (SegmentVO segment in _trackModel.Reset())
                segment.Body.Dismiss();

            _signals.Outgoing.TrackReset.Dispatch();
        }
    }
}
