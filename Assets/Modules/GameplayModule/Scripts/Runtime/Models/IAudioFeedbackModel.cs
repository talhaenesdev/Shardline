namespace Modules.GameplayModule.Models
{
    internal interface IAudioFeedbackModel
    {
        bool IsMuted { get; }
        bool IsVibrationOn { get; }
        bool ToggleVibration();
        bool ToggleMuted();
    }
}
