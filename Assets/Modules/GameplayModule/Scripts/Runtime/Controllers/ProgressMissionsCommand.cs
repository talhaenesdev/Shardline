using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.GameplayModule.Constants;
using Modules.GameplayModule.Data.ValueObjects;
using Modules.GameplayModule.Enums;
using Modules.GameplayModule.Models;
using UnityEngine;

namespace Modules.GameplayModule.Controllers
{
    /// <summary>
    /// A finished run counts towards today's missions and pays shards: one per ten panes, and each
    /// mission it completes pays its reward. A run that crossed midnight counts towards the new day.
    /// </summary>
    internal class ProgressMissionsCommand : Command
    {
        [Inject] private IRunModel        _runModel        { get; set; }
        [Inject] private ICollectionModel _collectionModel { get; set; }

        public override void Execute()
        {
            _collectionModel.EnsureMissionsFor(System.DateTime.Now.ToString("yyyy-MM-dd"));

            int earned = _runModel.PanesBroken / CollectionConstants.PanesPerShard;
            earned += Pay(MissionType.Panes, _runModel.PanesBroken);
            earned += Pay(MissionType.Distance, Mathf.FloorToInt(_runModel.RunDistance));
            earned += Pay(MissionType.Combo, _runModel.MaxCombo);
            earned += Pay(MissionType.Crystals, _runModel.CrystalsBroken);
            earned += Pay(MissionType.Bosses, _runModel.BossesDefeated);
            earned += Pay(MissionType.Runs, 1);
            _collectionModel.AddShards(earned);
        }

        private int Pay(MissionType type, int amount)
        {
            int reward = 0;
            foreach (MissionVO mission in _collectionModel.Record(type, amount))
                reward += mission.Reward;
            return reward;
        }
    }
}
