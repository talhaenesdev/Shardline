using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.BaseModule.SharedData;
using FlowIoC.ConsoleModule;
using Modules.GameplayModule.Constants;
using Modules.GameplayModule.Enums;
using Modules.GameplayModule.Models;
using Modules.GameplayModule.Shared.Data.UnityObjects;

namespace Modules.GameplayModule.Controllers
{
    /// <summary>Writes the best distance, mute and graphics quality into the shared RD_GameplayRecord.</summary>
    internal class PublishGameplayRecordCommand : Command
    {
        [Inject] private IRunModel             _runModel      { get; set; }
        [Inject] private IAudioFeedbackModel   _audioModel    { get; set; }
        [Inject] private IGraphicsQualityModel _qualityModel  { get; set; }
        [Inject] private ISharedDataModel      _sharedData    { get; set; }
        [Inject] private ICollectionModel      _collection    { get; set; }

        public override void Execute()
        {
            RD_GameplayRecord record = _sharedData.GetScriptable<RD_GameplayRecord>();
            if (record == null)
            {
                FlowLogger.LogError("PublishGameplayRecordCommand - no RD_GameplayRecord is filed as shared; file it on GameplaySystemRoot.");
                return;
            }

            record.BestDistance = _runModel.BestDistance;
            record.StartZone = _runModel.StartZone;
            record.BestZone = _runModel.BestZone;
            record.IsMuted = _audioModel.IsMuted;
            record.IsVibrationOn = _audioModel.IsVibrationOn;
            record.IsCameraMotionOn = _audioModel.IsCameraMotionOn;
            record.GraphicsQuality = _qualityModel.Level;

            record.Shards = _collection.Shards;
            record.SelectedSkin = _collection.SelectedSkin;
            record.OwnedSkins.Clear();
            record.OwnedSkins.AddRange(_collection.OwnedSkins);
            record.StartLives = RunModel.MaxLives + _collection.UpgradeLevel(Upgrade.ExtraLife);
            record.Upgrades.Clear();
            foreach (Upgrade upgrade in UpgradeConstants.All)
            {
                int level = _collection.UpgradeLevel(upgrade);
                int[] costs = UpgradeConstants.Costs(upgrade);
                record.Upgrades.Add(new Shared.Data.ValueObjects.UpgradeRVO
                {
                    Name = UpgradeConstants.Name(upgrade), Level = level, MaxLevel = costs.Length,
                    Cost = level < costs.Length ? costs[level] : 0, Gain = UpgradeConstants.Gain(upgrade, level),
                });
            }

            record.Missions.Clear();
            foreach (var mission in _collection.Missions)
                record.Missions.Add(new Shared.Data.ValueObjects.MissionRVO
                {
                    Text = mission.Text, Progress = mission.Save.Progress, Target = mission.Save.Target,
                    Reward = mission.Reward, IsDone = mission.Save.IsDone,
                });
        }
    }
}
