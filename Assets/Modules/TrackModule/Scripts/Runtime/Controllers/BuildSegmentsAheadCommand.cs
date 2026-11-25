using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using FlowIoC.PoolModule.Services;
using Modules.TrackModule.Constants;
using Modules.TrackModule.Data.ValueObjects;
using Modules.TrackModule.Entities;
using Modules.TrackModule.Models;
using Modules.TrackModule.Signals;
using UnityEngine;

namespace Modules.TrackModule.Controllers
{
    /// <summary>Keeps the track built as far ahead as the camera can see, one pooled segment at a time.</summary>
    internal class BuildSegmentsAheadCommand : Command
    {
        [Inject]       private IPoolService _poolService { get; set; }
        [Inject]       private ITrackModel  _trackModel  { get; set; }
        [InjectSignal] private TrackSignals _signals     { get; set; }

        public override void Execute()
        {
            while (_trackModel.NextStartZ < _trackModel.Distance + TrackConstants.BuildAhead)
            {
                string key = TrackConstants.SegmentPoolKeys[Random.Range(0, TrackConstants.SegmentPoolKeys.Length)];
                TrackSegment body = _poolService.Get<TrackSegment>(key);
                if (body == null)
                {
                    FlowLogger.LogError($"BuildSegmentsAheadCommand - the pool handed out no segment for {key}. Is Pool_Track registered on TrackSystemRoot?");
                    return;
                }

                SegmentVO segment = new() { Index = _trackModel.NextIndex, StartZ = _trackModel.NextStartZ, Body = body };
                body.Place(segment.StartZ);

                TrackThemeCVO theme = _trackModel.ThemeForSegment(segment.Index);
                if (theme != null)
                    body.Wear(theme);

                _trackModel.AddSegment(segment, TrackConstants.SegmentLength);
                _signals.Outgoing.SegmentSpawned.Dispatch(segment.StartZ, TrackConstants.SegmentLength);
            }
        }
    }
}
