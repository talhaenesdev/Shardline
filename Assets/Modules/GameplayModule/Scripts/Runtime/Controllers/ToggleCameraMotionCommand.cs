using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.GameplayModule.Models;
using Modules.GameplayModule.Signals;

namespace Modules.GameplayModule.Controllers
{
    /// <summary>Turns the camera's banking, sway and shake off or back on.</summary>
    internal class ToggleCameraMotionCommand : Command
    {
        [Inject]       private IAudioFeedbackModel     _model           { get; set; }
        [InjectSignal] private GameplayInternalSignals _internalSignals { get; set; }
        [InjectSignal] private GameplaySignals         _signals         { get; set; }

        public override void Execute()
        {
            bool on = _model.ToggleCameraMotion();
            _internalSignals.ApplyCameraMotion.Dispatch(on);
            _signals.Outgoing.CameraMotionChanged.Dispatch(on);
        }
    }
}
