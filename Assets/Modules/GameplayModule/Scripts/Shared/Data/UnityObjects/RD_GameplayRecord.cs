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
        public bool  IsMuted;
        public bool  IsVibrationOn;
        public bool  IsCameraMotionOn;

        /// <summary>Battery (0), Balanced (1) or Ultra (2).</summary>
        public int GraphicsQuality = 1;
    }
}
