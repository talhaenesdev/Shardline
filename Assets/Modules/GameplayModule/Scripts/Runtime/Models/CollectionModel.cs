using System.Collections.Generic;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.BaseModule.SharedData;
using Modules.GameplayModule.Constants;
using Modules.GameplayModule.Data.UnityObjects;
using Modules.GameplayModule.Data.ValueObjects;
using Modules.GameplayModule.Enums;
using UnityEngine;

namespace Modules.GameplayModule.Models
{
    internal class CollectionModel : ICollectionModel
    {
        [Inject] private ISharedDataModel _sharedData { get; set; }

        private readonly List<MissionVO> _missions = new();

        private SD_ShardlineProgress Progress => _sharedData.GetScriptable<SD_ShardlineProgress>();

        public int Shards => Progress.Shards;
        public IReadOnlyList<MissionVO> Missions => _missions;
        public IReadOnlyCollection<int> OwnedSkins => Progress.OwnedSkins;
        public int SelectedSkin => Progress.SelectedSkin;

        public bool EnsureMissionsFor(string day)
        {
            SD_ShardlineProgress progress = Progress;
            bool rolled = false;
            if (progress.MissionDay != day || progress.Missions.Count != CollectionConstants.MissionsPerDay)
            {
                Roll(progress, day);
                rolled = true;
            }

            // One record per mission, holding its saved state; rebuilt whenever the save list may have changed.
            _missions.Clear();
            foreach (MissionSVO save in progress.Missions)
                _missions.Add(Describe(save));
            return rolled;
        }

        public List<MissionVO> Record(MissionType type, int amount)
        {
            var finished = new List<MissionVO>();
            foreach (MissionVO mission in _missions)
            {
                MissionSVO save = mission.Save;
                if (save.IsDone || save.Type != type)
                    continue;

                save.Progress = CollectionConstants.IsBestOfRun(type)
                    ? Mathf.Max(save.Progress, amount)
                    : save.Progress + amount;
                save.Progress = Mathf.Min(save.Progress, save.Target);
                if (save.Progress < save.Target)
                    continue;

                save.IsDone = true;
                finished.Add(mission);
            }
            return finished;
        }

        public void AddShards(int shards) => Progress.Shards += Mathf.Max(0, shards);

        public bool Owns(int skin) => skin == 0 || Progress.OwnedSkins.Contains(skin);

        public bool TrySpend(int shards)
        {
            if (shards < 0 || Progress.Shards < shards)
                return false;
            Progress.Shards -= shards;
            return true;
        }

        public void Own(int skin)
        {
            if (!Progress.OwnedSkins.Contains(skin))
                Progress.OwnedSkins.Add(skin);
        }

        public void Select(int skin) => Progress.SelectedSkin = skin;

        public int UpgradeLevel(Upgrade upgrade)
        {
            List<int> levels = Progress.UpgradeLevels;
            int index = (int) upgrade;
            return index < levels.Count ? levels[index] : 0;
        }

        public void RaiseUpgrade(Upgrade upgrade)
        {
            List<int> levels = Progress.UpgradeLevels;
            int index = (int) upgrade;
            while (levels.Count <= index)
                levels.Add(0);
            levels[index] = UnityEngine.Mathf.Min(levels[index] + 1, UpgradeConstants.Costs(upgrade).Length);
        }

        /// <summary>Three different kinds, chosen the same way all day long because the day seeds the pick.</summary>
        private static void Roll(SD_ShardlineProgress progress, string day)
        {
            var random = new System.Random(day.GetHashCode());
            var kinds = new List<MissionType>(CollectionConstants.Types);
            progress.Missions.Clear();
            progress.MissionDay = day;
            for (int i = 0; i < CollectionConstants.MissionsPerDay && kinds.Count > 0; i++)
            {
                int pick = random.Next(kinds.Count);
                MissionType type = kinds[pick];
                kinds.RemoveAt(pick);
                int[] targets = CollectionConstants.Targets(type);
                progress.Missions.Add(new MissionSVO { Type = type, Target = targets[random.Next(targets.Length)] });
            }
        }

        private static MissionVO Describe(MissionSVO save)
        {
            int[] targets = CollectionConstants.Targets(save.Type);
            int index = System.Array.IndexOf(targets, save.Target);
            int[] rewards = CollectionConstants.Rewards(save.Type);
            return new MissionVO
            {
                Save = save,
                Text = CollectionConstants.Text(save.Type, save.Target),
                Reward = rewards[Mathf.Clamp(index, 0, rewards.Length - 1)],
            };
        }
    }
}
