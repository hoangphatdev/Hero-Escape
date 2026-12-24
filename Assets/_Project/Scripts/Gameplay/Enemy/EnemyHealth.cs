using System;
using UnityEngine;

public class EnemyHealth : MonoBehaviour, IDamageable
{
    [Header("Health")]
    [SerializeField] private int _maxHealth = 10;

    [Header("Hit Flash")]
    [SerializeField] private Color _flashColor = new Color(1f, 0.35f, 0.35f, 1f);
    [SerializeField] private float _flashDuration = 0.1f;

    [Header("References")]
    [SerializeField] private SpriteRenderer _spriteRenderer;

    public event Action<int, int> OnDamaged;
    public event Action OnDied;

    public int CurrentHealth { get; private set; }
    public int MaxHealth => _maxHealth;
    public bool IsDead { get; private set; }

    private Color _baseColor;
    private bool _hasBaseColor;
    private float _flashUntil = float.NegativeInfinity;

    private void Awake()
    {
        if (_spriteRenderer == null)
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
        }

        if (_spriteRenderer == null)
        {
            _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        if (_spriteRenderer != null)
        {
            _baseColor = _spriteRenderer.color;
            _hasBaseColor = true;
        }

        CurrentHealth = _maxHealth;
    }

    private void Update()
    {
        if (_spriteRenderer == null || !_hasBaseColor)
        {
            return;
        }

        if (Time.time < _flashUntil)
        {
            _spriteRenderer.color = _flashColor;
        }
        else if (_spriteRenderer.color != _baseColor)
        {
            _spriteRenderer.color = _baseColor;
        }
    }

    private void OnDisable()
    {
        _flashUntil = float.NegativeInfinity;

        if (_spriteRenderer != null && _hasBaseColor)
        {
            _spriteRenderer.color = _baseColor;
        }
    }

    public void TakeDamage(int damageAmount, Vector2 sourcePosition)
    {
        if (IsDead || damageAmount <= 0)
        {
            return;
        }

        CurrentHealth = Mathf.Max(0, CurrentHealth - damageAmount);
        bool died = CurrentHealth <= 0;
        if (died)
        {
            IsDead = true;
        }

        StartFlash();
        OnDamaged?.Invoke(CurrentHealth, _maxHealth);
        CombatFeedback.Instance?.PlayEnemyHit(transform.position, _flashColor, damageAmount);
        AudioManager.Instance?.PlayHit();

        if (died)
        {
            AudioManager.Instance?.PlayEnemyDeath();
            OnDied?.Invoke();
        }
    }

    private void StartFlash()
    {
        if (_spriteRenderer == null || !_hasBaseColor || _flashDuration <= 0f)
        {
            return;
        }

        _flashUntil = Time.time + _flashDuration;
        _spriteRenderer.color = _flashColor;
    }
}
