using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.GameplayModule.Constants;
using Modules.GameplayModule.Models;
using Modules.GameplayModule.Signals;

namespace Modules.GameplayModule.Controllers
{
    /// <summary>Every tenth pane in a combo earns a slow-motion moment.</summary>
    internal class JudgeComboMomentCommand : Command
    {
        [Inject]       private IRunModel               _runModel        { get; set; }
        [InjectSignal] private GameplayInternalSignals _internalSignals { get; set; }

        public override void Execute()
        {
            if (_runModel.IsRunning && _runModel.Combo > 0 && _runModel.Combo % RunConstants.MomentCombo == 0)
                _internalSignals.StartMoment.Dispatch();
        }
    }
}
