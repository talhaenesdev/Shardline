using UnityEngine;

namespace Modules.GameplayModule.ViewsMediators
{
    /// <summary>
    /// Builds breaking-glass sounds from nothing, so the game ships no audio files: a hard snap and
    /// micro-cracks, the pane ringing for an instant, a flickering burst of it coming apart, a low
    /// thump for weight, shards landing and ringing for a second after, and a touch of room. Each variation is seeded differently so no two
    /// breaks sound alike.
    /// </summary>
    internal class GlassShatterSynth
    {
        private const int Rate = 44100;

        private readonly System.Random _random;

        public GlassShatterSynth(int seed) => _random = new System.Random(seed);

        public AudioClip CreateShatter(string name, float seconds = 1.3f, int tinkles = 60)
        {
            int length = Mathf.CeilToInt(seconds * Rate);
            float[] data = new float[length];

            AddCrack(data);
            AddPaneRing(data);
            AddBurst(data);
            AddThump(data);
            // Shards keep landing after the break: dense at first, thinning out, getting quieter.
            for (int i = 0; i < tinkles; i++)
            {
                float u = (float) _random.NextDouble();
                float start = 0.004f + u * u * seconds * 0.7f;
                AddTinkle(data, start, Mathf.Lerp(1f, 0.35f, start / (seconds * 0.7f)));
            }

            AddRoom(data);
            SoftClip(data);
            Normalise(data, 0.95f);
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

        /// <summary>The first split: a hard broadband snap and a burst of tiny micro-cracks.</summary>
        private void AddCrack(float[] data)
        {
            int length = Mathf.Min(data.Length, (int) (0.006f * Rate));
            float state = 0f;
            for (int i = 0; i < length; i++)
            {
                float t = i / (float) length;
                data[i] += HighPass(Noise(), ref state, 0.4f) * (1f - t) * 2.2f;
            }

            for (int c = 0; c < 14; c++)
            {
                int from = (int) (Range(0f, 0.07f) * Rate);
                int size = (int) (Range(0.0005f, 0.002f) * Rate);
                float gain = Range(0.3f, 0.9f) * (1f - from / (0.08f * Rate));
                for (int i = 0; i < size && from + i < data.Length; i++)
                    data[from + i] += Noise() * gain * (1f - i / (float) size);
            }
        }

        /// <summary>The pane itself ringing for an instant before it comes apart: a few inharmonic modes.</summary>
        private void AddPaneRing(float[] data)
        {
            float baseHz = Range(1100f, 1700f);
            float[] ratios = { 1f, 1.59f, 2.14f, 2.65f, 3.36f };
            int length = Mathf.Min(data.Length, (int) (0.25f * Rate));
            foreach (float ratio in ratios)
            {
                float hz = baseHz * ratio * Range(0.98f, 1.02f);
                float decay = Range(22f, 40f) * ratio;
                float gain = 0.22f / ratio;
                for (int i = 0; i < length; i++)
                {
                    float t = i / (float) Rate;
                    data[i] += Mathf.Sin(2f * Mathf.PI * hz * t) * Mathf.Exp(-t * decay) * gain;
                }
            }
        }

        /// <summary>The pane coming apart: bright noise in two bands, flickering as the cracks run.</summary>
        private void AddBurst(float[] data)
        {
            int length = Mathf.Min(data.Length, (int) (0.45f * Rate));
            float high = 0f, low = 0f, band = 0f, flicker = 1f;
            for (int i = 0; i < length; i++)
            {
                float t = i / (float) Rate;
                if (i % 220 == 0)
                    flicker = Range(0.45f, 1f);
                float envelope = Mathf.Min(1f, t * 900f) * Mathf.Exp(-t * 9f);
                float n = Noise();
                float bright = HighPass(n, ref high, 0.95f);
                low = low * 0.7f + n * 0.3f;
                float mid = HighPass(low, ref band, 0.9f);
                data[i] += (bright * 0.6f + mid * 0.45f) * envelope * flicker;
            }
        }

        private void AddThump(float[] data)
        {
            int length = Mathf.Min(data.Length, (int) (0.14f * Rate));
            float hz = Range(95f, 135f);
            for (int i = 0; i < length; i++)
            {
                float t = i / (float) Rate;
                data[i] += Mathf.Sin(2f * Mathf.PI * hz * t * (1f - t * 1.5f)) * Mathf.Exp(-t * 30f) * 0.5f;
            }
        }

        /// <summary>One shard ringing: two inharmonic partials, a click of attack, a quick decay.</summary>
        private void AddTinkle(float[] data, float start, float level)
        {
            float frequency = Range(2200f, 8000f);
            float second = frequency * Range(2.6f, 2.9f);
            float decay = Range(25f, 70f);
            float amplitude = Range(0.05f, 0.2f) * level;
            int from = (int) (start * Rate);
            int length = Mathf.Min(data.Length - from, (int) (0.18f * Rate));

            for (int i = 0; i < length; i++)
            {
                float t = i / (float) Rate;
                float envelope = Mathf.Min(1f, t * 3000f) * Mathf.Exp(-t * decay);
                float tone = Mathf.Sin(2f * Mathf.PI * frequency * t) + Mathf.Sin(2f * Mathf.PI * second * t) * 0.35f;
                data[from + i] += tone * envelope * amplitude;
            }
        }

        /// <summary>A little space around the break: a few short feedback echoes, mixed in quietly.</summary>
        private static void AddRoom(float[] data)
        {
            int[] delays = { 1117, 1423, 1777, 2113 };
            float[] wet = new float[data.Length];
            foreach (int delay in delays)
            {
                float[] line = new float[data.Length];
                for (int i = 0; i < data.Length; i++)
                    line[i] = data[i] + (i >= delay ? line[i - delay] * 0.55f : 0f);
                for (int i = 0; i < data.Length; i++)
                    wet[i] += line[i] * 0.25f;
            }

            float state = 0f;
            for (int i = 0; i < data.Length; i++)
            {
                state = state * 0.6f + wet[i] * 0.4f;
                data[i] += state * 0.22f;
            }
        }

        private static void SoftClip(float[] data)
        {
            float max = 0.0001f;
            foreach (float sample in data)
                max = Mathf.Max(max, Mathf.Abs(sample));
            for (int i = 0; i < data.Length; i++)
            {
                float x = data[i] / max * 1.6f;
                data[i] = x / (1f + Mathf.Abs(x));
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
