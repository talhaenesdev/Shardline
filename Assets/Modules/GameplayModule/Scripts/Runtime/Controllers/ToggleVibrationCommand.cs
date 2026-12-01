using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.GameplayModule.Models;
using Modules.GameplayModule.Signals;

namespace Modules.GameplayModule.Controllers
{
    internal class ToggleVibrationCommand : Command
    {
        [Inject]       private IAudioFeedbackModel     _model           { get; set; }
        [InjectSignal] private GameplayInternalSignals _internalSignals { get; set; }
        [InjectSignal] private GameplaySignals         _signals         { get; set; }

        public override void Execute()
        {
            bool on = _model.ToggleVibration();
            _internalSignals.ApplyVibration.Dispatch(on);
            _signals.Outgoing.VibrationChanged.Dispatch(on);
        }
    }
}
