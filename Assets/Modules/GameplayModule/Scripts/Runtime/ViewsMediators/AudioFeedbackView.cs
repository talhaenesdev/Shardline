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
        private AudioClip _shot;
        private readonly AudioClip[] _glassVariations = new AudioClip[6];
        private AudioSource _glassSource;
        private AudioClip _drone;
        private AudioClip _crack;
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
            _drone = CreateDrone();
            _music.clip = _drone;
            _music.Play();
        }

        public void SetMuted(bool muted)
        {
            _sfx.mute = muted;
            _glassSource.mute = muted;
            _music.mute = muted;
        }

        public void SetVibration(bool on) => _isVibrationOn = on;

        /// <summary>Each zone moves the drone to a new key, climbing and then wrapping round.</summary>
        public void PlayZone(int zone)
        {
            int[] semitones = { 0, 3, 5, 7, 10, 12, 7, 5 };
            _music.pitch = Mathf.Pow(2f, semitones[zone % semitones.Length] / 12f);
            _sfx.PlayOneShot(_crack, 0.4f);
        }

        public void PlayCrack()
        {
            _glassSource.pitch = Random.Range(1.25f, 1.4f);
            _glassSource.PlayOneShot(_crack, 0.6f);
        }

        public void PlayShot() => _sfx.PlayOneShot(_shot, 0.55f);

        public void PlayGlassBreak()
        {
            _glassSource.pitch = Random.Range(0.92f, 1.1f);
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
