using System.Collections.Generic;
using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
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
    /// Every frame: glass the camera has reached is passed. An unbroken blocking pane it reaches
    /// shatters against the camera and is announced as a crash; side panes and crystals are just
    /// left behind.
    /// </summary>
    internal class CrashIntoPanesCommand : Command
    {
        [Inject]       private IPoolService  _poolService { get; set; }
        [Inject]       private IGlassModel   _glassModel  { get; set; }
        [InjectSignal] private GlassSignals  _signals     { get; set; }
        [SignalParam]  private float         _cameraZ     { get; set; }

        public override void Execute()
        {
            // Collected first and broken after: breaking changes the records being walked.
            List<PaneVO> crashed = null;
            foreach (PaneVO pane in _glassModel.Panes)
            {
                if (pane.IsPassed || pane.Position.z > _cameraZ + GlassConstants.CrashDistance)
                    continue;

                pane.IsPassed = true;
                if (pane.Kind == PaneKind.Blocking && !pane.IsBroken)
                    (crashed ??= new List<PaneVO>()).Add(pane);
            }

            if (crashed == null)
                return;

            foreach (PaneVO pane in crashed)
            {
                GlassShards shards = _poolService.Get<GlassShards>(GlassConstants.ShardsPoolKey);
                if (shards != null)
                {
                    shards.transform.SetPositionAndRotation(pane.Position, pane.Rotation);
                    // The pane bursts forward, past the camera, as if the camera smashed through it.
                    shards.Shatter(pane.Position - Vector3.forward * 0.4f, Vector3.forward * 14f);
                }

                _glassModel.BreakPane(pane.Id);
                pane.Body?.Dismiss();
                pane.Body = null;
                _signals.Outgoing.PaneCrashed.Dispatch();
            }
        }
    }
}
