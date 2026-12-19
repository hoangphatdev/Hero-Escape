using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    private enum Waveform
    {
        Sine,
        Square,
        Triangle,
        Saw
    }

    [Header("Sources")]
    [SerializeField] private AudioSource _sfxSource;
    [SerializeField] private AudioSource _musicSource;

    [Header("Mix")]
    [SerializeField, Range(0f, 1f)] private float _sfxVolume = 0.7f;
    [SerializeField, Range(0f, 1f)] private float _musicVolume = 0.18f;

    private const int SampleRate = 44100;

    private readonly List<AudioClip> _clips = new List<AudioClip>();
    private readonly Dictionary<string, int> _playCounts = new Dictionary<string, int>();

    private AudioClip _jumpClip;
    private AudioClip _attackClip;
    private AudioClip _hitClip;
    private AudioClip _hurtClip;
    private AudioClip _dashClip;
    private AudioClip _ultimateClip;
    private AudioClip _coinClip;
    private AudioClip _healthClip;
    private AudioClip _keyClip;
    private AudioClip _checkpointClip;
    private AudioClip _lockedClip;
    private AudioClip _victoryClip;
    private AudioClip _landingClip;
    private AudioClip _musicClip;

    private bool _musicPaused;
    private string _lastPlayedSfx;

    public static AudioManager Instance { get; private set; }

    public bool MusicPaused => _musicPaused;
    public AudioClip MusicClip => _musicClip;
    public int SfxClipCount => _clips.Count - 1;
    public string LastPlayedSfx => _lastPlayedSfx;

    public int GetPlayCount(string sfxName)
    {
        return _playCounts.TryGetValue(sfxName, out int count) ? count : 0;
    }

    private void Awake()
    {
        Instance = this;
        _sfxVolume = GameSettings.SfxVolume;
        _musicVolume = GameSettings.MusicVolume;
        GameSettings.Apply();
        EnsureSources();
        GenerateClips();
    }

    public void SetSfxVolume(float volume)
    {
        _sfxVolume = Mathf.Clamp01(volume);
        if (_sfxSource != null)
        {
            _sfxSource.volume = _sfxVolume;
        }
    }

    public void SetMusicVolume(float volume)
    {
        _musicVolume = Mathf.Clamp01(volume);
        if (_musicSource != null)
        {
            _musicSource.volume = _musicVolume;
        }
    }

    private void Start()
    {
        PlayMusic();

        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnStateChanged += HandleStateChanged;
            GameManager.Instance.OnVictory += HandleVictory;
        }
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnStateChanged -= HandleStateChanged;
            GameManager.Instance.OnVictory -= HandleVictory;
        }

        for (int i = 0; i < _clips.Count; i++)
        {
            if (_clips[i] != null)
            {
                Destroy(_clips[i]);
            }
        }

        _clips.Clear();

        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void PlayJump() => PlaySfx("Jump", _jumpClip);
    public void PlayAttack() => PlaySfx("Attack", _attackClip);
    public void PlayHit() => PlaySfx("Hit", _hitClip);
    public void PlayHurt() => PlaySfx("Hurt", _hurtClip);
    public void PlayDash() => PlaySfx("Dash", _dashClip);
    public void PlayUltimate() => PlaySfx("Ultimate", _ultimateClip);
    public void PlayCoin() => PlaySfx("Coin", _coinClip);
    public void PlayHealth() => PlaySfx("Health", _healthClip);
    public void PlayKey() => PlaySfx("Key", _keyClip);
    public void PlayCheckpoint() => PlaySfx("Checkpoint", _checkpointClip);
    public void PlayLocked() => PlaySfx("Locked", _lockedClip);
    public void PlayVictory() => PlaySfx("Victory", _victoryClip);
    public void PlayLanding() => PlaySfx("Landing", _landingClip);

    private void PlaySfx(string name, AudioClip clip)
    {
        _lastPlayedSfx = name;
        _playCounts[name] = GetPlayCount(name) + 1;

        if (_sfxSource != null && clip != null)
        {
            _sfxSource.PlayOneShot(clip);
        }
    }

    private void PlayMusic()
    {
        if (_musicSource == null || _musicClip == null)
        {
            return;
        }

        _musicSource.clip = _musicClip;
        _musicSource.loop = true;
        _musicSource.volume = _musicVolume;
        _musicSource.Play();
        _musicPaused = false;
    }

    private void HandleStateChanged(GameManager.GameState state)
    {
        if (_musicSource == null)
        {
            return;
        }

        if (state == GameManager.GameState.Paused)
        {
            _musicSource.Pause();
            _musicPaused = true;
        }
        else if (state == GameManager.GameState.Playing)
        {
            _musicSource.UnPause();
            _musicPaused = false;
        }
        else if (state == GameManager.GameState.Victory)
        {
            _musicSource.Stop();
            _musicPaused = false;
        }
    }

    private void HandleVictory()
    {
        PlayVictory();
    }

    private void EnsureSources()
    {
        if (_sfxSource == null)
        {
            _sfxSource = gameObject.AddComponent<AudioSource>();
        }

        _sfxSource.playOnAwake = false;
        _sfxSource.volume = _sfxVolume;

        if (_musicSource == null)
        {
            _musicSource = gameObject.AddComponent<AudioSource>();
        }

        _musicSource.playOnAwake = false;
        _musicSource.loop = true;
        _musicSource.volume = _musicVolume;
    }

    private void GenerateClips()
    {
        _jumpClip = CreateTone("Jump", 0.14f, 420f, 760f, Waveform.Square, 0.3f, 18f);
        _attackClip = CreateNoiseSweep("Attack", 0.1f, 0.5f, 40f);
        _hitClip = CreateHit("Hit", 0.12f);
        _hurtClip = CreateTone("Hurt", 0.22f, 320f, 90f, Waveform.Saw, 0.35f, 10f);
        _dashClip = CreateNoiseSweep("Dash", 0.18f, 0.35f, 12f);
        _ultimateClip = CreateArpeggio("Ultimate", new[] { 523.25f, 659.25f, 783.99f, 1046.5f }, 0.09f, 0.3f);
        _coinClip = CreateArpeggio("Coin", new[] { 987.77f, 1318.5f }, 0.07f, 0.28f);
        _healthClip = CreateArpeggio("Health", new[] { 523.25f, 659.25f, 783.99f }, 0.08f, 0.28f);
        _keyClip = CreateArpeggio("Key", new[] { 783.99f, 987.77f, 1318.5f }, 0.09f, 0.28f);
        _checkpointClip = CreateArpeggio("Checkpoint", new[] { 392f, 523.25f, 659.25f }, 0.12f, 0.28f);
        _lockedClip = CreateTone("Locked", 0.2f, 160f, 120f, Waveform.Square, 0.25f, 8f);
        _victoryClip = CreateArpeggio("Victory", new[] { 523.25f, 659.25f, 783.99f, 1046.5f, 1318.5f }, 0.12f, 0.32f);
        _landingClip = CreateTone("Landing", 0.08f, 140f, 70f, Waveform.Triangle, 0.28f, 25f);
        _musicClip = CreateMusic();
    }

    private AudioClip CreateTone(string name, float duration, float startFrequency, float endFrequency, Waveform waveform, float volume, float decay)
    {
        int length = Mathf.Max(1, Mathf.CeilToInt(duration * SampleRate));
        float[] data = new float[length];
        double phase = 0;

        for (int i = 0; i < length; i++)
        {
            float t = i / (float)SampleRate;
            float progress = t / duration;
            float frequency = Mathf.Lerp(startFrequency, endFrequency, progress);
            phase += frequency / SampleRate;

            float envelope = Mathf.Exp(-t * decay) * Mathf.Min(1f, t * 200f);
            data[i] = SampleWaveform(waveform, phase) * envelope * volume;
        }

        return RegisterClip(name, data);
    }

    private AudioClip CreateNoiseSweep(string name, float duration, float volume, float decay)
    {
        int length = Mathf.Max(1, Mathf.CeilToInt(duration * SampleRate));
        float[] data = new float[length];
        System.Random random = new System.Random(name.GetHashCode());
        float filtered = 0f;

        for (int i = 0; i < length; i++)
        {
            float t = i / (float)SampleRate;
            float noise = (float)random.NextDouble() * 2f - 1f;
            filtered = Mathf.Lerp(filtered, noise, 0.2f);
            float envelope = Mathf.Exp(-t * decay) * Mathf.Min(1f, t * 300f);
            data[i] = filtered * envelope * volume;
        }

        return RegisterClip(name, data);
    }

    private AudioClip CreateHit(string name, float duration)
    {
        int length = Mathf.Max(1, Mathf.CeilToInt(duration * SampleRate));
        float[] data = new float[length];
        System.Random random = new System.Random(name.GetHashCode());
        float filtered = 0f;

        for (int i = 0; i < length; i++)
        {
            float t = i / (float)SampleRate;
            float noise = (float)random.NextDouble() * 2f - 1f;
            filtered = Mathf.Lerp(filtered, noise, 0.35f);
            float envelope = Mathf.Exp(-t * 30f);
            float thump = Mathf.Sin(2f * Mathf.PI * 90f * t) * 0.5f;
            data[i] = (filtered * 0.5f + thump) * envelope * 0.5f;
        }

        return RegisterClip(name, data);
    }

    private AudioClip CreateArpeggio(string name, float[] frequencies, float noteDuration, float volume)
    {
        float duration = noteDuration * frequencies.Length + 0.12f;
        int length = Mathf.Max(1, Mathf.CeilToInt(duration * SampleRate));
        float[] data = new float[length];
        double phase = 0;

        for (int i = 0; i < length; i++)
        {
            float t = i / (float)SampleRate;
            int noteIndex = Mathf.Min(frequencies.Length - 1, Mathf.FloorToInt(t / noteDuration));
            float localTime = t - noteIndex * noteDuration;
            float frequency = frequencies[noteIndex];
            phase += frequency / SampleRate;

            float envelope = Mathf.Exp(-localTime * 9f) * Mathf.Min(1f, localTime * 300f);
            float wave = SampleWaveform(Waveform.Square, phase) * 0.6f + SampleWaveform(Waveform.Sine, phase) * 0.4f;
            data[i] = wave * envelope * volume;
        }

        return RegisterClip(name, data);
    }

    private AudioClip CreateMusic()
    {
        const float bpm = 112f;
        float beat = 60f / bpm;
        const int bars = 8;
        float duration = bars * 4f * beat;
        int length = Mathf.CeilToInt(duration * SampleRate);
        float[] data = new float[length];

        float[] roots = { 110f, 87.31f, 130.81f, 98f };
        float[] leadNotes = { 440f, 523.25f, 587.33f, 659.25f, 783.99f };
        int[] leadPattern = { 0, 2, 1, 3, 2, 4, 3, 1 };

        double bassPhase = 0;
        double leadPhase = 0;
        System.Random random = new System.Random(12345);

        for (int i = 0; i < length; i++)
        {
            float t = i / (float)SampleRate;
            int barIndex = Mathf.FloorToInt(t / (4f * beat)) % bars;
            int chordIndex = (barIndex / 2) % roots.Length;
            float root = roots[chordIndex];

            float eighth = beat * 0.5f;
            int eighthIndex = Mathf.FloorToInt(t / eighth);
            float eighthLocal = t - eighthIndex * eighth;
            float eighthEnvelope = Mathf.Exp(-eighthLocal * 6f);

            float bassFrequency = eighthIndex % 2 == 0 ? root * 0.5f : root;
            bassPhase += bassFrequency / SampleRate;
            float bass = SampleWaveform(Waveform.Triangle, bassPhase) * eighthEnvelope * 0.2f;

            float leadFrequency = leadNotes[leadPattern[eighthIndex % leadPattern.Length]];
            leadPhase += leadFrequency / SampleRate;
            float lead = SampleWaveform(Waveform.Square, leadPhase) * eighthEnvelope * 0.045f;

            float hat = 0f;
            if (eighthIndex % 2 == 1)
            {
                float noise = (float)random.NextDouble() * 2f - 1f;
                hat = noise * Mathf.Exp(-eighthLocal * 40f) * 0.035f;
            }

            float beatLocal = t % beat;
            float kick = Mathf.Sin(2f * Mathf.PI * 55f * beatLocal) * Mathf.Exp(-beatLocal * 18f) * 0.16f;

            data[i] = Mathf.Clamp(bass + lead + hat + kick, -1f, 1f);
        }

        return RegisterClip("Music", data);
    }

    private AudioClip RegisterClip(string name, float[] data)
    {
        AudioClip clip = AudioClip.Create(name, data.Length, 1, SampleRate, false);
        clip.SetData(data, 0);
        _clips.Add(clip);
        return clip;
    }

    private static float SampleWaveform(Waveform waveform, double phase)
    {
        double wrapped = phase - System.Math.Floor(phase);
        switch (waveform)
        {
            case Waveform.Sine:
                return Mathf.Sin((float)(wrapped * Mathf.PI * 2f));
            case Waveform.Square:
                return wrapped < 0.5 ? 1f : -1f;
            case Waveform.Triangle:
                return 1f - 4f * Mathf.Abs((float)wrapped - 0.5f);
            case Waveform.Saw:
                return (float)(wrapped * 2f - 1f);
            default:
                return 0f;
        }
    }
}
