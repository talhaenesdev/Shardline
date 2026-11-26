using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.GameplayModule.Models;
using Modules.GameplayModule.Signals;

namespace Modules.GameplayModule.Controllers
{
    internal class ToggleAudioCommand : Command
    {
        [Inject] private IAudioFeedbackModel _model { get; set; }
        [InjectSignal] private GameplayInternalSignals _internalSignals { get; set; }
        [InjectSignal] private GameplaySignals _signals { get; set; }

        public override void Execute()
        {
            var muted = _model.ToggleMuted();
            _internalSignals.ApplyAudioMute.Dispatch(muted);
            _signals.Outgoing.AudioMuteChanged.Dispatch(muted);
        }
    }
}
