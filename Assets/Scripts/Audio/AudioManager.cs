using System;
using System.Collections.Generic;
using UnityEngine;
using Minesweeper.Core;

namespace Minesweeper.Audio
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        private AudioSource _sfxSource;
        private AudioSource _tickSource;

        private float _volume = 0.8f;
        private bool _isMuted = false;
        private bool _timerTickEnabled = false;

        private Dictionary<SoundType, AudioClip> _clips = new Dictionary<SoundType, AudioClip>();
        private Dictionary<SoundType, AudioClip> _christmasClips;
        private ThemeType _activeTheme = ThemeType.Cyber;
        private bool _themeInitialized = false;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            _sfxSource = gameObject.AddComponent<AudioSource>();
            _sfxSource.playOnAwake = false;

            _tickSource = gameObject.AddComponent<AudioSource>();
            _tickSource.playOnAwake = false;

            GenerateAudioClips();
            ApplyAudioSettings();
        }

        private void Start()
        {
            if (GameController.Instance != null)
            {
                GameController.Instance.OnThemeChanged += HandleThemeChanged;
                ApplyTheme(GameController.Instance.CurrentTheme, playSwitchChime: false);
            }
        }

        private void OnDestroy()
        {
            if (GameController.Instance != null)
            {
                GameController.Instance.OnThemeChanged -= HandleThemeChanged;
            }
            if (Instance == this) Instance = null;
        }

        private void HandleThemeChanged(ThemeType theme)
        {
            ApplyTheme(theme, playSwitchChime: _themeInitialized);
        }

        public void ApplyTheme(ThemeType theme, bool playSwitchChime = false)
        {
            bool changed = _activeTheme != theme;
            _activeTheme = theme;
            _themeInitialized = true;

            if (theme == ThemeType.MerryChristmas)
            {
                EnsureChristmasClips();
                if (changed && playSwitchChime)
                {
                    Play(SoundType.Flag);
                }
            }
        }

        private AudioClip GetClip(SoundType type)
        {
            if (_activeTheme == ThemeType.MerryChristmas)
            {
                EnsureChristmasClips();
                if (_christmasClips.TryGetValue(type, out var xmasClip) && xmasClip != null)
                {
                    return xmasClip;
                }
            }

            return _clips.TryGetValue(type, out var clip) ? clip : null;
        }

        public void InitializeSettings(float volume, bool isMuted, bool timerTick)
        {
            _volume = Mathf.Clamp01(volume);
            _isMuted = isMuted;
            _timerTickEnabled = timerTick;
            ApplyAudioSettings();
        }

        public void SetVolume(float volume)
        {
            _volume = Mathf.Clamp01(volume);
            ApplyAudioSettings();
        }

        public void SetMute(bool isMuted)
        {
            _isMuted = isMuted;
            ApplyAudioSettings();
        }

        public void SetTimerTickEnabled(bool enabled)
        {
            _timerTickEnabled = enabled;
        }

        public float Volume => _volume;
        public bool IsMuted => _isMuted;
        public bool TimerTickEnabled => _timerTickEnabled;

        private void ApplyAudioSettings()
        {
            float activeVolume = _isMuted ? 0f : _volume;
            if (_sfxSource != null) _sfxSource.volume = activeVolume;
            if (_tickSource != null) _tickSource.volume = activeVolume * 0.4f;
        }

        public void Play(SoundType type)
        {
            if (_isMuted || _volume <= 0f) return;

            var clip = GetClip(type);
            if (clip != null)
            {
                _sfxSource.PlayOneShot(clip, _volume);
            }
        }

        public void PlayTimerTick()
        {
            if (_isMuted || !_timerTickEnabled || _volume <= 0f) return;

            var clip = GetClip(SoundType.TimerTick);
            if (clip != null)
            {
                _tickSource.PlayOneShot(clip, _volume * 0.35f);
            }
        }

        private void GenerateAudioClips()
        {
            _clips[SoundType.Click] = CreateClickClip();
            _clips[SoundType.Cascade] = CreateCascadeClip();
            _clips[SoundType.Flag] = CreateFlagClip();
            _clips[SoundType.Unflag] = CreateUnflagClip();
            _clips[SoundType.Explosion] = CreateExplosionClip();
            _clips[SoundType.Victory] = CreateVictoryClip();
            _clips[SoundType.TimerTick] = CreateTimerTickClip();
            _clips[SoundType.Hint] = CreateHintClip();
            _clips[SoundType.Bonus] = CreateBonusClip();
            _clips[SoundType.ShieldBreak] = CreateShieldBreakClip();
            _clips[SoundType.Scanner] = CreateScannerClip();
            _clips[SoundType.ExitFound] = CreateExitFoundClip();
        }

        private AudioClip CreateClickClip()
        {
            int sampleRate = 44100;
            float duration = 0.05f;
            int totalSamples = (int)(sampleRate * duration);
            float[] data = new float[totalSamples];

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / sampleRate;
                float envelope = Mathf.Exp(-t * 90f);
                float wave = Mathf.Sin(2f * Mathf.PI * 1800f * t) * 0.7f +
                             Mathf.Sin(2f * Mathf.PI * 900f * t) * 0.3f;
                data[i] = wave * envelope;
            }

            var clip = AudioClip.Create("Click", totalSamples, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip CreateFlagClip()
        {
            int sampleRate = 44100;
            float duration = 0.08f;
            int totalSamples = (int)(sampleRate * duration);
            float[] data = new float[totalSamples];

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / sampleRate;
                float envelope = Mathf.Exp(-t * 50f);
                float wave = Mathf.Sin(2f * Mathf.PI * 2400f * t) * 0.6f +
                             Mathf.Sin(2f * Mathf.PI * 3600f * t) * 0.4f;
                data[i] = wave * envelope;
            }

            var clip = AudioClip.Create("Flag", totalSamples, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip CreateUnflagClip()
        {
            int sampleRate = 44100;
            float duration = 0.07f;
            int totalSamples = (int)(sampleRate * duration);
            float[] data = new float[totalSamples];

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / sampleRate;
                float envelope = Mathf.Exp(-t * 60f);
                float wave = Mathf.Sin(2f * Mathf.PI * 1400f * t) * 0.7f +
                             Mathf.Sin(2f * Mathf.PI * 700f * t) * 0.3f;
                data[i] = wave * envelope;
            }

            var clip = AudioClip.Create("Unflag", totalSamples, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip CreateCascadeClip()
        {
            int sampleRate = 44100;
            float duration = 0.12f;
            int totalSamples = (int)(sampleRate * duration);
            float[] data = new float[totalSamples];

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / sampleRate;
                float freq = Mathf.Lerp(600f, 1500f, t / duration);
                float envelope = Mathf.Sin(Mathf.Clamp01(t / duration) * Mathf.PI);
                data[i] = Mathf.Sin(2f * Mathf.PI * freq * t) * envelope * 0.5f;
            }

            var clip = AudioClip.Create("Cascade", totalSamples, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip CreateExplosionClip()
        {
            int sampleRate = 44100;
            float duration = 0.8f;
            int totalSamples = (int)(sampleRate * duration);
            float[] data = new float[totalSamples];
            System.Random rnd = new System.Random(42);

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / sampleRate;
                float envelope = Mathf.Exp(-t * 6f);
                float subBass = Mathf.Sin(2f * Mathf.PI * Mathf.Lerp(120f, 35f, t / duration) * t);
                float noise = ((float)rnd.NextDouble() * 2f - 1f) * Mathf.Exp(-t * 12f);
                data[i] = Mathf.Clamp(subBass * 0.6f + noise * 0.4f, -1f, 1f) * envelope;
            }

            var clip = AudioClip.Create("Explosion", totalSamples, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip CreateVictoryClip()
        {
            int sampleRate = 44100;
            float duration = 1.2f;
            int totalSamples = (int)(sampleRate * duration);
            float[] data = new float[totalSamples];

            // Ноты мажорного фанфарного мотива в стиле киберпанк: C5 (523Hz), E5 (659Hz), G5 (784Hz), C6 (1046Hz)
            float[] notes = { 523.25f, 659.25f, 783.99f, 1046.50f };
            float noteDuration = 0.25f;

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / sampleRate;
                int noteIndex = Mathf.Min((int)(t / noteDuration), notes.Length - 1);
                float noteT = t - (noteIndex * noteDuration);
                float freq = notes[noteIndex];

                float env = (noteIndex == notes.Length - 1) ?
                            Mathf.Exp(-noteT * 3f) :
                            Mathf.Exp(-noteT * 7f);

                float wave = Mathf.Sin(2f * Mathf.PI * freq * t) * 0.6f +
                             Mathf.Sin(2f * Mathf.PI * (freq * 2f) * t) * 0.25f;

                data[i] = wave * env * 0.5f;
            }

            var clip = AudioClip.Create("Victory", totalSamples, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip CreateTimerTickClip()
        {
            int sampleRate = 44100;
            float duration = 0.02f;
            int totalSamples = (int)(sampleRate * duration);
            float[] data = new float[totalSamples];

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / sampleRate;
                float envelope = Mathf.Exp(-t * 200f);
                data[i] = Mathf.Sin(2f * Mathf.PI * 1200f * t) * envelope * 0.3f;
            }

            var clip = AudioClip.Create("Tick", totalSamples, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip CreateHintClip()
        {
            int sampleRate = 44100;
            float duration = 0.16f;
            int totalSamples = (int)(sampleRate * duration);
            float[] data = new float[totalSamples];
            float halfDuration = duration * 0.5f;

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / sampleRate;
                float freq = t < halfDuration ? 880f : 1320f;
                float noteT = t < halfDuration ? t : (t - halfDuration);
                float envelope = Mathf.Exp(-noteT * 28f) * Mathf.Clamp01(noteT / 0.008f);
                float wave = Mathf.Sin(2f * Mathf.PI * freq * t) * 0.65f +
                             Mathf.Sin(2f * Mathf.PI * (freq * 2f) * t) * 0.25f;
                data[i] = wave * envelope * 0.55f;
            }

            var clip = AudioClip.Create("Hint", totalSamples, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip CreateBonusClip()
        {
            int sampleRate = 44100;
            float duration = 0.24f;
            int totalSamples = (int)(sampleRate * duration);
            float[] data = new float[totalSamples];
            float[] notes = { 659.25f, 880f, 1174.66f };
            float noteDur = duration / notes.Length;

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / sampleRate;
                int idx = Mathf.Min((int)(t / noteDur), notes.Length - 1);
                float nt = t - idx * noteDur;
                float env = Mathf.Exp(-nt * 22f) * Mathf.Clamp01(nt / 0.005f);
                data[i] = Mathf.Sin(2f * Mathf.PI * notes[idx] * t) * env * 0.5f;
            }

            var clip = AudioClip.Create("Bonus", totalSamples, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip CreateShieldBreakClip()
        {
            int sampleRate = 44100;
            float duration = 0.35f;
            int totalSamples = (int)(sampleRate * duration);
            float[] data = new float[totalSamples];

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / sampleRate;
                float freq = Mathf.Lerp(920f, 180f, t / duration);
                float env = Mathf.Exp(-t * 9f);
                float mod = Mathf.Sin(2f * Mathf.PI * 55f * t) * 0.5f + 0.5f;
                data[i] = Mathf.Sin(2f * Mathf.PI * freq * t) * env * (0.45f + 0.3f * mod);
            }

            var clip = AudioClip.Create("ShieldBreak", totalSamples, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip CreateScannerClip()
        {
            int sampleRate = 44100;
            float duration = 0.22f;
            int totalSamples = (int)(sampleRate * duration);
            float[] data = new float[totalSamples];

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / sampleRate;
                float freq = Mathf.Lerp(1200f, 2200f, t / duration);
                float env = Mathf.Exp(-t * 14f) * Mathf.Clamp01(t / 0.01f);
                data[i] = Mathf.Sin(2f * Mathf.PI * freq * t) * env * 0.45f;
            }

            var clip = AudioClip.Create("Scanner", totalSamples, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip CreateExitFoundClip()
        {
            int sampleRate = 44100;
            float duration = 0.9f;
            int totalSamples = (int)(sampleRate * duration);
            float[] data = new float[totalSamples];
            float[] notes = { 587.33f, 739.99f, 880f, 1174.66f, 1479.98f };
            float noteDur = 0.16f;

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / sampleRate;
                int idx = Mathf.Min((int)(t / noteDur), notes.Length - 1);
                float nt = t - idx * noteDur;
                float env = idx == notes.Length - 1 ? Mathf.Exp(-nt * 3.5f) : Mathf.Exp(-nt * 10f);
                float wave = Mathf.Sin(2f * Mathf.PI * notes[idx] * t) * 0.6f +
                             Mathf.Sin(2f * Mathf.PI * notes[idx] * 2f * t) * 0.2f;
                data[i] = wave * env * 0.5f;
            }

            var clip = AudioClip.Create("ExitFound", totalSamples, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        // ======================================================================
        // Новогодний процедурный саунд-банк («Мерри кристмас»)
        // ======================================================================

        private void EnsureChristmasClips()
        {
            if (_christmasClips != null) return;
            _christmasClips = new Dictionary<SoundType, AudioClip>
            {
                [SoundType.Click] = CreateXmasClickClip(),
                [SoundType.Cascade] = CreateXmasCascadeClip(),
                [SoundType.Flag] = CreateXmasFlagClip(),
                [SoundType.Unflag] = CreateXmasUnflagClip(),
                [SoundType.Explosion] = CreateXmasExplosionClip(),
                [SoundType.Victory] = CreateXmasVictoryClip(),
                [SoundType.TimerTick] = CreateXmasTimerTickClip(),
                [SoundType.Hint] = CreateXmasHintClip(),
                [SoundType.Bonus] = CreateXmasBonusClip(),
                [SoundType.ShieldBreak] = CreateXmasShieldBreakClip(),
                [SoundType.Scanner] = CreateXmasScannerClip(),
                [SoundType.ExitFound] = CreateXmasExitFoundClip()
            };
        }

        private static float BellTone(float freq, float t)
        {
            // Мягкая челеста / музыкальная шкатулка: основной тон + лёгкие колокольные обертоны
            return Mathf.Sin(2f * Mathf.PI * freq * t) * 0.62f +
                   Mathf.Sin(2f * Mathf.PI * freq * 2.0f * t) * 0.24f +
                   Mathf.Sin(2f * Mathf.PI * freq * 3.01f * t) * 0.09f;
        }

        private static float SleighBellShimmer(float t, float noise)
        {
            // Кластер высоких слегка расстроенных обертонов бубенчика + короткое металлическое шипение
            float metal = Mathf.Sin(2f * Mathf.PI * 2637f * t) * 0.25f +
                          Mathf.Sin(2f * Mathf.PI * 3136f * t) * 0.25f +
                          Mathf.Sin(2f * Mathf.PI * 4186f * t) * 0.22f +
                          Mathf.Sin(2f * Mathf.PI * 5274f * t) * 0.14f;
            return metal * 0.72f + noise * 0.28f;
        }

        private AudioClip CreateXmasClickClip()
        {
            // Мягкий хруст снега + деликатный ледяной «тап»
            const int sr = 44100;
            const float dur = 0.065f;
            int n = (int)(sr * dur);
            float[] data = new float[n];
            var rnd = new System.Random(101);
            float prevNoise = 0f;

            for (int i = 0; i < n; i++)
            {
                float t = (float)i / sr;
                float raw = (float)rnd.NextDouble() * 2f - 1f;
                float crunch = (raw - prevNoise) * 0.5f; // Лёгкий high-pass для эффекта снежного хруста
                prevNoise = raw;

                float snowEnv = Mathf.Exp(-t * 58f) * Mathf.Clamp01(t / 0.004f);
                float iceEnv = Mathf.Exp(-t * 85f);
                float ice = Mathf.Sin(2f * Mathf.PI * 2150f * t) * 0.32f +
                            Mathf.Sin(2f * Mathf.PI * 3220f * t) * 0.14f;

                data[i] = Mathf.Clamp(crunch * snowEnv * 0.55f + ice * iceEnv * 0.5f, -1f, 1f);
            }

            var clip = AudioClip.Create("Xmas_Click", n, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip CreateXmasCascadeClip()
        {
            // Быстрый восходящий перелив колокольчиков / челесты
            const int sr = 44100;
            const float dur = 0.22f;
            int n = (int)(sr * dur);
            float[] data = new float[n];
            float[] notes = { 1046.50f, 1174.66f, 1318.51f, 1567.98f, 1760.00f }; // ноты C6 D6 E6 G6 A6
            float step = 0.032f;

            for (int i = 0; i < n; i++)
            {
                float t = (float)i / sr;
                float sample = 0f;
                for (int k = 0; k < notes.Length; k++)
                {
                    float nt = t - k * step;
                    if (nt < 0f) continue;
                    float env = Mathf.Exp(-nt * 22f) * Mathf.Clamp01(nt / 0.004f);
                    sample += BellTone(notes[k], nt) * env * 0.22f;
                }
                data[i] = Mathf.Clamp(sample, -1f, 1f);
            }

            var clip = AudioClip.Create("Xmas_Cascade", n, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip CreateXmasFlagClip()
        {
            // Звонкий одиночный бубенчик (sleigh bell)
            const int sr = 44100;
            const float dur = 0.16f;
            int n = (int)(sr * dur);
            float[] data = new float[n];
            var rnd = new System.Random(2026);
            float prev = 0f;

            for (int i = 0; i < n; i++)
            {
                float t = (float)i / sr;
                float raw = (float)rnd.NextDouble() * 2f - 1f;
                float hp = (raw - prev) * 0.45f;
                prev = raw;
                float env = Mathf.Exp(-t * 24f) * Mathf.Clamp01(t / 0.003f);
                data[i] = Mathf.Clamp(SleighBellShimmer(t, hp) * env * 0.42f, -1f, 1f);
            }

            var clip = AudioClip.Create("Xmas_Flag", n, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip CreateXmasUnflagClip()
        {
            // Мягкое снятие флажка — тихий нисходящий стеклянный щелчок
            const int sr = 44100;
            const float dur = 0.09f;
            int n = (int)(sr * dur);
            float[] data = new float[n];

            for (int i = 0; i < n; i++)
            {
                float t = (float)i / sr;
                float freq = Mathf.Lerp(1580f, 920f, t / dur);
                float env = Mathf.Exp(-t * 48f) * Mathf.Clamp01(t / 0.004f);
                data[i] = Mathf.Sin(2f * Mathf.PI * freq * t) * env * 0.38f;
            }

            var clip = AudioClip.Create("Xmas_Unflag", n, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip CreateXmasExplosionClip()
        {
            // Хлопок петарды / лопнувшего ёлочного шара: басовый «бум» + рассыпной звон стекла
            const int sr = 44100;
            const float dur = 0.85f;
            int n = (int)(sr * dur);
            float[] data = new float[n];
            var rnd = new System.Random(1225);

            float[] shards = { 2489f, 3136f, 3729f, 4435f, 2093f, 2960f };
            float[] shardStarts = { 0.04f, 0.08f, 0.13f, 0.17f, 0.23f, 0.29f };

            for (int i = 0; i < n; i++)
            {
                float t = (float)i / sr;
                float bassEnv = Mathf.Exp(-t * 6.5f);
                float subBass = Mathf.Sin(2f * Mathf.PI * Mathf.Lerp(135f, 38f, t / dur) * t) * bassEnv * 0.58f;
                float popNoise = ((float)rnd.NextDouble() * 2f - 1f) * Mathf.Exp(-t * 16f) * 0.45f;

                float glass = 0f;
                for (int k = 0; k < shards.Length; k++)
                {
                    float st = t - shardStarts[k];
                    if (st < 0f) continue;
                    glass += Mathf.Sin(2f * Mathf.PI * shards[k] * st) * Mathf.Exp(-st * 18f) * 0.11f;
                }

                data[i] = Mathf.Clamp(subBass + popNoise + glass, -1f, 1f);
            }

            var clip = AudioClip.Create("Xmas_Explosion", n, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip CreateXmasVictoryClip()
        {
            // Узнаваемый уютный мотив Jingle Bells на музыкальной шкатулке / колокольчиках:
            // ноты E5 E5 E5 | E5 E5 E5 | E5 G5 C5 D5 E5
            const int sr = 44100;
            const float dur = 2.05f;
            int n = (int)(sr * dur);
            float[] data = new float[n];

            float[] freqs =
            {
                659.25f, 659.25f, 659.25f,
                659.25f, 659.25f, 659.25f,
                659.25f, 783.99f, 523.25f, 587.33f, 659.25f
            };
            float[] starts =
            {
                0.00f, 0.16f, 0.32f,
                0.60f, 0.76f, 0.92f,
                1.20f, 1.36f, 1.52f, 1.66f, 1.78f
            };

            for (int i = 0; i < n; i++)
            {
                float t = (float)i / sr;
                float sample = 0f;
                for (int k = 0; k < freqs.Length; k++)
                {
                    float nt = t - starts[k];
                    if (nt < 0f) continue;
                    float decay = (k == freqs.Length - 1) ? 4.2f : 9.5f;
                    float env = Mathf.Exp(-nt * decay) * Mathf.Clamp01(nt / 0.006f);
                    sample += BellTone(freqs[k], nt) * env * 0.28f;
                }
                data[i] = Mathf.Clamp(sample, -1f, 1f);
            }

            var clip = AudioClip.Create("Xmas_Victory", n, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip CreateXmasTimerTickClip()
        {
            // Очень тихий хрустальный звон маятника
            const int sr = 44100;
            const float dur = 0.045f;
            int n = (int)(sr * dur);
            float[] data = new float[n];

            for (int i = 0; i < n; i++)
            {
                float t = (float)i / sr;
                float env = Mathf.Exp(-t * 115f) * Mathf.Clamp01(t / 0.002f);
                float wave = Mathf.Sin(2f * Mathf.PI * 2400f * t) * 0.65f +
                             Mathf.Sin(2f * Mathf.PI * 3600f * t) * 0.35f;
                data[i] = wave * env * 0.26f;
            }

            var clip = AudioClip.Create("Xmas_Tick", n, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip CreateXmasHintClip()
        {
            // Волшебный звон звёздочки: две высокие ноты челесты
            const int sr = 44100;
            const float dur = 0.28f;
            int n = (int)(sr * dur);
            float[] data = new float[n];
            float[] notes = { 1318.51f, 1975.53f }; // ноты E6 -> B6
            float[] starts = { 0f, 0.09f };

            for (int i = 0; i < n; i++)
            {
                float t = (float)i / sr;
                float sample = 0f;
                for (int k = 0; k < notes.Length; k++)
                {
                    float nt = t - starts[k];
                    if (nt < 0f) continue;
                    float env = Mathf.Exp(-nt * 16f) * Mathf.Clamp01(nt / 0.005f);
                    sample += BellTone(notes[k], nt) * env * 0.32f;
                }
                data[i] = Mathf.Clamp(sample, -1f, 1f);
            }

            var clip = AudioClip.Create("Xmas_Hint", n, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip CreateXmasBonusClip()
        {
            // Искрящееся арпеджио музыкальной шкатулки: E5 G#5 B5 E6
            const int sr = 44100;
            const float dur = 0.36f;
            int n = (int)(sr * dur);
            float[] data = new float[n];
            float[] notes = { 659.25f, 830.61f, 987.77f, 1318.51f };
            float step = 0.065f;

            for (int i = 0; i < n; i++)
            {
                float t = (float)i / sr;
                float sample = 0f;
                for (int k = 0; k < notes.Length; k++)
                {
                    float nt = t - k * step;
                    if (nt < 0f) continue;
                    float env = Mathf.Exp(-nt * 14f) * Mathf.Clamp01(nt / 0.004f);
                    sample += BellTone(notes[k], nt) * env * 0.25f;
                }
                data[i] = Mathf.Clamp(sample, -1f, 1f);
            }

            var clip = AudioClip.Create("Xmas_Bonus", n, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip CreateXmasShieldBreakClip()
        {
            // Треск льда и рассыпающаяся сосулька
            const int sr = 44100;
            const float dur = 0.38f;
            int n = (int)(sr * dur);
            float[] data = new float[n];
            var rnd = new System.Random(777);

            for (int i = 0; i < n; i++)
            {
                float t = (float)i / sr;
                float freq = Mathf.Lerp(2300f, 680f, t / dur);
                float env = Mathf.Exp(-t * 8.5f);
                float crackle = ((float)rnd.NextDouble() * 2f - 1f) * Mathf.Exp(-t * 20f) * 0.38f;
                float ice = BellTone(freq, t) * env * 0.36f;
                data[i] = Mathf.Clamp(ice + crackle, -1f, 1f);
            }

            var clip = AudioClip.Create("Xmas_ShieldBreak", n, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip CreateXmasScannerClip()
        {
            // Морозное искрящееся сканирование
            const int sr = 44100;
            const float dur = 0.24f;
            int n = (int)(sr * dur);
            float[] data = new float[n];

            for (int i = 0; i < n; i++)
            {
                float t = (float)i / sr;
                float freq = Mathf.Lerp(1400f, 2600f, t / dur) + Mathf.Sin(2f * Mathf.PI * 28f * t) * 45f;
                float env = Mathf.Exp(-t * 12f) * Mathf.Clamp01(t / 0.01f);
                data[i] = BellTone(freq, t) * env * 0.38f;
            }

            var clip = AudioClip.Create("Xmas_Scanner", n, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip CreateXmasExitFoundClip()
        {
            // Торжественные куранты: G4 C5 E5 G5 C6
            const int sr = 44100;
            const float dur = 1.25f;
            int n = (int)(sr * dur);
            float[] data = new float[n];
            float[] notes = { 392.00f, 523.25f, 659.25f, 783.99f, 1046.50f };
            float step = 0.16f;

            for (int i = 0; i < n; i++)
            {
                float t = (float)i / sr;
                float sample = 0f;
                for (int k = 0; k < notes.Length; k++)
                {
                    float nt = t - k * step;
                    if (nt < 0f) continue;
                    float decay = (k == notes.Length - 1) ? 3.0f : 6.2f;
                    float env = Mathf.Exp(-nt * decay) * Mathf.Clamp01(nt / 0.008f);
                    float chime = Mathf.Sin(2f * Mathf.PI * notes[k] * nt) * 0.55f +
                                  Mathf.Sin(2f * Mathf.PI * notes[k] * 2.0f * nt) * 0.25f +
                                  Mathf.Sin(2f * Mathf.PI * notes[k] * 2.756f * nt) * 0.12f; // Характерный колокольный обертон курантов
                    sample += chime * env * 0.28f;
                }
                data[i] = Mathf.Clamp(sample, -1f, 1f);
            }

            var clip = AudioClip.Create("Xmas_ExitFound", n, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
