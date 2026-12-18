using UnityEngine;

namespace DesiRacer.Audio
{
    /// <summary>
    /// Zero-copyright procedural audio synthesizer: engine rev loop, nitro, coin chime,
    /// near-miss whoosh, Indian dual-tone horn, and crash impact. Ready before importing real SFX!
    /// </summary>
    public class ProceduralAudioManager : MonoBehaviour
    {
        private AudioSource _engineSource;
        private AudioSource _sfxSource;

        private AudioClip _engineClip;
        private AudioClip _coinClip;
        private AudioClip _nearMissClip;
        private AudioClip _crashClip;
        private AudioClip _hornClip;
        private float _volume = 0.85f;

        public void Initialize(float masterVolume)
        {
            _volume = Mathf.Clamp01(masterVolume);
            _engineSource = gameObject.AddComponent<AudioSource>();
            _engineSource.loop = true;
            _engineSource.playOnAwake = false;
            _engineSource.volume = 0.22f * _volume;

            _sfxSource = gameObject.AddComponent<AudioSource>();
            _sfxSource.loop = false;
            _sfxSource.playOnAwake = false;
            _sfxSource.volume = 0.85f * _volume;

            _engineClip = CreateEngineLoopClip();
            _coinClip = CreateToneSweepClip("Coin", 880f, 1320f, 0.14f, 0.45f);
            _nearMissClip = CreateNoiseWhooshClip("NearMiss", 0.28f);
            _crashClip = CreateCrashClip("Crash", 0.55f);
            _hornClip = CreateHornClip("DesiHorn", 0.38f);

            _engineSource.clip = _engineClip;
            _engineSource.Play();
        }

        public void UpdateEngine(float speedKmh, float topSpeedKmh, bool nitro, bool braking)
        {
            if (_engineSource == null) return;
            float norm = Mathf.Clamp01(speedKmh / Mathf.Max(120f, topSpeedKmh));
            // Simulate soft gear shift feeling
            float gearMod = Mathf.Repeat(norm * 4.2f, 1f);
            float pitch = 0.65f + (norm * 0.9f) + (gearMod * 0.28f) + (nitro ? 0.35f : 0f) - (braking ? 0.15f : 0f);
            _engineSource.pitch = Mathf.Lerp(_engineSource.pitch, pitch, Time.deltaTime * 8f);
            _engineSource.volume = Mathf.Lerp(_engineSource.volume, (0.18f + norm * 0.16f + (nitro ? 0.08f : 0f)) * _volume, Time.deltaTime * 6f);
        }

        public void SetEngineIdle(bool idleAudible)
        {
            if (_engineSource == null) return;
            _engineSource.pitch = 0.58f;
            _engineSource.volume = idleAudible ? 0.08f * _volume : 0f;
        }

        public void PlayCoin() => _sfxSource?.PlayOneShot(_coinClip, 0.55f * _volume);
        public void PlayNearMiss() => _sfxSource?.PlayOneShot(_nearMissClip, 0.72f * _volume);
        public void PlayCrash() => _sfxSource?.PlayOneShot(_crashClip, 0.95f * _volume);
        public void PlayHorn() => _sfxSource?.PlayOneShot(_hornClip, 0.65f * _volume);

        private static AudioClip CreateEngineLoopClip()
        {
            int sr = 22050;
            int samples = sr; // 1 sec clean seamless loop
            float[] data = new float[samples];
            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)sr;
                float f1 = Mathf.Sin(2f * Mathf.PI * 64f * t);
                float f2 = Mathf.Sin(2f * Mathf.PI * 128f * t) * 0.45f;
                float f3 = Mathf.Sin(2f * Mathf.PI * 192f * t) * 0.22f;
                float raw = (f1 + f2 + f3) * 0.42f;
                data[i] = Mathf.Clamp(raw * 1.15f, -0.95f, 0.95f);
            }
            var clip = AudioClip.Create("ProceduralEngine", samples, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateToneSweepClip(string name, float fStart, float fEnd, float duration, float amp)
        {
            int sr = 22050;
            int samples = Mathf.RoundToInt(sr * duration);
            float[] data = new float[samples];
            float phase = 0f;
            for (int i = 0; i < samples; i++)
            {
                float n = i / (float)samples;
                float freq = Mathf.Lerp(fStart, fEnd, n);
                phase += 2f * Mathf.PI * freq / sr;
                float env = 1f - n;
                data[i] = Mathf.Sin(phase) * env * amp;
            }
            var clip = AudioClip.Create(name, samples, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateNoiseWhooshClip(string name, float duration)
        {
            int sr = 22050;
            int samples = Mathf.RoundToInt(sr * duration);
            float[] data = new float[samples];
            var rng = new System.Random(42);
            float prev = 0f;
            for (int i = 0; i < samples; i++)
            {
                float n = i / (float)samples;
                float white = (float)(rng.NextDouble() * 2.0 - 1.0);
                // Smooth lowpass sweep + crisp chime peak
                prev = Mathf.Lerp(prev, white, Mathf.Lerp(0.05f, 0.35f, Mathf.Sin(n * Mathf.PI)));
                float env = Mathf.Sin(n * Mathf.PI);
                float ping = Mathf.Sin(2f * Mathf.PI * 1050f * (i / (float)sr)) * 0.22f * Mathf.Clamp01(1f - n * 1.8f);
                data[i] = (prev * env * 0.7f) + ping;
            }
            var clip = AudioClip.Create(name, samples, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateCrashClip(string name, float duration)
        {
            int sr = 22050;
            int samples = Mathf.RoundToInt(sr * duration);
            float[] data = new float[samples];
            var rng = new System.Random(99);
            for (int i = 0; i < samples; i++)
            {
                float n = i / (float)samples;
                float env = Mathf.Pow(1f - n, 2.2f);
                float thud = Mathf.Sin(2f * Mathf.PI * Mathf.Lerp(110f, 36f, n) * (i / (float)sr));
                float crunch = (float)(rng.NextDouble() * 2.0 - 1.0) * 0.85f;
                data[i] = Mathf.Clamp((thud * 0.75f + crunch * 0.65f) * env, -1f, 1f);
            }
            var clip = AudioClip.Create(name, samples, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateHornClip(string name, float duration)
        {
            int sr = 22050;
            int samples = Mathf.RoundToInt(sr * duration);
            float[] data = new float[samples];
            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)sr;
                float n = i / (float)samples;
                float env = Mathf.Clamp01(n * 15f) * Mathf.Clamp01((1f - n) * 10f);
                // Classic dual-tone highway horn (F4 + A4 chord vibe)
                float h1 = Mathf.Sign(Mathf.Sin(2f * Mathf.PI * 349f * t)) * 0.25f;
                float h2 = Mathf.Sin(2f * Mathf.PI * 440f * t) * 0.35f;
                data[i] = (h1 + h2) * env;
            }
            var clip = AudioClip.Create(name, samples, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
