using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.BaseModule.ViewsMediators.Mediator;
using Modules.GameplayModule.Models;
using Modules.GameplayModule.Signals;

namespace Modules.GameplayModule.ViewsMediators
{
    internal class AudioFeedbackMediator : IMediator
    {
        [Inject] private AudioFeedbackView _view { get; set; }
        [Inject] private IAudioFeedbackModel _model { get; set; }
        [InjectSignal] private GameplayInternalSignals _signals { get; set; }

        public void OnRegister()
        {
            _signals.ShotAudio.AddListener(_view.PlayShot);
            _signals.GlassAudio.AddListener(_view.PlayGlassBreak);
            _signals.ApplyAudioMute.AddListener(_view.SetMuted);
            _view.SetMuted(_model.IsMuted);
        }

        public void OnRemove()
        {
            _signals.ShotAudio.RemoveListener(_view.PlayShot);
            _signals.GlassAudio.RemoveListener(_view.PlayGlassBreak);
            _signals.ApplyAudioMute.RemoveListener(_view.SetMuted);
        }
    }
}
