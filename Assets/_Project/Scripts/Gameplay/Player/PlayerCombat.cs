using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCombat : MonoBehaviour
{
    [Header("Attack")]
    [SerializeField] private Transform _attackPoint;
    [SerializeField] private Vector2 _attackSize = new Vector2(1f, 0.8f);
    [SerializeField] private int _attackDamage = 1;
    [SerializeField] private float _attackCooldown = 0.35f;
    [SerializeField] private LayerMask _enemyLayer;

    [Header("References")]
    [SerializeField] private PlayerInput _playerInput;
    [SerializeField] private PlayerController _playerController;

    private const string AttackActionName = "Attack";

    private InputAction _attackAction;
    private readonly HashSet<IDamageable> _damagedTargets = new HashSet<IDamageable>();
    private float _nextAttackTime = float.NegativeInfinity;

    private void Awake()
    {
        if (_playerInput == null)
        {
            _playerInput = GetComponent<PlayerInput>();
        }

        if (_playerController == null)
        {
            _playerController = GetComponent<PlayerController>();
        }

        if (_attackPoint == null)
        {
            Debug.LogWarning("PlayerCombat: chưa gán AttackPoint transform.", this);
        }

        if (_enemyLayer.value == 0)
        {
            Debug.LogWarning("PlayerCombat: Enemy LayerMask đang trống.", this);
        }
    }

    private void OnEnable()
    {
        _nextAttackTime = float.NegativeInfinity;

        if (_playerInput == null || _playerInput.actions == null)
        {
            Debug.LogWarning("PlayerCombat: PlayerInput hoặc Actions asset chưa được gán.", this);
            return;
        }

        _attackAction = _playerInput.actions.FindAction(AttackActionName, false);
        if (_attackAction == null)
        {
            Debug.LogWarning("PlayerCombat: thiếu action Attack trong PlayerInput actions.", this);
            return;
        }

        _attackAction.performed += OnAttackPerformed;
    }

    private void OnDisable()
    {
        if (_attackAction != null)
        {
            _attackAction.performed -= OnAttackPerformed;
        }

        _attackAction = null;
    }

    public void ResetAttackCooldown()
    {
        _nextAttackTime = float.NegativeInfinity;
    }

    public void TryAttack()
    {
        if (_attackPoint == null || Time.time < _nextAttackTime)
        {
            return;
        }

        _nextAttackTime = Time.time + Mathf.Max(0f, _attackCooldown);

        Collider2D[] hits = Physics2D.OverlapBoxAll(GetAttackCenter(), _attackSize, 0f, _enemyLayer);
        _damagedTargets.Clear();

        for (int i = 0; i < hits.Length; i++)
        {
            Collider2D hit = hits[i];
            if (hit == null)
            {
                continue;
            }

            IDamageable damageable = hit.GetComponentInParent<IDamageable>();
            if (damageable == null || !_damagedTargets.Add(damageable))
            {
                continue;
            }

            damageable.TakeDamage(_attackDamage, transform.position);
        }
    }

    private void OnAttackPerformed(InputAction.CallbackContext context)
    {
        TryAttack();
    }

    private Vector2 GetAttackCenter()
    {
        Vector2 offset = (Vector2)_attackPoint.position - (Vector2)transform.position;
        if (_playerController != null && !_playerController.IsFacingRight)
        {
            offset.x = -offset.x;
        }

        return (Vector2)transform.position + offset;
    }

    private void OnDrawGizmosSelected()
    {
        if (_attackPoint == null)
        {
            return;
        }

        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(GetAttackCenter(), _attackSize);
    }
}
