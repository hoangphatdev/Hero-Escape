using System.Collections.Generic;
using UnityEngine;

// Chạy sau PlayerController trong FixedUpdate để vận tốc lướt không bị ghi đè.
[DefaultExecutionOrder(100)]
[RequireComponent(typeof(Rigidbody2D))]
public class DashAttackSkill : MonoBehaviour
{
    [SerializeField] private float _dashSpeed = 20f;
    [SerializeField] private float _dashDuration = 0.18f;
    [SerializeField] private float _hitRadius = 1.0f;
    [SerializeField] private LayerMask _enemyLayer;

    private Rigidbody2D _rb;
    private float _timer;
    private float _direction;
    private float _originalGravity;
    private int _damage;
    private readonly HashSet<IDamageable> _hitTargets = new();

    public bool IsDashing => _timer > 0f;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    private void OnDisable()
    {
        if (_timer > 0f)
        {
            EndDash();
        }
    }

    public void Execute(float facingDirection, int damage)
    {
        _direction = facingDirection >= 0f ? 1f : -1f;
        _damage = damage;
        _timer = _dashDuration;
        _hitTargets.Clear();

        _originalGravity = _rb.gravityScale;
        _rb.gravityScale = 0f;
        _rb.linearVelocity = new Vector2(_direction * _dashSpeed, 0f);
    }

    private void FixedUpdate()
    {
        if (_timer <= 0f) return;

        _timer -= Time.fixedDeltaTime;

        _rb.gravityScale = 0f;
        _rb.linearVelocity = new Vector2(_direction * _dashSpeed, 0f);

        // Quét quái dọc đường lướt
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, _hitRadius, _enemyLayer);
        foreach (var col in hits)
        {
            IDamageable damageable = col.GetComponentInParent<IDamageable>();
            if (damageable != null && _hitTargets.Add(damageable))
            {
                damageable.TakeDamage(_damage, transform.position);
            }
        }

        if (_timer <= 0f)
        {
            EndDash();
        }
    }

    private void EndDash()
    {
        _timer = 0f;
        _rb.gravityScale = _originalGravity;
        _rb.linearVelocity = Vector2.zero;
    }
}
