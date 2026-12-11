using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using FlowIoC.PoolModule.Services;
using Modules.TrackModule.Constants;
using Modules.TrackModule.Data.ValueObjects;
using Modules.TrackModule.Entities;
using Modules.TrackModule.Enums;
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

        private static readonly Color GlassDefault = new(0.15f, 2.3f, 3.6f);

        public override void Execute()
        {
            // A run that starts in a later zone jumps the camera ahead: nothing is built for the
            // stretch it skipped, the track picks up one segment behind it.
            float length = TrackConstants.SegmentLength;
            if (_trackModel.NextStartZ < _trackModel.Distance - length * 2f)
            {
                int index = Mathf.FloorToInt(_trackModel.Distance / length) - 1;
                _trackModel.SkipTo(index * length, index);
            }

            while (_trackModel.NextStartZ < _trackModel.Distance + TrackConstants.BuildAhead)
            {
                // Each segment wears the colours at its middle, so the track shades from one theme
                // into the next a segment at a time; the architecture changes with the colours.
                TrackThemeCVO theme = _trackModel.ThemeAt(_trackModel.NextStartZ + TrackConstants.SegmentLength * 0.5f);
                string[] keys = TrackConstants.DistrictPoolKeys(theme?.District ?? District.Skyline);
                string key = keys[Random.Range(0, keys.Length)];
                TrackSegment body = _poolService.Get<TrackSegment>(key);
                if (body == null)
                {
                    FlowLogger.LogError($"BuildSegmentsAheadCommand - the pool handed out no segment for {key}. Is Pool_Track registered on TrackSystemRoot?");
                    return;
                }

                SegmentVO segment = new() { Index = _trackModel.NextIndex, StartZ = _trackModel.NextStartZ, Body = body };
                body.Place(segment.StartZ);
                body.ApplyVisualQuality(_trackModel.VisualQuality);

                if (theme != null)
                    body.Wear(theme);

                _trackModel.AddSegment(segment, TrackConstants.SegmentLength);
                _signals.Outgoing.SegmentSpawned.Dispatch(segment.StartZ, TrackConstants.SegmentLength, theme?.Glass ?? GlassDefault);
            }
        }
    }
}
