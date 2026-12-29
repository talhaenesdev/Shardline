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
    /// left behind. Slipping past standing glass by a hair, with no crash beside it, is a near miss.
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
            bool burned = false, near = false;
            foreach (PaneVO pane in _glassModel.Panes)
            {
                if (pane.IsPassed || pane.Position.z > _cameraZ + GlassConstants.CrashDistance)
                    continue;

                pane.IsPassed = true;
                if (pane.Kind == PaneKind.Laser)
                {
                    // A lit beam burns: a crash, but the gate stays where it is.
                    if (pane.IsLit)
                    {
                        burned = true;
                        _signals.Outgoing.PaneCrashed.Dispatch();
                    }
                    else
                    {
                        near = true;
                    }
                    continue;
                }

                // Only glass actually in the way counts: the camera can fly through a ring's hole or past
                // the edge of a pane that slid aside.
                Vector3 camera = new(0f, GlassConstants.CameraHeight, pane.Position.z);
                if (pane.Kind != PaneKind.Blocking || pane.IsBroken || pane.Body == null)
                    continue;

                if (pane.Body.Covers(camera, GlassConstants.CrashInset))
                    (crashed ??= new List<PaneVO>()).Add(pane);
                else if (pane.Body.IsWithin(camera, GlassConstants.NearMissReach))
                    near = true;
            }

            if (crashed == null)
            {
                // Once a frame at most: the blades of one fan go by together and are one near miss.
                if (near && !burned)
                    _signals.Outgoing.NearMissed.Dispatch();
                return;
            }

            foreach (PaneVO pane in crashed)
            {
                GlassShards shards = _poolService.Get<GlassShards>(pane.ShardsPoolKey ?? GlassConstants.ShardsPoolKey);
                if (shards != null)
                {
                    shards.transform.SetPositionAndRotation(pane.Position, pane.Rotation);
                    // The pane bursts forward, past the camera, as if the camera smashed through it.
                    shards.Tint(pane.Tint);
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
