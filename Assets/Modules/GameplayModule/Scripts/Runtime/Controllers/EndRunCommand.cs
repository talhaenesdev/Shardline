using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.GameplayModule.Models;
using Modules.GameplayModule.Shared.Data.ValueObjects;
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
            // A slow motion still running would slow the result screen down with it.
            UnityEngine.Time.timeScale = 1f;
            _signals.Outgoing.PowerUpChanged.Dispatch(0, 0f);
            _runModel.IsTicking = false;
            _runModel.CompleteRun();
            _signals.Outgoing.RunEnded.Dispatch();
            _signals.Outgoing.RunResultReady.Dispatch(new RunResultVO
            {
                Distance = _runModel.RunDistance,
                BestDistance = _runModel.BestDistance,
                MaxCombo = _runModel.MaxCombo,
                PanesBroken = _runModel.PanesBroken,
                IsNewBest = _runModel.LastRunWasBest,
                Crashed = _runModel.EndedByCrash,
            });
        }
    }
}
