using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using FlowIoC.PoolModule.Services;
using Modules.GlassModule.Constants;
using Modules.GlassModule.Data.ValueObjects;
using Modules.GlassModule.Entities;
using Modules.GlassModule.Models;
using Modules.GlassModule.Signals;
using UnityEngine;

namespace Modules.GlassModule.Controllers
{
    /// <summary>Scatters a few pooled panes across the width of a stretch of open track.</summary>
    internal class SpawnPanesCommand : Command
    {
        [Inject]       private IPoolService         _poolService     { get; set; }
        [Inject]       private IGlassModel          _glassModel      { get; set; }
        [InjectSignal] private GlassInternalSignals _internalSignals { get; set; }
        [SignalParam(0)] private float              _startZ          { get; set; }
        [SignalParam(1)] private float              _length          { get; set; }

        public override void Execute()
        {
            float from = Mathf.Max(_startZ, GlassConstants.ClearStart);
            float to = _startZ + _length;
            if (from >= to)
                return;

            int count = Random.Range(GlassConstants.MinPanesPerSegment, GlassConstants.MaxPanesPerSegment);
            float slice = (to - from) / count;

            for (int i = 0; i < count; i++)
            {
                GlassPane body = _poolService.Get<GlassPane>(GlassConstants.PanePoolKey);
                if (body == null)
                {
                    FlowLogger.LogError("SpawnPanesCommand - the pool handed out no pane. Is glass.pane in Pool_Glass?");
                    return;
                }

                // One pane per slice of the stretch, so panes never stack on the same spot.
                Vector3 position = new(
                    Random.Range(-GlassConstants.SpreadHalfWidth, GlassConstants.SpreadHalfWidth),
                    Random.Range(GlassConstants.MinHeight, GlassConstants.MaxHeight),
                    from + slice * (i + Random.Range(0.2f, 0.8f)));
                Quaternion rotation = Quaternion.Euler(0f, Random.Range(-GlassConstants.MaxYaw, GlassConstants.MaxYaw), 0f);

                PaneVO pane = new() { Id = _glassModel.TakeId(), Position = position, Rotation = rotation, Body = body };
                body.Place(position, rotation);
                body.Arm(pane.Id, _internalSignals.PaneHit);
                _glassModel.AddPane(pane);
            }
        }
    }
}
