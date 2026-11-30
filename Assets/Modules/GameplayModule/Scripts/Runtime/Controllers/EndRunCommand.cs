using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.GameplayModule.Models;
using Modules.GameplayModule.Signals;

namespace Modules.GameplayModule.Controllers
{
    internal class EndRunCommand : Command
    {
        [Inject] private IRunModel _runModel { get; set; }
        [InjectSignal] private GameplaySignals _signals { get; set; }

        public override void Execute()
        {
            _runModel.End();
            _runModel.IsTicking = false;
            _runModel.CompleteRun();
            _signals.Outgoing.RunEnded.Dispatch();
            _signals.Outgoing.RunResultReady.Dispatch(
                _runModel.Distance,
                _runModel.BestDistance,
                _runModel.Combo,
                _runModel.LastRunWasBest);
        }
    }
}
