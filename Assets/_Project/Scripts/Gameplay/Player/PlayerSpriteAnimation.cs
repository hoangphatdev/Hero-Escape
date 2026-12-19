using UnityEngine;

/// <summary>
/// Đổi sprite của Player theo 4 trạng thái: Idle, Run, Attack, Hurt.
/// Ưu tiên Hurt > Attack > Run/Idle; không ảnh hưởng collider hay vật lý.
/// </summary>
public class PlayerSpriteAnimation : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private Rigidbody2D _rigidbody;
    [SerializeField] private PlayerHealth _playerHealth;
    [SerializeField] private PlayerCombat _playerCombat;

    [Header("Frames")]
    [SerializeField] private Sprite[] _idleFrames;
    [SerializeField] private Sprite[] _runFrames;
    [SerializeField] private Sprite[] _attackFrames;
    [SerializeField] private Sprite[] _hurtFrames;

    [Header("Timing")]
    [SerializeField] private float _idleFps = 8f;
    [SerializeField] private float _runFps = 14f;
    [SerializeField] private float _attackFps = 14f;
    [SerializeField] private float _hurtFps = 10f;

    [Header("Detection")]
    [SerializeField] private float _runSpeedThreshold = 0.5f;

    private enum AnimState
    {
        Idle,
        Run,
        Attack,
        Hurt
    }

    private AnimState _state = AnimState.Idle;
    private Sprite[] _frames;
    private int _frameIndex;
    private float _frameTimer;
    private float _attackUntil;
    private float _hurtUntil;
    private int _lastHealth;

    private void Awake()
    {
        if (_spriteRenderer == null)
        {
            _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        if (_rigidbody == null)
        {
            _rigidbody = GetComponent<Rigidbody2D>();
        }

        if (_playerHealth == null)
        {
            _playerHealth = GetComponent<PlayerHealth>();
        }

        if (_playerCombat == null)
        {
            _playerCombat = GetComponent<PlayerCombat>();
        }
    }

    private void OnEnable()
    {
        if (_playerHealth != null)
        {
            _lastHealth = _playerHealth.CurrentHealth;
            _playerHealth.OnHealthChanged += HandleHealthChanged;
        }

        if (_playerCombat != null)
        {
            _playerCombat.OnAttackExecuted += HandleAttackExecuted;
        }

        _attackUntil = 0f;
        _hurtUntil = 0f;
        PlayState(AnimState.Idle);
    }

    private void OnDisable()
    {
        if (_playerHealth != null)
        {
            _playerHealth.OnHealthChanged -= HandleHealthChanged;
        }

        if (_playerCombat != null)
        {
            _playerCombat.OnAttackExecuted -= HandleAttackExecuted;
        }
    }

    private void Update()
    {
        if (_spriteRenderer == null)
        {
            return;
        }

        float now = Time.time;
        AnimState desired;

        if (now < _hurtUntil && HasFrames(_hurtFrames))
        {
            desired = AnimState.Hurt;
        }
        else if (now < _attackUntil && HasFrames(_attackFrames))
        {
            desired = AnimState.Attack;
        }
        else if (_rigidbody != null && Mathf.Abs(_rigidbody.linearVelocity.x) > _runSpeedThreshold && HasFrames(_runFrames))
        {
            desired = AnimState.Run;
        }
        else
        {
            desired = AnimState.Idle;
        }

        if (desired != _state)
        {
            PlayState(desired);
        }

        AdvanceFrame(GetFps(_state));
    }

    private void HandleAttackExecuted()
    {
        if (!HasFrames(_attackFrames))
        {
            return;
        }

        _attackUntil = Time.time + _attackFrames.Length / Mathf.Max(_attackFps, 0.01f);
        PlayState(AnimState.Attack);
    }

    private void HandleHealthChanged(int currentHealth, int maxHealth)
    {
        if (currentHealth < _lastHealth && HasFrames(_hurtFrames))
        {
            _hurtUntil = Time.time + _hurtFrames.Length / Mathf.Max(_hurtFps, 0.01f);
            PlayState(AnimState.Hurt);
        }

        _lastHealth = currentHealth;
    }

    private void PlayState(AnimState state)
    {
        _state = state;
        _frames = GetFrames(state);
        _frameIndex = 0;
        _frameTimer = 0f;
        ApplyFrame();
    }

    private void AdvanceFrame(float fps)
    {
        if (!HasFrames(_frames))
        {
            return;
        }

        _frameTimer += Time.deltaTime * Mathf.Max(fps, 0.01f);
        int index = Mathf.FloorToInt(_frameTimer) % _frames.Length;

        if (index == _frameIndex)
        {
            return;
        }

        _frameIndex = index;
        ApplyFrame();
    }

    private void ApplyFrame()
    {
        if (_spriteRenderer != null && HasFrames(_frames))
        {
            _spriteRenderer.sprite = _frames[_frameIndex];
        }
    }

    private Sprite[] GetFrames(AnimState state)
    {
        switch (state)
        {
            case AnimState.Run: return _runFrames;
            case AnimState.Attack: return _attackFrames;
            case AnimState.Hurt: return _hurtFrames;
            default: return _idleFrames;
        }
    }

    private float GetFps(AnimState state)
    {
        switch (state)
        {
            case AnimState.Run: return _runFps;
            case AnimState.Attack: return _attackFps;
            case AnimState.Hurt: return _hurtFps;
            default: return _idleFps;
        }
    }

    private static bool HasFrames(Sprite[] frames)
    {
        return frames != null && frames.Length > 0;
    }
}
