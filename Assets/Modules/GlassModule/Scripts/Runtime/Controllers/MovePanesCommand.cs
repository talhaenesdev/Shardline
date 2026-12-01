using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.GlassModule.Data.ValueObjects;
using Modules.GlassModule.Models;
using UnityEngine;

namespace Modules.GlassModule.Controllers
{
    /// <summary>Sways and spins the moving panes for this frame, keeping each record where its glass stands.</summary>
    internal class MovePanesCommand : Command
    {
        [Inject] private IGlassModel _glassModel { get; set; }

        public override void Execute()
        {
            float time = Time.time;
            foreach (PaneVO pane in _glassModel.Panes)
            {
                if (!pane.IsMoving || pane.IsBroken || pane.Body == null)
                    continue;

                pane.Position = pane.Home + pane.SwayAxis * (Mathf.Sin(time * pane.SwaySpeed + pane.SwayPhase) * pane.SwayAmplitude);
                pane.Rotation = pane.HomeRotation * Quaternion.Euler(0f, 0f, time * pane.SpinSpeed);
                pane.Body.Place(pane.Position, pane.Rotation);
            }
        }
    }
}
