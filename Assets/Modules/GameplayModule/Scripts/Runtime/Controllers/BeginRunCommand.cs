using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.GameplayModule.Constants;
using Modules.GameplayModule.Enums;
using Modules.GameplayModule.Models;
using Modules.GameplayModule.Signals;

namespace Modules.GameplayModule.Controllers
{
    internal class BeginRunCommand : Command
    {
        [Inject]       private IRunModel        _runModel        { get; set; }
        [Inject]       private ICollectionModel _collectionModel { get; set; }
        [InjectSignal] private GameplaySignals _signals  { get; set; }

        public override void Execute()
        {
            // Bought upgrades shape every run from its start.
            int balls = RunConstants.StartBalls + _collectionModel.UpgradeLevel(Upgrade.StartBalls) * UpgradeConstants.BallsPerLevel;
            int lives = RunModel.MaxLives + _collectionModel.UpgradeLevel(Upgrade.ExtraLife);
            // The world rewinds to zero first; the next frame carries the camera on from the chosen zone.
            float start = _runModel.StartZone * RunConstants.ZoneLength;
            _runModel.Begin(balls, RunConstants.BallsPerShot, RunConstants.StartSpeed, lives, start);
            _signals.Outgoing.BallsChanged.Dispatch(_runModel.Balls);
            _signals.Outgoing.DistanceChanged.Dispatch(0f);
        }
    }
}
