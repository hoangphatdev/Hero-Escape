using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    private const int SfxPoolSize = 8;

    [Header("References")]
    [SerializeField] private PlayerSkillController _playerSkillController;
    [SerializeField] private PlayerController _playerController;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource _sfxSource;
    [SerializeField] private AudioSource _musicSource;
    [SerializeField] private AudioSource _loopSfxSource;

    [Header("Mix")]
    [SerializeField, Range(0f, 1f)] private float _sfxVolume = 0.7f;
    [SerializeField, Range(0f, 1f)] private float _musicVolume = 0.18f;
    [SerializeField, Range(0f, 1f)] private float _loopSfxVolumeScale = 0.8f;

    [Header("Music & Loops")]
    [SerializeField] private AudioClip _musicClip;
    [SerializeField] private AudioClip _runClip;

    [Header("Player SFX")]
    [SerializeField] private AudioClip _attackClip;
    [SerializeField] private AudioClip _fireballClip;
    [SerializeField] private AudioClip _frostNovaClip;
    [SerializeField] private AudioClip _whooshClip;

    [Header("Combat SFX")]
    [SerializeField] private AudioClip _hitClip;
    [SerializeField] private AudioClip _hurtClip;
    [SerializeField] private AudioClip _explosionClip;

    [Header("Pickup & Progress SFX")]
    [SerializeField] private AudioClip _coinClip;
    [SerializeField] private AudioClip _healClip;
    [SerializeField] private AudioClip _levelUpClip;

    [Header("UI SFX")]
    [SerializeField] private AudioClip _uiClickClip;

    private AudioSource[] _sfxPool;
    private int _nextSfxIndex;
    private bool _musicPaused;
    private string _lastPlayedSfx;

    public bool MusicPaused => _musicPaused;
    public AudioClip MusicClip => _musicClip;
    public string LastPlayedSfx => _lastPlayedSfx;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticState()
    {
        Instance = null;
    }

    private void Awake()
    {
        if (_playerSkillController == null)
        {
            _playerSkillController = FindAnyObjectByType<PlayerSkillController>();
        }

        if (_playerController == null)
        {
            _playerController = FindAnyObjectByType<PlayerController>();
        }

        Instance = this;
        _sfxVolume = GameSettings.SfxVolume;
        _musicVolume = GameSettings.MusicVolume;
        GameSettings.Apply();
        EnsureSources();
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

    private void OnEnable()
    {
        if (_playerSkillController != null)
        {
            _playerSkillController.OnSkillCast += HandleSkillCast;
        }

        if (_playerController != null)
        {
            _playerController.OnMoveExecuted += HandleMoveExecuted;
            _playerController.OnMoveStopped += HandleMoveStopped;
        }
    }

    private void OnDisable()
    {
        if (_playerSkillController != null)
        {
            _playerSkillController.OnSkillCast -= HandleSkillCast;
        }

        if (_playerController != null)
        {
            _playerController.OnMoveExecuted -= HandleMoveExecuted;
            _playerController.OnMoveStopped -= HandleMoveStopped;
        }
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnStateChanged -= HandleStateChanged;
            GameManager.Instance.OnVictory -= HandleVictory;
        }

        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void PlaySfx(string name, AudioClip clip, float volumeScale = 1f, float pitch = 1f)
    {
        _lastPlayedSfx = name;

        if (clip == null)
        {
            return;
        }

        AudioSource source = NextSfxSource();
        if (source == null)
        {
            return;
        }

        source.pitch = Mathf.Max(0.1f, pitch);
        source.PlayOneShot(clip, Mathf.Clamp01(volumeScale));
    }

    private AudioSource NextSfxSource()
    {
        if (_sfxPool == null || _sfxPool.Length == 0)
        {
            return _sfxSource;
        }

        AudioSource fallback = null;
        int count = _sfxPool.Length;
        for (int i = 0; i < count; i++)
        {
            int index = (_nextSfxIndex + i) % count;
            AudioSource candidate = _sfxPool[index];
            if (candidate == null)
            {
                continue;
            }

            if (fallback == null)
            {
                fallback = candidate;
            }

            if (!candidate.isPlaying)
            {
                _nextSfxIndex = (index + 1) % count;
                return candidate;
            }
        }

        _nextSfxIndex = (_nextSfxIndex + 1) % count;
        return fallback != null ? fallback : _sfxSource;
    }

    private static float RandomPitch(float min, float max)
    {
        return Random.Range(min, max);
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

    private void PlayLoopSfx(AudioClip clip)
    {
        if (_loopSfxSource == null || clip == null)
        {
            return;
        }

        if (_loopSfxSource.isPlaying && _loopSfxSource.clip == clip)
        {
            return;
        }

        _loopSfxSource.clip = clip;
        _loopSfxSource.loop = true;
        _loopSfxSource.volume = _sfxVolume * _loopSfxVolumeScale;
        _loopSfxSource.Play();
    }

    private void StopLoopSfx()
    {
        if (_loopSfxSource != null && _loopSfxSource.isPlaying)
        {
            _loopSfxSource.Stop();
        }
    }

    private void HandleSkillCast(int skillIndex, SkillDataSO skill)
    {
        if (skill == null)
        {
            return;
        }

        switch (skill.skillType)
        {
            case SkillType.AttachedMelee:
                PlayAttack();
                break;
            case SkillType.DashAttack:
                PlayDash();
                break;
            case SkillType.AoeBurst:
                PlayFrostNova();
                break;
            case SkillType.Projectile:
                PlayFireball();
                break;
            case SkillType.DotZone:
                PlayDotZone();
                break;
            case SkillType.ParryShield:
                PlayShield();
                break;
        }
    }

    private void HandleMoveExecuted()
    {
        PlayRun();
    }

    private void HandleMoveStopped()
    {
        StopLoopSfx();
    }

    public void SetSfxVolume(float volume)
    {
        _sfxVolume = Mathf.Clamp01(volume);
        ApplySfxVolume();
    }

    public void SetMusicVolume(float volume)
    {
        _musicVolume = Mathf.Clamp01(volume);
        if (_musicSource != null)
        {
            _musicSource.volume = _musicVolume;
        }
    }

    private void ApplySfxVolume()
    {
        if (_sfxPool != null)
        {
            for (int i = 0; i < _sfxPool.Length; i++)
            {
                if (_sfxPool[i] != null)
                {
                    _sfxPool[i].volume = _sfxVolume;
                }
            }
        }
        else if (_sfxSource != null)
        {
            _sfxSource.volume = _sfxVolume;
        }

        if (_loopSfxSource != null)
        {
            _loopSfxSource.volume = _sfxVolume * _loopSfxVolumeScale;
        }
    }

    // -- Movement & basic actions
    public void PlayRun() => PlayLoopSfx(_runClip);
    public void PlayJump() => PlaySfx("Jump", _whooshClip, 0.35f, 1.35f);
    public void PlayLanding() => PlaySfx("Landing", _whooshClip, 0.45f, 0.8f);
    public void PlayAttack() => PlaySfx("Attack", _attackClip, 0.9f, RandomPitch(0.97f, 1.03f));
    public void PlayDash() => PlaySfx("Dash", _whooshClip, 0.75f, 1.1f);
    public void PlayHurt() => PlaySfx("Hurt", _hurtClip, 0.9f);
    public void PlayPlayerDeath() => PlaySfx("PlayerDeath", _hurtClip, 0.95f, 0.7f);
    public void PlayHit() => PlaySfx("Hit", _hitClip, 0.85f, RandomPitch(0.95f, 1.05f));
    public void PlayUltimate() => PlaySfx("Ultimate", _frostNovaClip, 0.9f);
    public void PlaySkillDenied() => PlaySfx("SkillDenied", _uiClickClip, 0.22f, 0.65f);

    // -- Skills
    public void PlayFireball() => PlaySfx("Fireball", _fireballClip, 0.8f);
    public void PlayFrostNova() => PlaySfx("FrostNova", _frostNovaClip, 0.85f);
    public void PlayDotZone() => PlaySfx("DotZone", _fireballClip, 0.7f, 0.92f);
    public void PlayShield() => PlaySfx("Shield", _whooshClip, 0.55f, 1.25f);
    public void PlayParry() => PlaySfx("Parry", _hitClip, 0.9f, 1.15f);
    public void PlayExplosion(float volumeScale = 0.8f) => PlaySfx("Explosion", _explosionClip, volumeScale, RandomPitch(0.92f, 1.05f));

    // -- Enemies
    public void PlayEnemyAttack() => PlaySfx("EnemyAttack", _whooshClip, 0.5f, 0.8f);
    public void PlayEnemyCharge() => PlaySfx("EnemyCharge", _whooshClip, 0.9f, 0.65f);
    public void PlayEnemyThrow() => PlaySfx("EnemyThrow", _whooshClip, 0.7f, 0.9f);
    public void PlayEnemyDeath() => PlaySfx("EnemyDeath", _explosionClip, 0.85f, RandomPitch(0.9f, 1f));
    public void PlaySlimeHop() => PlaySfx("SlimeHop", _whooshClip, 0.25f, 1.5f);
    public void PlayRockImpact() => PlaySfx("RockImpact", _explosionClip, 0.45f, 1.1f);
    public void PlayBossWindup() => PlaySfx("BossWindup", _whooshClip, 0.65f, 0.6f);
    public void PlayBossPhase() => PlaySfx("BossPhase", _explosionClip, 0.95f, 0.75f);

    // -- Pickups & progression
    public void PlayCoin() => PlaySfx("Coin", _coinClip, 0.75f, RandomPitch(0.97f, 1.04f));
    public void PlayHealth() => PlaySfx("Health", _healClip, 0.8f);
    public void PlayKey() => PlaySfx("Key", _levelUpClip, 0.85f);
    public void PlayCheckpoint() => PlaySfx("Checkpoint", _healClip, 0.55f, 1.1f);
    public void PlayLocked() => PlaySfx("Locked", _uiClickClip, 0.9f, 0.6f);
    public void PlayVictory() => PlaySfx("Victory", _levelUpClip, 0.95f);
    public void PlayLevelUp() => PlaySfx("LevelUp", _levelUpClip, 0.9f);
    public void PlayDoorOpen() => PlaySfx("DoorOpen", _whooshClip, 0.6f, 0.85f);

    // -- UI
    public void PlayUiClick() => PlaySfx("UiClick", _uiClickClip, 0.65f, RandomPitch(0.97f, 1.03f));
    public void PlayUiHover() => PlaySfx("UiHover", _uiClickClip, 0.25f, 1.15f);
    public void PlayUiDenied() => PlaySfx("UiDenied", _uiClickClip, 0.7f, 0.55f);
    public void PlayUiWhoosh() => PlaySfx("UiWhoosh", _whooshClip, 0.5f);

    private void HandleStateChanged(GameManager.GameState state)
    {
        if (state == GameManager.GameState.Paused)
        {
            if (_musicSource != null)
            {
                _musicSource.Pause();
            }

            if (_loopSfxSource != null)
            {
                _loopSfxSource.Pause();
            }

            _musicPaused = true;
            PlayUiWhoosh();
        }
        else if (state == GameManager.GameState.Playing)
        {
            if (_musicSource != null)
            {
                _musicSource.UnPause();
            }

            if (_loopSfxSource != null)
            {
                _loopSfxSource.UnPause();
            }

            if (_musicPaused)
            {
                PlayUiWhoosh();
            }

            _musicPaused = false;
        }
        else if (state == GameManager.GameState.Victory)
        {
            if (_musicSource != null)
            {
                _musicSource.Stop();
            }

            StopLoopSfx();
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
        _sfxSource.spatialBlend = 0f;
        _sfxSource.volume = _sfxVolume;

        if (_musicSource == null)
        {
            _musicSource = gameObject.AddComponent<AudioSource>();
        }

        _musicSource.playOnAwake = false;
        _musicSource.loop = true;
        _musicSource.spatialBlend = 0f;
        _musicSource.volume = _musicVolume;

        if (_loopSfxSource == null)
        {
            _loopSfxSource = gameObject.AddComponent<AudioSource>();
        }

        _loopSfxSource.playOnAwake = false;
        _loopSfxSource.loop = true;
        _loopSfxSource.spatialBlend = 0f;
        _loopSfxSource.volume = _sfxVolume * _loopSfxVolumeScale;

        _sfxPool = new AudioSource[SfxPoolSize];
        _sfxPool[0] = _sfxSource;
        for (int i = 1; i < SfxPoolSize; i++)
        {
            AudioSource extra = gameObject.AddComponent<AudioSource>();
            extra.playOnAwake = false;
            extra.spatialBlend = 0f;
            extra.volume = _sfxVolume;
            _sfxPool[i] = extra;
        }

        _nextSfxIndex = 0;
    }
}
