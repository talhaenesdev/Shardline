using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using FlowIoC.PoolModule.Services;
using Modules.GlassModule.Constants;
using Modules.GlassModule.Data.ValueObjects;
using Modules.GlassModule.Entities;
using Modules.GlassModule.Enums;
using Modules.GlassModule.Models;
using Modules.GlassModule.Signals;
using UnityEngine;

namespace Modules.GlassModule.Controllers
{
    /// <summary>
    /// Fills a stretch of track with glass: usually one blocking pane right in the camera's path,
    /// a few side panes off to either side, and now and then a crystal.
    /// </summary>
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

            int sides = Random.Range(GlassConstants.MinPanesPerSegment - 1, GlassConstants.MaxPanesPerSegment - 1);
            float slice = (to - from) / Mathf.Max(1, sides);
            for (int i = 0; i < sides; i++)
            {
                float side = Random.value < 0.5f ? -1f : 1f;
                Vector3 position = new(
                    side * Random.Range(GlassConstants.SideClearance, GlassConstants.SpreadHalfWidth),
                    Random.Range(GlassConstants.MinHeight, GlassConstants.MaxHeight),
                    from + slice * (i + Random.Range(0.2f, 0.8f)));
                if (!Place(GlassConstants.PanePoolKey, PaneKind.Side, position, Random.Range(-GlassConstants.MaxYaw, GlassConstants.MaxYaw)))
                    return;
            }

            if (Random.value < GlassConstants.BlockingChance)
            {
                Vector3 position = new(
                    Random.Range(-GlassConstants.BlockingHalfWidth, GlassConstants.BlockingHalfWidth),
                    GlassConstants.CameraHeight + Random.Range(-0.3f, 0.3f),
                    Mathf.Lerp(from, to, Random.Range(0.35f, 0.65f)));
                if (!Place(GlassConstants.PanePoolKey, PaneKind.Blocking, position, Random.Range(-8f, 8f)))
                    return;
            }

            if (Random.value < GlassConstants.CrystalChance)
            {
                Vector3 position = new(
                    Random.Range(-5f, 5f),
                    Random.Range(1.6f, 4.2f),
                    Mathf.Lerp(from, to, Random.Range(0.1f, 0.9f)));
                Place(GlassConstants.CrystalPoolKey, PaneKind.Crystal, position, 0f);
            }
        }

        private bool Place(string poolKey, PaneKind kind, Vector3 position, float yaw)
        {
            GlassPane body = _poolService.Get<GlassPane>(poolKey);
            if (body == null)
            {
                FlowLogger.LogError($"SpawnPanesCommand - the pool handed out nothing for {poolKey}. Is it in Pool_Glass?");
                return false;
            }

            Quaternion rotation = Quaternion.Euler(0f, yaw, 0f);
            PaneVO pane = new() { Id = _glassModel.TakeId(), Kind = kind, Position = position, Rotation = rotation, Body = body };
            body.Place(position, rotation);
            body.Arm(pane.Id, _internalSignals.PaneHit);
            _glassModel.AddPane(pane);
            return true;
        }
    }
}
