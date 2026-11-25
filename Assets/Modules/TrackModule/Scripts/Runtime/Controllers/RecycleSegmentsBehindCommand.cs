using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.TrackModule.Constants;
using Modules.TrackModule.Data.ValueObjects;
using Modules.TrackModule.Models;
using Modules.TrackModule.Signals;

namespace Modules.TrackModule.Controllers
{
    /// <summary>Sends segments the camera has left behind back to the pool and says where the track now begins.</summary>
    internal class RecycleSegmentsBehindCommand : Command
    {
        [Inject]       private ITrackModel  _trackModel { get; set; }
        [InjectSignal] private TrackSignals _signals    { get; set; }

        public override void Execute()
        {
            float cut = _trackModel.Distance - TrackConstants.KeepBehind;

            foreach (SegmentVO oldest in _trackModel.Segments)
            {
                if (oldest.StartZ + TrackConstants.SegmentLength > cut)
                    return;

                _trackModel.RemoveOldest();
                oldest.Body.Dismiss();
                _signals.Outgoing.SegmentRecycled.Dispatch(oldest.StartZ + TrackConstants.SegmentLength);
                break;
            }
        }
    }
}
