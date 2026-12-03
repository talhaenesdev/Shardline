using UnityEngine;

namespace Modules.GameplayModule.Data.UnityObjects
{
    /// <summary>
    /// What the player keeps between sessions: filed on LocalSaveServiceRoot, read back before any
    /// module starts and written whenever a run ends or a setting changes. The values here are what
    /// a new player starts with.
    /// </summary>
    [CreateAssetMenu(fileName = "SD_ShardlineProgress", menuName = "Shardline/Gameplay/SD_ShardlineProgress")]
    public sealed class SD_ShardlineProgress : ScriptableObject
    {
        [Header("Settings")]
        public bool IsMuted;
        /// <summary>Off until the player turns it on.</summary>
        public bool IsVibrationOn;

        /// <summary>Banking, sway and impact shake turned off. False keeps them, so older saves stay as they were.</summary>
        public bool IsCameraMotionOff;
        [Range(0, 2)] public int GraphicsQuality = 1;

        [Header("Records")]
        public float BestDistance;
        public int   BestCombo;

        [Header("Totals")]
        public int   TotalRuns;
        public float TotalDistance;
        public int   TotalPanes;
        public int   TotalCrystals;
        public int   TotalCrashes;
    }
}
