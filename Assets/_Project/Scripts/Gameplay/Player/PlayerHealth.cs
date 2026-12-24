using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerHealth : MonoBehaviour, IDamageable
{
    [Header("Health")]
    [SerializeField] private int _maxHealth = 5;
    [SerializeField] private float _invulnerabilityDuration = 1f;
    [SerializeField] private float _respawnInvulnerability = 1f;
    [SerializeField] private float _flashInterval = 0.1f;

    [Header("Knockback")]
    [SerializeField] private float _knockbackHorizontal = 6f;
    [SerializeField] private float _knockbackVertical = 4f;
    [SerializeField] private float _knockbackControlLockDuration = 0.15f;

    [Header("References")]
    [SerializeField] private SpriteRenderer _spriteRenderer;

    public event Action<int, int> OnHealthChanged;
    public event Action OnDied;

    public int CurrentHealth { get; private set; }
    public int MaxHealth => _maxHealth;
    public bool IsDead { get; private set; }
    public bool IsInvulnerable => Time.time < _invulnerableUntil;

    private Rigidbody2D _rigidbody;
    private PlayerController _playerController;
    private PlayerSkillController _playerSkillController;
    private Vector3 _respawnPosition;
    private float _invulnerableUntil;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _playerController = GetComponent<PlayerController>();
        _playerSkillController = GetComponent<PlayerSkillController>();

        if (_spriteRenderer == null)
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
        }

        _respawnPosition = transform.position;
        CurrentHealth = _maxHealth;
    }

    private void Update()
    {
        if (_spriteRenderer == null)
        {
            return;
        }

        if (Time.time < _invulnerableUntil)
        {
            float interval = Mathf.Max(_flashInterval, 0.01f);
            int blinkStep = Mathf.FloorToInt((_invulnerableUntil - Time.time) / interval);
            _spriteRenderer.enabled = blinkStep % 2 == 0;
        }
        else if (!_spriteRenderer.enabled)
        {
            _spriteRenderer.enabled = true;
        }
    }

    private void OnDisable()
    {
        if (_spriteRenderer != null)
        {
            _spriteRenderer.enabled = true;
        }
    }

    public void TakeDamage(int damageAmount, Vector2 sourcePosition)
    {
        if (IsGameplayBlocked() || IsDead || damageAmount <= 0 || Time.time < _invulnerableUntil)
        {
            return;
        }

        CurrentHealth = Mathf.Max(0, CurrentHealth - damageAmount);
        OnHealthChanged?.Invoke(CurrentHealth, _maxHealth);
        CombatFeedback.Instance?.PlayPlayerHit(transform.position);

        if (CurrentHealth <= 0)
        {
            Die();
            return;
        }

        AudioManager.Instance?.PlayHurt();
        _invulnerableUntil = Time.time + _invulnerabilityDuration;
        ApplyKnockback(sourcePosition);
    }

    public void Heal(int amount)
    {
        if (IsDead || amount <= 0)
        {
            return;
        }

        int newHealth = Mathf.Min(_maxHealth, CurrentHealth + amount);
        if (newHealth == CurrentHealth)
        {
            return;
        }

        CurrentHealth = newHealth;
        OnHealthChanged?.Invoke(CurrentHealth, _maxHealth);
    }

    public void Kill()
    {
        if (IsGameplayBlocked() || IsDead)
        {
            return;
        }

        IsDead = true;
        CurrentHealth = 0;
        AudioManager.Instance?.PlayPlayerDeath();
        OnHealthChanged?.Invoke(CurrentHealth, _maxHealth);
        OnDied?.Invoke();
        Respawn(_respawnPosition);
    }

    public void SetRespawnPoint(Vector3 position)
    {
        _respawnPosition = position;
    }

    // Đặt máu sau khi load save (không kèm hiệu ứng hồi sinh).
    public void RestoreHealth(int health)
    {
        CurrentHealth = Mathf.Clamp(health, 1, _maxHealth);
        OnHealthChanged?.Invoke(CurrentHealth, _maxHealth);
    }

    public void Respawn(Vector3 position)
    {
        transform.position = position;
        IsDead = false;
        CurrentHealth = _maxHealth;
        _invulnerableUntil = Time.time + _respawnInvulnerability;

        if (_rigidbody != null)
        {
            _rigidbody.position = position;
            _rigidbody.linearVelocity = Vector2.zero;
            _rigidbody.angularVelocity = 0f;
        }

        if (_playerController != null)
        {
            _playerController.ResetMovementState();
        }

        if (_playerSkillController != null)
        {
            _playerSkillController.ResetCooldowns();
        }

        if (_spriteRenderer != null)
        {
            _spriteRenderer.enabled = true;
        }

        OnHealthChanged?.Invoke(CurrentHealth, _maxHealth);
    }

    private void Die()
    {
        if (IsDead)
        {
            return;
        }

        IsDead = true;
        AudioManager.Instance?.PlayPlayerDeath();
        OnDied?.Invoke();
        Respawn(_respawnPosition);
    }

    // Không nhận damage/chết khi game đang pause hoặc đã Victory.
    private static bool IsGameplayBlocked()
    {
        return GameManager.Instance != null && GameManager.Instance.CurrentState != GameManager.GameState.Playing;
    }

    private void ApplyKnockback(Vector2 sourcePosition)
    {
        if (_rigidbody == null)
        {
            return;
        }

        float direction = Mathf.Sign(transform.position.x - sourcePosition.x);
        if (Mathf.Approximately(direction, 0f))
        {
            direction = 1f;
        }

        Vector2 knockbackVelocity = new Vector2(direction * _knockbackHorizontal, _knockbackVertical);

        if (_playerController != null)
        {
            _playerController.ApplyKnockback(knockbackVelocity, _knockbackControlLockDuration);
        }
        else
        {
            _rigidbody.linearVelocity = knockbackVelocity;
        }
    }
}
