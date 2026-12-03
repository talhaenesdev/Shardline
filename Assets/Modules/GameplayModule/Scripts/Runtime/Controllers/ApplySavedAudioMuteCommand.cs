using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.GameplayModule.Models;
using Modules.GameplayModule.Signals;

namespace Modules.GameplayModule.Controllers
{
    /// <summary>Hands the audio view the saved mute and vibration choices; a Mediator may not read the Model itself.</summary>
    internal class ApplySavedAudioMuteCommand : Command
    {
        [Inject]       private IAudioFeedbackModel     _model           { get; set; }
        [InjectSignal] private GameplayInternalSignals _internalSignals { get; set; }

        public override void Execute()
        {
            _internalSignals.ApplyAudioMute.Dispatch(_model.IsMuted);
            _internalSignals.ApplyVibration.Dispatch(_model.IsVibrationOn);
            _internalSignals.ApplyCameraMotion.Dispatch(_model.IsCameraMotionOn);
        }
    }
}
