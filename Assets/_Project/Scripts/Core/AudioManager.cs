using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }
    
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

    [Header("Custom Clips")]
    [SerializeField] private AudioClip _attackClip;
    [SerializeField] private AudioClip _runClip;
    [SerializeField] private AudioClip _musicClip;
    [SerializeField]private AudioClip _hitClip;

    private AudioClip _jumpClip;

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

    private bool _musicPaused;
    private string _lastPlayedSfx;

    public bool MusicPaused => _musicPaused;
    public AudioClip MusicClip => _musicClip;

    public string LastPlayedSfx => _lastPlayedSfx;

    private void Awake()
    {
        if(_playerSkillController == null)
        {
            _playerSkillController = FindAnyObjectByType<PlayerSkillController>();
        }

        if(_playerController == null)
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
        if(_playerSkillController != null)
        {
            _playerSkillController.OnBasicSlashPerformed += HandleAttackExecuted;
        }

        if(_playerController != null)
        {
            _playerController.OnMoveExecuted += HandleMoveExecuted;
            _playerController.OnMoveStopped += HandleMoveStopped;
        }
    }

    private void OnDisable()
    {
        if(_playerSkillController != null)
        {
            _playerSkillController.OnBasicSlashPerformed -= HandleAttackExecuted;
        }

        if(_playerController != null)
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

    private void PlaySfx(string name, AudioClip clip)
    {
        _lastPlayedSfx = name;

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

    private void PlayLoopSfx(AudioClip clip)
    {
        if(_loopSfxSource == null || clip == null) return;
        if(_loopSfxSource.isPlaying && _loopSfxSource.clip == clip) return;

        _loopSfxSource.clip = clip;
        _loopSfxSource.loop = true;
        _loopSfxSource.Play(); 
    }

    private void StopLoopSfx()
    {
        if(_loopSfxSource != null && _loopSfxSource.isPlaying)
        {
            _loopSfxSource.Stop();
        }
    }

    private void HandleAttackExecuted()
    {
        PlayAttack();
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

    public void PlayRun() => PlayLoopSfx(_runClip);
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
}
