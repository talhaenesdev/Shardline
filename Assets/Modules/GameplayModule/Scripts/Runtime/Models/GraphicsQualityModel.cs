using UnityEngine;

namespace Modules.GameplayModule.Models
{
    internal class GraphicsQualityModel : IGraphicsQualityModel
    {
        private const string QualityKey = "Shardline.GraphicsQuality";

        public int Level { get; private set; } = Mathf.Clamp(PlayerPrefs.GetInt(QualityKey, 1), 0, 2);

        public void Cycle()
        {
            Level = (Level + 1) % 3;
            PlayerPrefs.SetInt(QualityKey, Level);
            PlayerPrefs.Save();
        }
    }
}
