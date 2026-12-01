using UnityEngine;

namespace Modules.GameplayModule.Data.UnityObjects
{
    /// <summary>
    /// The ids Play Console gave Shardline's leaderboard and achievements. An empty id is skipped, so
    /// the game runs the same before Play Games Services is set up.
    /// </summary>
    [CreateAssetMenu(fileName = "CD_PlayGamesIds", menuName = "Shardline/Gameplay/CD_PlayGamesIds")]
    public sealed class CD_PlayGamesIds : ScriptableObject
    {
        [Header("Leaderboard")]
        public string LongestRun;

        [Header("Achievements")]
        public string Reach100m;
        public string Reach500m;
        public string Reach1000m;
        public string Combo20;
        public string Panes1000;
        public string Crystals50;
        public string Runs100;
    }
}
