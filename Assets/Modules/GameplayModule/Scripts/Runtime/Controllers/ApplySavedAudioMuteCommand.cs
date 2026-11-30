using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.GameplayModule.Models;
using Modules.GameplayModule.Signals;

namespace Modules.GameplayModule.Controllers
{
    /// <summary>Hands the audio view the saved mute choice; a Mediator may not read the Model itself.</summary>
    internal class ApplySavedAudioMuteCommand : Command
    {
        [Inject]       private IAudioFeedbackModel     _model           { get; set; }
        [InjectSignal] private GameplayInternalSignals _internalSignals { get; set; }

        public override void Execute() => _internalSignals.ApplyAudioMute.Dispatch(_model.IsMuted);
    }
}
