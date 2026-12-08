using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.GameplayModule.Constants;
using Modules.GameplayModule.Enums;
using Modules.GameplayModule.Models;
using Modules.GameplayModule.Signals;
using UnityEngine;

namespace Modules.GameplayModule.Controllers
{
    /// <summary>
    /// Switches on the power a crystal carried, replacing whatever was on before. Slow motion slows
    /// the world here; a shield waits for the next crash. Nothing is switched on outside a run.
    /// </summary>
    internal class ActivatePowerUpCommand : Command
    {
        [Inject]       private IRunModel        _runModel        { get; set; }
        [Inject]       private ICollectionModel _collectionModel { get; set; }
        [InjectSignal] private GameplaySignals _signals  { get; set; }
        [SignalParam]  private int             _power    { get; set; }

        public override void Execute()
        {
            if (!_runModel.IsRunning)
            {
                Retain();
                Stop();
                return;
            }

            var power = (PowerUp) _power;
            float seconds = power switch
            {
                PowerUp.TripleShot => RunConstants.TripleShotSeconds,
                PowerUp.SlowMotion => RunConstants.SlowMotionSeconds,
                _                  => 0f,
            };

            seconds *= 1f + _collectionModel.UpgradeLevel(Upgrade.PowerTime) * UpgradeConstants.PowerTimePerLevel;
            _runModel.ActivatePower(power, seconds);
            if (!_runModel.IsPaused)
                Time.timeScale = _runModel.BaseTimeScale;
            _signals.Outgoing.PowerUpChanged.Dispatch(_power, seconds);
        }
    }
}
