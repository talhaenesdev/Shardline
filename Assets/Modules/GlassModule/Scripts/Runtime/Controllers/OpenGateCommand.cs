using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.GlassModule.Data.ValueObjects;
using Modules.GlassModule.Enums;
using Modules.GlassModule.Models;
using Modules.GlassModule.Signals;
using UnityEngine;

namespace Modules.GlassModule.Controllers
{
    /// <summary>A broken lock counts down its gate or boss: the last one lifts the gate or shatters the boss.</summary>
    internal class OpenGateCommand : Command
    {
        [Inject]       private IGlassModel          _glassModel      { get; set; }
        [InjectSignal] private GlassInternalSignals _internalSignals { get; set; }
        [SignalParam] private PaneHitVO   _hit        { get; set; }

        public override void Execute()
        {
            PaneVO glassLock = _glassModel.GetPane(_hit.PaneId);
            if (glassLock == null || glassLock.Kind != PaneKind.Lock)
                return;

            PaneVO gate = _glassModel.GetPane(glassLock.GateId);
            if (gate == null || gate.IsBroken || --gate.LocksLeft > 0)
                return;

            // A boss shatters where it stands; a gate lifts out of the way.
            if (gate.IsBoss)
                _internalSignals.ShatterPane.Dispatch(new PaneHitVO { PaneId = gate.Id, Point = gate.Position, Velocity = Vector3.forward * 6f });
            else
                gate.IsOpening = true;
        }
    }
}
