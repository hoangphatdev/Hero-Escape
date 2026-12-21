using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCombat : MonoBehaviour
{
    [Header("Basic Attack")]
    [SerializeField] private Transform _attackPoint;
    [SerializeField] private Vector2 _attackSize = new Vector2(1f, 0.8f);
    [SerializeField] private int _attackDamage = 1;
    [SerializeField] private float _attackCooldown = 0.35f;

    [Header("Dash Skill")]
    [SerializeField] private int _dashDamage = 1;
    [SerializeField] private float _dashCooldown = 2.5f;
    [SerializeField] private float _dashSpeed = 16f;
    [SerializeField] private float _dashDuration = 0.16f;
    [SerializeField] private Vector2 _dashHitSize = new Vector2(1.2f, 1.2f);
    [SerializeField] private float _dashHitOffset = 0.3f;

    [Header("Ultimate Skill")]
    [SerializeField] private int _ultimateDamage = 1;
    [SerializeField] private float _ultimateCooldown = 8f;
    [SerializeField] private int _ultimateStrikes = 6;
    [SerializeField] private float _ultimateInterval = 0.12f;
    [SerializeField] private float _ultimateRadius = 3f;
    [SerializeField] private float _ultimateStrikeRadius = 1.1f;
    [SerializeField] private Color _ultimateEffectColor = new Color(1f, 0.95f, 0.4f, 0.9f);

    [Header("Skill Upgrades")]
    [SerializeField] private int _maxSkillLevel = 3;
    [SerializeField] private int _level2Cost = 3;
    [SerializeField] private int _level3Cost = 6;

    [Header("References")]
    [SerializeField] private LayerMask _enemyLayer;
    [SerializeField] private PlayerInput _playerInput;
    [SerializeField] private PlayerController _playerController;

    private const string AttackActionName = "Attack";
    private const string DashActionName = "Dash";
    private const string UltimateActionName = "Ultimate";
    private const string Skill1ActionName = "Skill1";

    private InputAction _attackAction;
    private InputAction _dashAction;
    private InputAction _ultimateAction;
    private InputAction _skill1Action;

    private readonly HashSet<IDamageable> _damagedTargets = new HashSet<IDamageable>();
    private readonly HashSet<IDamageable> _dashTargets = new HashSet<IDamageable>();
    private readonly HashSet<IDamageable> _strikeTargets = new HashSet<IDamageable>();

    private Collider2D _playerCollider;
    private Coroutine _dashRoutine;
    private Coroutine _ultimateRoutine;
    private int _originalExcludeLayers;
    private bool _excludeLayersApplied;

    private float _nextAttackTime = float.NegativeInfinity;
    private float _nextDashTime = float.NegativeInfinity;
    private float _nextUltimateTime = float.NegativeInfinity;

    private int _basicLevel = 1;
    private int _dashLevel = 1;
    private int _ultimateLevel = 1;

    public event Action OnAttackExecuted;
    public event Action OnSkill1Executed;
    public event Action OnSkill1Canceled;

    public float AttackCooldownRemaining => Mathf.Max(0f, _nextAttackTime - Time.time);
    public float DashCooldownRemaining => Mathf.Max(0f, _nextDashTime - Time.time);
    public float UltimateCooldownRemaining => Mathf.Max(0f, _nextUltimateTime - Time.time);
    public int MaxSkillLevel => _maxSkillLevel;

    private int BasicDamage => _attackDamage + Mathf.Max(0, _basicLevel - 1);
    private float BasicCooldown => _basicLevel >= 3 ? _attackCooldown * 0.7f : _attackCooldown;
    private int DashDamage => _dashDamage + Mathf.Max(0, _dashLevel - 1);
    private float DashCooldownValue => _dashLevel >= 3 ? _dashCooldown * 0.8f : _dashCooldown;
    private int UltimateDamageValue => _ultimateDamage + (_ultimateLevel >= 3 ? 1 : 0);
    private int UltimateStrikes => _ultimateStrikes + (_ultimateLevel >= 2 ? 2 : 0);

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

        _playerCollider = GetComponent<Collider2D>();

        if (_attackPoint == null)
        {
            _attackPoint = GetComponentInChildren<Transform>();
            Debug.LogWarning("PlayerCombat: chưa gán AttackPoint transform.", this);
        }

        if (_enemyLayer.value == 0)
        {
            Debug.LogWarning("PlayerCombat: Enemy LayerMask đang trống.", this);
        }
    }

    private void OnEnable()
    {
        if (_playerInput == null || _playerInput.actions == null)
        {
            Debug.LogWarning("PlayerCombat: PlayerInput hoặc Actions asset chưa được gán.", this);
            return;
        }

        _attackAction = _playerInput.actions.FindAction(AttackActionName);
        _dashAction = _playerInput.actions.FindAction(DashActionName);
        _ultimateAction = _playerInput.actions.FindAction(UltimateActionName);
        _skill1Action = _playerInput.actions.FindAction(Skill1ActionName);

        if (_attackAction != null)
        {
            _attackAction.performed += OnAttackPerformed;
        }

        if (_dashAction != null)
        {
            _dashAction.performed += OnDashPerformed;
        }

        if (_ultimateAction != null)
        {
            _ultimateAction.performed += OnUltimatePerformed;
        }

        if (_skill1Action != null)
        {
            _skill1Action.performed += OnSkill1Performed;
            _skill1Action.canceled += HandleSkill1Canceled;
        }
    }

    private void OnDisable()
    {
        if (_attackAction != null)
        {
            _attackAction.performed -= OnAttackPerformed;
        }

        if (_dashAction != null)
        {
            _dashAction.performed -= OnDashPerformed;
        }

        if (_ultimateAction != null)
        {
            _ultimateAction.performed -= OnUltimatePerformed;
        }

        if(_skill1Action != null)
        {
            _skill1Action.performed -= OnSkill1Performed;
            _skill1Action.canceled -= HandleSkill1Canceled;
        }

        _attackAction = null;
        _dashAction = null;
        _ultimateAction = null;
        _skill1Action = null;

        StopSkillRoutines();
    }

    private void OnAttackPerformed(InputAction.CallbackContext context)
    {
        TryAttack();
    }

    private void OnDashPerformed(InputAction.CallbackContext context)
    {
        TryDash();
    }

    private void OnUltimatePerformed(InputAction.CallbackContext context)
    {
        TryUltimate();
    }
    
    private void OnSkill1Performed(InputAction.CallbackContext context)
    {
        OnSkill1Executed?.Invoke();
    }

    private void HandleSkill1Canceled(InputAction.CallbackContext context)
    {
        OnSkill1Canceled?.Invoke();
    }

    public int GetSkillLevel(int slotIndex)
    {
        switch (slotIndex)
        {
            case 0: return _basicLevel;
            case 1: return _dashLevel;
            case 2: return _ultimateLevel;
            default: return 0;
        }
    }

    public void TryAttack()
    {
        if (_attackPoint == null || Time.time < _nextAttackTime)
        {
            return;
        }

        _nextAttackTime = Time.time + Mathf.Max(0f, BasicCooldown);
        // _actorAnimation?.PlayAttackPunch();
        OnAttackExecuted?.Invoke();

        _damagedTargets.Clear();
        Vector2 attackCenter = GetAttackCenter();
        CombatDamageQuery.DamageInBox(attackCenter, _attackSize, BasicDamage, _enemyLayer, _damagedTargets, transform.position);
        CombatFeedback.Instance?.PlaySlash(attackCenter, _attackSize);
    }

    public void TryDash()
    {
        if (_playerController == null || Time.time < _nextDashTime)
        {
            return;
        }

        _nextDashTime = Time.time + Mathf.Max(0f, DashCooldownValue);
        AudioManager.Instance?.PlayDash();
        _dashTargets.Clear();

        float direction = _playerController.FacingDirection;
        _playerController.StartDash(direction, _dashSpeed, _dashDuration);

        if (_dashRoutine != null)
        {
            StopCoroutine(_dashRoutine);
        }

        _dashRoutine = StartCoroutine(DashRoutine(direction));
    }

    public void TryUltimate()
    {
        if (Time.time < _nextUltimateTime)
        {
            return;
        }

        _nextUltimateTime = Time.time + Mathf.Max(0f, _ultimateCooldown);
        AudioManager.Instance?.PlayUltimate();

        if (_ultimateRoutine != null)
        {
            StopCoroutine(_ultimateRoutine);
        }

        _ultimateRoutine = StartCoroutine(UltimateRoutine());
    }

    public int GetUpgradeCost(int slotIndex)
    {
        int level = GetSkillLevel(slotIndex);
        if (level <= 0 || level >= _maxSkillLevel)
        {
            return 0;
        }

        return level == 1 ? _level2Cost : _level3Cost;
    }

    public SkillInfo GetSkillInfo(int slotIndex)
    {
        switch (slotIndex)
        {
            case 0: return new SkillInfo(_basicLevel, _maxSkillLevel, BasicDamage, 0, BasicCooldown, AttackCooldownRemaining);
            case 1: return new SkillInfo(_dashLevel, _maxSkillLevel, DashDamage, 0, DashCooldownValue, DashCooldownRemaining);
            case 2: return new SkillInfo(_ultimateLevel, _maxSkillLevel, UltimateDamageValue, UltimateStrikes, _ultimateCooldown, UltimateCooldownRemaining);
            default: return default;
        }
    }

    public bool TryUpgradeSkill(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex > 2)
        {
            return false;
        }

        if (GameManager.Instance == null || GameManager.Instance.CurrentState != GameManager.GameState.Playing)
        {
            return false;
        }

        int level = GetSkillLevel(slotIndex);
        if (level >= _maxSkillLevel)
        {
            return false;
        }

        int cost = level == 1 ? _level2Cost : _level3Cost;
        if (!GameManager.Instance.SpendScore(cost))
        {
            return false;
        }

        switch (slotIndex)
        {
            case 0: _basicLevel++; break;
            case 1: _dashLevel++; break;
            case 2: _ultimateLevel++; break;
        }

        return true;
    }

    public void ResetAttackCooldown()
    {
        _nextAttackTime = float.NegativeInfinity;
    }

    private IEnumerator DashRoutine(float direction)
    {
        float endTime = Time.time + Mathf.Max(0f, _dashDuration);
        ApplyEnemyCollisionExclusion(true);

        while (Time.time < endTime)
        {
            Vector2 center = (Vector2)transform.position + new Vector2(direction * _dashHitOffset, 0f);
            CombatDamageQuery.DamageInBox(center, _dashHitSize, DashDamage, _enemyLayer, _dashTargets, transform.position);
            CombatFeedback.Instance?.PlayDashTrail(transform.position, _playerController != null && !_playerController.IsFacingRight);
            yield return null;
        }

        ApplyEnemyCollisionExclusion(false);
        _dashRoutine = null;
    }

    private IEnumerator UltimateRoutine()
    {
        int strikes = UltimateStrikes;
        for (int i = 0; i < strikes; i++)
        {
            float t = (i + 0.5f) / Mathf.Max(1, strikes);
            float offsetX = Mathf.Lerp(-_ultimateRadius, _ultimateRadius, t);
            Vector2 strikePosition = (Vector2)transform.position + new Vector2(offsetX, 0.5f);

            CombatFeedback.Instance?.PlayUltimateStrike(strikePosition, _ultimateEffectColor);
            _strikeTargets.Clear();
            CombatDamageQuery.DamageInCircle(strikePosition, _ultimateStrikeRadius, UltimateDamageValue, _enemyLayer, _strikeTargets, transform.position);

            yield return new WaitForSeconds(Mathf.Max(0f, _ultimateInterval));
        }

        _ultimateRoutine = null;
    }

    private void StopSkillRoutines()
    {
        if (_dashRoutine != null)
        {
            StopCoroutine(_dashRoutine);
            _dashRoutine = null;
        }

        if (_ultimateRoutine != null)
        {
            StopCoroutine(_ultimateRoutine);
            _ultimateRoutine = null;
        }

        ApplyEnemyCollisionExclusion(false);
    }

    private void ApplyEnemyCollisionExclusion(bool exclude)
    {
        if (_playerCollider == null)
        {
            return;
        }

        if (exclude)
        {
            if (_excludeLayersApplied)
            {
                return;
            }

            _originalExcludeLayers = _playerCollider.excludeLayers.value;
            _playerCollider.excludeLayers = _originalExcludeLayers | _enemyLayer.value;
            _excludeLayersApplied = true;
        }
        else if (_excludeLayersApplied)
        {
            _playerCollider.excludeLayers = _originalExcludeLayers;
            _excludeLayersApplied = false;
        }
    }

    private Vector2 GetAttackCenter()
    {
        return _attackPoint != null ? (Vector2)_attackPoint.position : (Vector2)transform.position;
    }

    private void OnDrawGizmosSelected()
    {
        if (_attackPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(GetAttackCenter(), _attackSize);
        }

        Gizmos.color = new Color(0f, 0.8f, 1f);
        Gizmos.DrawWireCube((Vector2)transform.position + new Vector2(_dashHitOffset, 0f), _dashHitSize);

        Gizmos.color = new Color(1f, 0.9f, 0.2f);
        Gizmos.DrawWireSphere(transform.position, _ultimateRadius);
    }
}
