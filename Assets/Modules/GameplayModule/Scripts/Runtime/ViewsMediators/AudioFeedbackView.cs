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
        private AudioClip _glass;
        private AudioClip _drone;

        public bool IsRegistered { get; set; }

        private void Awake()
        {
            _sfx = gameObject.AddComponent<AudioSource>();
            _sfx.playOnAwake = false;
            _sfx.spatialBlend = 0f;

            _music = gameObject.AddComponent<AudioSource>();
            _music.playOnAwake = false;
            _music.loop = true;
            _music.volume = 0.16f;
            _music.spatialBlend = 0f;

            _shot = CreateTone("SND_SFX_Shot", 0.13f, 190f, 620f, 0.36f, 0.08f);
            _glass = CreateTone("SND_SFX_GlassBreak", 0.34f, 1100f, 260f, 0.48f, 0.42f);
            _drone = CreateDrone();
            _music.clip = _drone;
            _music.Play();
        }

        public void SetMuted(bool muted)
        {
            _sfx.mute = muted;
            _music.mute = muted;
        }

        public void PlayShot() => _sfx.PlayOneShot(_shot, 0.85f);

        public void PlayGlassBreak()
        {
            _sfx.PlayOneShot(_glass, 1f);
#if UNITY_ANDROID || UNITY_IOS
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
