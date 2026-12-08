using System.Collections.Generic;
using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.GlassModule.Constants;
using Modules.GlassModule.Data.ValueObjects;
using Modules.GlassModule.Enums;
using Modules.GlassModule.Models;
using Modules.GlassModule.Signals;
using UnityEngine;

namespace Modules.GlassModule.Controllers
{
    /// <summary>
    /// Explosive glass that just broke takes the glass around it along: every unbroken pane within
    /// reach shatters, and an explosive one among them carries the chain on. Steel, the boss and
    /// laser gates stand through it.
    /// </summary>
    internal class ExplodePaneCommand : Command
    {
        [Inject]       private IGlassModel          _glassModel      { get; set; }
        [InjectSignal] private GlassSignals         _signals         { get; set; }
        [InjectSignal] private GlassInternalSignals _internalSignals { get; set; }
        [SignalParam]  private PaneHitVO            _hit             { get; set; }

        public override void Execute()
        {
            PaneVO source = _glassModel.GetPane(_hit.PaneId);
            if (source == null || source.Kind != PaneKind.Explosive)
                return;

            _signals.Outgoing.PaneExploded.Dispatch();

            // Collected first and shattered after: each shatter may set off another explosion.
            float reach = GlassConstants.ExplosionRadius * GlassConstants.ExplosionRadius;
            List<PaneVO> caught = new();
            foreach (PaneVO pane in _glassModel.Panes)
            {
                if (pane.IsBroken || pane.Body == null || pane.IsMetal || pane.IsBoss || pane.Kind == PaneKind.Laser)
                    continue;
                if ((pane.Position - source.Position).sqrMagnitude <= reach)
                    caught.Add(pane);
            }

            foreach (PaneVO pane in caught)
            {
                if (pane.IsBroken)
                    continue;

                Vector3 away = (pane.Position - source.Position).normalized;
                _internalSignals.ShatterPane.Dispatch(new PaneHitVO { PaneId = pane.Id, Point = pane.Position, Velocity = away * 9f + Vector3.forward * 3f });
            }
        }
    }
}
