namespace Modules.GameplayModule.Models
{
    internal interface IAudioFeedbackModel
    {
        bool IsMuted { get; }
        bool ToggleMuted();
    }
}
