using UnityEngine;

namespace Modules.GameplayModule.Models
{
    internal class AudioFeedbackModel : IAudioFeedbackModel
    {
        private const string MuteKey = "Shardline.AudioMuted";

        public bool IsMuted { get; private set; } = PlayerPrefs.GetInt(MuteKey, 0) == 1;

        public bool ToggleMuted()
        {
            IsMuted = !IsMuted;
            PlayerPrefs.SetInt(MuteKey, IsMuted ? 1 : 0);
            PlayerPrefs.Save();
            return IsMuted;
        }
    }
}
