using FlowIoC.BaseModule.Injectable.Components;
using FlowIoC.BaseModule.ViewsMediators.View;
using UnityEngine;

namespace Modules.GameplayModule.ViewsMediators
{
    [RequireComponent(typeof(ViewInjector))]
    public class AudioFeedbackView : MonoBehaviour, IView
    {
        private AudioSource _sfx;
        private AudioSource _music;
        private AudioSource _pulse;
        private AudioSource _shimmer;
        private float _pulseTarget;
        private float _shimmerTarget;
        private float _lastIntensityTime = -10f;
        private float _musicScale = 1f;
        private AudioClip _shot;
        private readonly AudioClip[] _glassVariations = new AudioClip[6];
        private AudioSource _glassSource;
        private AudioClip _drone;
        private AudioClip _crack;
        private AudioClip _clang;
        private float _momentPitch = 1f;
        private bool _isVibrationOn;

        public bool IsRegistered { get; set; }

        private void Awake()
        {
            _sfx = gameObject.AddComponent<AudioSource>();
            _sfx.playOnAwake = false;
            _sfx.spatialBlend = 0f;

            // Glass gets a source of its own, so its pitch can vary per break without bending the throw.
            _glassSource = gameObject.AddComponent<AudioSource>();
            _glassSource.playOnAwake = false;
            _glassSource.spatialBlend = 0f;

            _music = gameObject.AddComponent<AudioSource>();
            _music.playOnAwake = false;
            _music.loop = true;
            _music.volume = 0.16f;
            _music.spatialBlend = 0f;

            GlassShatterSynth synth = new(7919);
            _shot = synth.CreateThrow("SND_SFX_Shot");
            for (int i = 0; i < _glassVariations.Length; i++)
                _glassVariations[i] = synth.CreateShatter($"SND_SFX_GlassBreak_{i + 1:00}");
            _crack = synth.CreateShatter("SND_SFX_GlassCrack", 0.35f, 5);
            _clang = CreateClang();
            _drone = CreateDrone();
            _music.clip = _drone;

            // Two more layers on the same four-second loop, started together so they stay in time:
            // a bass pulse that comes in with speed and a bell arpeggio that comes in with the combo.
            _pulse = CreateLayer(CreatePulse());
            _shimmer = CreateLayer(CreateShimmer());
            double start = AudioSettings.dspTime + 0.1;
            _music.PlayScheduled(start);
            _pulse.PlayScheduled(start);
            _shimmer.PlayScheduled(start);
        }

        public void SetMuted(bool muted)
        {
            _sfx.mute = muted;
            _glassSource.mute = muted;
            _music.mute = muted;
            _pulse.mute = muted;
            _shimmer.mute = muted;
        }

        /// <summary>How hard the run is going: 0 to 1 pace and the combo. Sent every frame of a run.</summary>
        public void SetIntensity(float pace, int combo)
        {
            _pulseTarget = Mathf.Lerp(0.04f, 0.2f, pace);
            _shimmerTarget = Mathf.Clamp01((combo - 4) / 16f) * 0.14f;
            _lastIntensityTime = Time.unscaledTime;
        }

        private void Update()
        {
            // Off the run the layers fall away and only the drone is left.
            bool running = Time.unscaledTime - _lastIntensityTime < 0.5f;
            float step = Time.unscaledDeltaTime * 0.25f;
            _pulse.volume = Mathf.MoveTowards(_pulse.volume, (running ? _pulseTarget : 0f) * _musicScale, step);
            _shimmer.volume = Mathf.MoveTowards(_shimmer.volume, (running ? _shimmerTarget : 0f) * _musicScale, step);
        }

        private AudioSource CreateLayer(AudioClip clip)
        {
            AudioSource source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = true;
            source.volume = 0f;
            source.spatialBlend = 0f;
            source.clip = clip;
            return source;
        }

        /// <summary>Eighth-note bass plucks at 120 bpm, root and fifth, filling the four-second loop.</summary>
        private static AudioClip CreatePulse()
        {
            const int rate = 22050;
            var data = new float[rate * 4];
            float[] notes = { 55f, 55f, 82.5f, 55f, 73.4f, 55f, 82.5f, 65.4f };
            int step = rate / 4;
            for (int i = 0; i < data.Length; i++)
            {
                int n = i / step;
                float t = (i % step) / (float)rate;
                float f = notes[n % notes.Length] * 2f;
                float env = Mathf.Exp(-t * 9f) * Mathf.Clamp01(t * 400f);
                data[i] = (Mathf.Sin(t * Mathf.PI * 2f * f) + Mathf.Sin(t * Mathf.PI * 4f * f) * 0.3f) * env * 0.7f;
            }

            var clip = AudioClip.Create("SND_Music_ShardlinePulse", data.Length, 1, rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        /// <summary>A glassy bell arpeggio, sixteenth notes climbing and falling over the loop.</summary>
        private static AudioClip CreateShimmer()
        {
            const int rate = 22050;
            var data = new float[rate * 4];
            float[] notes = { 440f, 523.3f, 659.3f, 880f, 659.3f, 523.3f, 587.3f, 784f };
            int step = rate / 8;
            for (int i = 0; i < data.Length; i++)
            {
                int n = i / step;
                float t = (i % step) / (float)rate;
                float f = notes[n % notes.Length];
                float env = Mathf.Exp(-t * 7f) * Mathf.Clamp01(t * 600f);
                data[i] = (Mathf.Sin(t * Mathf.PI * 2f * f) + Mathf.Sin(t * Mathf.PI * 2f * f * 2.76f) * 0.25f) * env * 0.5f;
            }

            var clip = AudioClip.Create("SND_Music_ShardlineShimmer", data.Length, 1, rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        public void SetVibration(bool on) => _isVibrationOn = on;

        /// <summary>Each zone moves the drone to a new key, climbing and then wrapping round.</summary>
        public void PlayZone(int zone)
        {
            int[] semitones = { 0, 3, 5, 7, 10, 12, 7, 5 };
            float key = Mathf.Pow(2f, semitones[zone % semitones.Length] / 12f);
            _music.pitch = key;
            _pulse.pitch = key;
            _shimmer.pitch = key;
            _sfx.PlayOneShot(_crack, 0.4f);
        }

        /// <summary>During a slow-motion moment every sound drops low and the music muffles.</summary>
        public void SetMoment(bool on)
        {
            float pitch = on ? 0.6f : 1f;
            _sfx.pitch = pitch;
            _momentPitch = pitch;
            _music.volume = on ? 0.08f : 0.16f;
            _musicScale = on ? 0.5f : 1f;
        }

        public void PlayClang()
        {
            _sfx.PlayOneShot(_clang, 0.5f);
        }

        public void PlayCrack()
        {
            _glassSource.pitch = Random.Range(1.25f, 1.4f) * _momentPitch;
            _glassSource.PlayOneShot(_crack, 0.6f);
        }

        public void PlayShot() => _sfx.PlayOneShot(_shot, 0.55f);

        public void PlayGlassBreak()
        {
            _glassSource.pitch = Random.Range(0.92f, 1.1f) * _momentPitch;
            _glassSource.PlayOneShot(_glassVariations[Random.Range(0, _glassVariations.Length)], 1f);
#if UNITY_ANDROID || UNITY_IOS
            if (_isVibrationOn)
                Handheld.Vibrate();
#endif
        }

        private static AudioClip CreateTone(string name, float seconds, float startHz, float endHz,
            float volume, float noise)
        {
            const int rate = 22050;
            int samples = Mathf.CeilToInt(seconds * rate);
            var data = new float[samples];
            uint state = 0x1234567u;
            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)samples;
                float hz = Mathf.Lerp(startHz, endHz, t);
                state = state * 1664525u + 1013904223u;
                float hiss = ((state >> 8) / 8388607.5f - 1f) * noise;
                float envelope = Mathf.Pow(1f - t, 2.2f) * Mathf.Min(1f, t * 35f);
                data[i] = (Mathf.Sin(2f * Mathf.PI * hz * i / rate) + hiss) * envelope * volume;
            }

            var clip = AudioClip.Create(name, samples, 1, rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        /// <summary>A struck metal plate: a few inharmonic partials ringing down fast.</summary>
        private static AudioClip CreateClang()
        {
            const int rate = 22050;
            var data = new float[rate / 2];
            float[] partials = { 523f, 1187f, 1741f, 2633f };
            for (int i = 0; i < data.Length; i++)
            {
                float t = i / (float)rate;
                float sample = 0f;
                for (int p = 0; p < partials.Length; p++)
                    sample += Mathf.Sin(t * Mathf.PI * 2f * partials[p]) * Mathf.Exp(-t * (7f + p * 5f)) / (p + 1);
                data[i] = sample * 0.6f * Mathf.Clamp01(t * 800f);
            }

            var clip = AudioClip.Create("SND_SFX_MetalClang", data.Length, 1, rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateDrone()
        {
            const int rate = 22050;
            const int seconds = 4;
            var data = new float[rate * seconds];
            for (int i = 0; i < data.Length; i++)
            {
                float t = i / (float)rate;
                float pulse = 0.72f + Mathf.Sin(t * Mathf.PI * 0.5f) * 0.12f;
                data[i] = (Mathf.Sin(t * Mathf.PI * 2f * 55f) * 0.42f +
                           Mathf.Sin(t * Mathf.PI * 2f * 82.5f) * 0.2f +
                           Mathf.Sin(t * Mathf.PI * 2f * 220f) * 0.04f) * pulse;
            }

            var clip = AudioClip.Create("SND_Music_ShardlineDrone", data.Length, 1, rate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
