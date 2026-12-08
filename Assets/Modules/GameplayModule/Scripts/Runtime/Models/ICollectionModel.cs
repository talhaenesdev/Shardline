using System.Collections.Generic;
using Modules.GameplayModule.Data.ValueObjects;
using Modules.GameplayModule.Enums;

namespace Modules.GameplayModule.Models
{
    /// <summary>Shards, today's missions and the ball skins the player owns and wears.</summary>
    public interface ICollectionModel
    {
        int Shards { get; }
        IReadOnlyList<MissionVO> Missions { get; }
        IReadOnlyCollection<int> OwnedSkins { get; }
        int SelectedSkin { get; }

        /// <summary>Rolls fresh missions when the day is not the one they were rolled for; true if it did.</summary>
        bool EnsureMissionsFor(string day);

        /// <summary>Feeds one run's figure to every unfinished mission of that kind; hands back the ones it finished.</summary>
        List<MissionVO> Record(MissionType type, int amount);

        void AddShards(int shards);
        bool Owns(int skin);
        bool TrySpend(int shards);
        void Own(int skin);
        void Select(int skin);

        int UpgradeLevel(Upgrade upgrade);
        void RaiseUpgrade(Upgrade upgrade);
    }
}
