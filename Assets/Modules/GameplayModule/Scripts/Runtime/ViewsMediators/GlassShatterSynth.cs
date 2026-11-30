using UnityEngine;

namespace Modules.GameplayModule.ViewsMediators
{
    /// <summary>
    /// Builds breaking-glass sounds from nothing, so the game ships no audio files: a sharp crack,
    /// a bright hiss of the pane coming apart, a scatter of high inharmonic tinkles as shards ring
    /// and fall, and a small low thump for weight. Each variation is seeded differently so no two
    /// breaks sound alike.
    /// </summary>
    internal class GlassShatterSynth
    {
        private const int Rate = 44100;

        private readonly System.Random _random;

        public GlassShatterSynth(int seed) => _random = new System.Random(seed);

        public AudioClip CreateShatter(string name, float seconds = 0.75f, int tinkles = 32)
        {
            int length = Mathf.CeilToInt(seconds * Rate);
            float[] data = new float[length];

            AddCrack(data);
            AddHiss(data, 0.32f);
            AddThump(data);
            for (int i = 0; i < tinkles; i++)
                AddTinkle(data, Range(0f, seconds * 0.55f) * (i < 8 ? 0.2f : 1f));

            Normalise(data, 0.92f);
            AudioClip clip = AudioClip.Create(name, length, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        /// <summary>A short glassy "tick" for a throw: a quick bright ping over a puff of air.</summary>
        public AudioClip CreateThrow(string name)
        {
            int length = Mathf.CeilToInt(0.16f * Rate);
            float[] data = new float[length];
            float phase = 0f;
            for (int i = 0; i < length; i++)
            {
                float t = i / (float) Rate;
                float hz = Mathf.Lerp(1500f, 900f, t / 0.16f);
                phase += 2f * Mathf.PI * hz / Rate;
                float ping = Mathf.Sin(phase) * Mathf.Exp(-t * 38f) * 0.35f;
                float air = Noise() * Mathf.Exp(-t * 30f) * Mathf.Min(1f, t * 400f) * 0.25f;
                data[i] = ping + HighPass(air, ref _throwState, 0.85f);
            }

            Normalise(data, 0.7f);
            AudioClip clip = AudioClip.Create(name, length, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private float _throwState;

        private void AddCrack(float[] data)
        {
            int length = Mathf.Min(data.Length, (int) (0.012f * Rate));
            float state = 0f;
            for (int i = 0; i < length; i++)
            {
                float t = i / (float) length;
                data[i] += HighPass(Noise(), ref state, 0.6f) * (1f - t) * (1f - t) * 1.4f;
            }
        }

        private void AddHiss(float[] data, float seconds)
        {
            int length = Mathf.Min(data.Length, (int) (seconds * Rate));
            float state = 0f;
            for (int i = 0; i < length; i++)
            {
                float t = i / (float) Rate;
                float envelope = Mathf.Min(1f, t * 600f) * Mathf.Exp(-t * 14f);
                data[i] += HighPass(Noise(), ref state, 0.93f) * envelope * 0.55f;
            }
        }

        private void AddThump(float[] data)
        {
            int length = Mathf.Min(data.Length, (int) (0.09f * Rate));
            for (int i = 0; i < length; i++)
            {
                float t = i / (float) Rate;
                data[i] += Mathf.Sin(2f * Mathf.PI * 170f * t) * Mathf.Exp(-t * 55f) * 0.35f;
            }
        }

        /// <summary>One shard ringing: two inharmonic partials, a click of attack, a quick decay.</summary>
        private void AddTinkle(float[] data, float start)
        {
            float frequency = Range(2600f, 9500f);
            float second = frequency * Range(2.6f, 2.9f);
            float decay = Range(18f, 60f);
            float amplitude = Range(0.08f, 0.24f);
            int from = (int) (start * Rate);
            int length = Mathf.Min(data.Length - from, (int) (0.22f * Rate));

            for (int i = 0; i < length; i++)
            {
                float t = i / (float) Rate;
                float envelope = Mathf.Min(1f, t * 2500f) * Mathf.Exp(-t * decay);
                float tone = Mathf.Sin(2f * Mathf.PI * frequency * t) + Mathf.Sin(2f * Mathf.PI * second * t) * 0.35f;
                data[from + i] += tone * envelope * amplitude;
            }
        }

        private static float HighPass(float sample, ref float state, float smoothing)
        {
            state = state * smoothing + sample * (1f - smoothing);
            return sample - state;
        }

        private static void Normalise(float[] data, float peak)
        {
            float max = 0.0001f;
            foreach (float sample in data)
                max = Mathf.Max(max, Mathf.Abs(sample));

            float gain = peak / max;
            for (int i = 0; i < data.Length; i++)
                data[i] *= gain;
        }

        private float Noise() => (float) (_random.NextDouble() * 2.0 - 1.0);

        private float Range(float min, float max) => min + (float) _random.NextDouble() * (max - min);
    }
}
