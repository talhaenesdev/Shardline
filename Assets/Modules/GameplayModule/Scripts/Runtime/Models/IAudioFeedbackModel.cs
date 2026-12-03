namespace Modules.GameplayModule.Models
{
    internal interface IAudioFeedbackModel
    {
        bool IsMuted { get; }
        bool IsVibrationOn { get; }
        bool ToggleVibration();

        /// <summary>Whether the camera banks, sways and shakes.</summary>
        bool IsCameraMotionOn { get; }
        bool ToggleCameraMotion();
        bool ToggleMuted();
    }
}
