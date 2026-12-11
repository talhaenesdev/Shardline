using System.Collections.Generic;
using Modules.GameplayModule.Shared.Data.ValueObjects;
using UnityEngine;

namespace Modules.GameplayModule.Shared.Data.UnityObjects
{
    /// <summary>
    /// What the game keeps between runs, published for screens that show it while no run is going:
    /// the best distance, whether sound is muted, and the graphics quality. Written by Gameplay
    /// whenever one of them changes; read by anyone, never written by them.
    /// </summary>
    [CreateAssetMenu(fileName = "RD_GameplayRecord", menuName = "Shardline/Gameplay/RD_GameplayRecord")]
    public class RD_GameplayRecord : ScriptableObject
    {
        public float BestDistance;

        /// <summary>The zone a run starts in and the furthest one unlocked, counted from zero.</summary>
        public int StartZone;
        public int BestZone;
        public bool  IsMuted;
        public bool  IsVibrationOn;
        public bool  IsCameraMotionOn;

        /// <summary>Battery (0), Balanced (1) or Ultra (2).</summary>
        public int GraphicsQuality = 1;

        [Header("Collection")]
        public int Shards;
        public List<MissionRVO> Missions = new();

        /// <summary>Indexes into CD_BallSkins.</summary>
        public List<int> OwnedSkins = new();
        public int SelectedSkin;

        /// <summary>Lives the next run starts with, extra-life upgrades included.</summary>
        public int StartLives = 3;

        /// <summary>The shard upgrades, in Upgrade order.</summary>
        public List<UpgradeRVO> Upgrades = new();
    }
}
