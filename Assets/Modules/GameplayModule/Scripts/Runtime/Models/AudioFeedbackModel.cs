using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.BaseModule.SharedData;
using Modules.GameplayModule.Data.UnityObjects;

namespace Modules.GameplayModule.Models
{
    internal class AudioFeedbackModel : IAudioFeedbackModel
    {
        [Inject] private ISharedDataModel _sharedData { get; set; }

        private SD_ShardlineProgress Progress => _sharedData.GetScriptable<SD_ShardlineProgress>();

        public bool IsMuted => Progress.IsMuted;

        public bool ToggleMuted()
        {
            Progress.IsMuted = !Progress.IsMuted;
            return Progress.IsMuted;
        }

        public bool IsVibrationOn => Progress.IsVibrationOn;

        public bool ToggleVibration()
        {
            Progress.IsVibrationOn = !Progress.IsVibrationOn;
            return Progress.IsVibrationOn;
        }

        public bool IsCameraMotionOn => !Progress.IsCameraMotionOff;

        public bool ToggleCameraMotion()
        {
            Progress.IsCameraMotionOff = !Progress.IsCameraMotionOff;
            return !Progress.IsCameraMotionOff;
        }
    }
}
