using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.BaseModule.ViewsMediators.Mediator;
using Modules.GameplayModule.Models;
using Modules.GameplayModule.Signals;

namespace Modules.GameplayModule.ViewsMediators
{
    internal class AudioFeedbackMediator : IMediator
    {
        [Inject] private AudioFeedbackView _view { get; set; }
        [InjectSignal] private GameplayInternalSignals _signals { get; set; }

        public void OnRegister()
        {
            _signals.ShotAudio.AddListener(_view.PlayShot);
            _signals.GlassAudio.AddListener(_view.PlayGlassBreak);
            _signals.CrackAudio.AddListener(_view.PlayCrack);
            _signals.ClangAudio.AddListener(_view.PlayClang);
            _signals.ZoneMusic.AddListener(_view.PlayZone);
            _signals.DrawMusic.AddListener(_view.SetIntensity);
            _signals.MomentAudio.AddListener(_view.SetMoment);
            _signals.ApplyAudioMute.AddListener(_view.SetMuted);
            _signals.ApplyVibration.AddListener(_view.SetVibration);
        }

        public void OnRemove()
        {
            _signals.ShotAudio.RemoveListener(_view.PlayShot);
            _signals.GlassAudio.RemoveListener(_view.PlayGlassBreak);
            _signals.CrackAudio.RemoveListener(_view.PlayCrack);
            _signals.ClangAudio.RemoveListener(_view.PlayClang);
            _signals.ZoneMusic.RemoveListener(_view.PlayZone);
            _signals.DrawMusic.RemoveListener(_view.SetIntensity);
            _signals.MomentAudio.RemoveListener(_view.SetMoment);
            _signals.ApplyAudioMute.RemoveListener(_view.SetMuted);
            _signals.ApplyVibration.RemoveListener(_view.SetVibration);
        }
    }
}
