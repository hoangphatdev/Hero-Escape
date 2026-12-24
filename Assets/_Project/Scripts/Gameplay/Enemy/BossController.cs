using System;
using System.Collections.Generic;
using UnityEngine;

// Boss cuối màn: đuổi Player, lao húc khi gần và ném đá khi xa.
// 2 phase: phase 2 bật khi HP <= 50% (nhanh hơn, cooldown ngắn hơn).
[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D), typeof(EnemyHealth))]
public class BossController : MonoBehaviour
{
    public enum BossState
    {
        Idle,
        Chase,
        ChargeWindup,
        Charge,
        ChargeRecover,
        ThrowWindup,
        PhaseTransition,
        Hurt,
        Dead
    }

    [Header("Movement")]
    [SerializeField] private float _chaseSpeed = 2.2f;
    [SerializeField] private float _edgeLookAhead = 0.2f;
    [SerializeField] private float _groundCheckDepth = 0.35f;
    [SerializeField] private float _wallCheckDistance = 0.1f;

    [Header("Detection")]
    [SerializeField] private float _detectionRange = 9f;
    [SerializeField] private float _verticalDetectionTolerance = 3f;
    [SerializeField] private float _leashRange = 8f;

    [Header("Charge Attack")]
    [SerializeField] private float _chargeMinRange = 0.5f;
    [SerializeField] private float _chargeMaxRange = 6.5f;
    [SerializeField] private float _chargeWindup = 0.45f;
    [SerializeField] private float _chargeSpeed = 11f;
    [SerializeField] private float _chargeDuration = 0.45f;
    [SerializeField] private float _chargeRecover = 0.7f;
    [SerializeField] private int _chargeDamage = 2;
    [SerializeField] private float _chargeHitRadius = 1.1f;
    [SerializeField] private float _chargeCooldown = 3.5f;

    [Header("Rock Throw")]
    [SerializeField] private float _throwMinRange = 4.5f;
    [SerializeField] private float _throwMaxRange = 9f;
    [SerializeField] private float _throwWindup = 0.4f;
    [SerializeField] private float _throwCooldown = 2.8f;
    [SerializeField] private float _rockSpeed = 8f;
    [SerializeField] private float _rockArc = 2.4f;
    [SerializeField] private int _rockDamage = 2;
    [SerializeField] private float _rockLifetime = 5f;
    [SerializeField] private float _rockSize = 0.45f;
    [SerializeField] private Color _rockColor = new Color(0.45f, 0.35f, 0.5f);
    [SerializeField] private Vector2 _throwOffset = new Vector2(0f, 0.8f);

    [Header("Phase 2")]
    [SerializeField, Range(0.1f, 0.9f)] private float _phaseTwoHealthFraction = 0.5f;
    [SerializeField] private float _phaseTwoSpeedMultiplier = 1.3f;
    [SerializeField] private float _phaseTwoCooldownMultiplier = 0.6f;
    [SerializeField] private float _phaseTransitionDuration = 0.6f;

    [Header("Hurt & Death")]
    [SerializeField] private float _hurtDuration = 0.18f;
    [SerializeField] private float _hurtStunCooldown = 0.9f;
    [SerializeField] private float _hurtKnockbackSpeed = 1.5f;
    [SerializeField] private float _deadDestroyDelay = 1.2f;

    [Header("References")]
    [SerializeField] private Transform _player;
    [SerializeField] private EnemyHealth _enemyHealth;
    [SerializeField] private Rigidbody2D _rigidbody;
    [SerializeField] private BoxCollider2D _bodyCollider;
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private ActorAnimation _actorAnimation;
    [SerializeField] private LayerMask _groundLayer;

    private static readonly List<BossController> ActiveBosses = new List<BossController>();

    private PlayerHealth _playerHealth;
    private BossState _state = BossState.Idle;
    private float _moveDirection = 1f;
    private float _stateEndTime;
    private float _nextChargeTime;
    private float _nextThrowTime;
    private float _chargeDirection = 1f;
    private bool _chargeHasHit;
    private bool _isPhaseTwo;
    private float _nextHurtStunTime;
    private float _halfWidth = 0.7f;
    private float _halfHeight = 1.2f;
    private Vector3 _homePosition;

    public BossState CurrentState => _state;
    public bool IsPhaseTwo => _isPhaseTwo;
    public bool IsDefeated { get; private set; }

    public static event Action OnBossDefeated;

    // ExitDoor dùng để chặn cửa khi boss còn sống.
    public static bool IsAnyBossAlive
    {
        get
        {
            for (int i = ActiveBosses.Count - 1; i >= 0; i--)
            {
                BossController boss = ActiveBosses[i];
                if (boss == null)
                {
                    ActiveBosses.RemoveAt(i);
                    continue;
                }

                if (!boss.IsDefeated)
                {
                    return true;
                }
            }

            return false;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticState()
    {
        ActiveBosses.Clear();
        OnBossDefeated = null;
    }

    private void Awake()
    {
        if (_enemyHealth == null)
        {
            _enemyHealth = GetComponent<EnemyHealth>();
        }

        if (_rigidbody == null)
        {
            _rigidbody = GetComponent<Rigidbody2D>();
        }

        if (_bodyCollider == null)
        {
            _bodyCollider = GetComponent<BoxCollider2D>();
        }

        if (_spriteRenderer == null)
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
        }

        if (_actorAnimation == null)
        {
            _actorAnimation = GetComponent<ActorAnimation>();
        }

        if (_player == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null)
            {
                _player = playerObject.transform;
            }
        }

        if (_player != null)
        {
            _playerHealth = _player.GetComponent<PlayerHealth>();
        }

        if (_bodyCollider != null)
        {
            _halfWidth = _bodyCollider.size.x * 0.5f;
            _halfHeight = _bodyCollider.size.y * 0.5f;
        }

        if (_groundLayer.value == 0)
        {
            Debug.LogWarning("BossController: Ground LayerMask đang trống.", this);
        }

        if (_player == null)
        {
            Debug.LogWarning("BossController: chưa tìm thấy Player (tag Player).", this);
        }

        if (!ActiveBosses.Contains(this))
        {
            ActiveBosses.Add(this);
        }

        _homePosition = transform.position;
        UpdateFacing();
    }

    private void OnEnable()
    {
        if (_enemyHealth != null)
        {
            _enemyHealth.OnDamaged += HandleDamaged;
            _enemyHealth.OnDied += HandleDied;
        }
    }

    private void OnDisable()
    {
        if (_enemyHealth != null)
        {
            _enemyHealth.OnDamaged -= HandleDamaged;
            _enemyHealth.OnDied -= HandleDied;
        }
    }

    private void OnDestroy()
    {
        ActiveBosses.Remove(this);
    }

    private void Update()
    {
        if (_state == BossState.Dead)
        {
            return;
        }

        if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameManager.GameState.Playing)
        {
            return;
        }

        if ((_state == BossState.Hurt || _state == BossState.PhaseTransition) && Time.time < _stateEndTime)
        {
            return;
        }

        if (!TryGetTarget(out Vector2 targetPosition))
        {
            EnterIdle();
            return;
        }

        // Giữ boss trong "đấu trường" quanh vị trí đặt ban đầu để không kéo boss đi hết màn.
        if (Vector2.Distance(targetPosition, _homePosition) > _leashRange)
        {
            EnterIdle();
            return;
        }

        float distance = Vector2.Distance(transform.position, targetPosition);
        float horizontalOffset = targetPosition.x - transform.position.x;
        if (Mathf.Abs(horizontalOffset) > 0.01f)
        {
            _moveDirection = Mathf.Sign(horizontalOffset);
            UpdateFacing();
        }

        switch (_state)
        {
            case BossState.ChargeWindup:
                if (Time.time >= _stateEndTime)
                {
                    StartCharge();
                }

                return;

            case BossState.Charge:
                UpdateCharge();
                return;

            case BossState.ChargeRecover:
                if (Time.time >= _stateEndTime)
                {
                    _state = BossState.Chase;
                }

                return;

            case BossState.ThrowWindup:
                if (Time.time >= _stateEndTime)
                {
                    ThrowRock();
                }

                return;

            case BossState.Hurt:
            case BossState.PhaseTransition:
                _state = BossState.Chase;
                break;
        }

        if (CanCharge(distance) && Time.time >= _nextChargeTime)
        {
            _state = BossState.ChargeWindup;
            _stateEndTime = Time.time + Mathf.Max(0.05f, _chargeWindup);
            AudioManager.Instance?.PlayBossWindup();
            _actorAnimation?.PlayAttackPunch();
            return;
        }

        if (CanThrow(distance) && Time.time >= _nextThrowTime)
        {
            _state = BossState.ThrowWindup;
            _stateEndTime = Time.time + Mathf.Max(0.05f, _throwWindup);
            AudioManager.Instance?.PlayBossWindup();
            _actorAnimation?.PlayAttackPunch();
            return;
        }

        _state = BossState.Chase;
    }

    private void FixedUpdate()
    {
        if (_state == BossState.Dead || _rigidbody == null)
        {
            return;
        }

        Vector2 velocity = _rigidbody.linearVelocity;

        switch (_state)
        {
            case BossState.Chase:
                velocity.x = IsBlocked(_moveDirection) ? 0f : _moveDirection * CurrentChaseSpeed;
                break;

            case BossState.Charge:
                if (IsBlocked(_chargeDirection))
                {
                    velocity.x = 0f;
                    EndCharge();
                }
                else
                {
                    velocity.x = _chargeDirection * _chargeSpeed;
                }

                break;

            case BossState.Hurt:
                if (Mathf.Abs(velocity.x) > 0.01f && IsBlocked(Mathf.Sign(velocity.x)))
                {
                    velocity.x = 0f;
                }

                break;

            case BossState.Idle:
                float homeOffset = _homePosition.x - transform.position.x;
                velocity.x = Mathf.Abs(homeOffset) > 0.2f && !IsBlocked(Mathf.Sign(homeOffset))
                    ? Mathf.Sign(homeOffset) * CurrentChaseSpeed * 0.6f
                    : 0f;
                break;

            default:
                velocity.x = 0f;
                break;
        }

        _rigidbody.linearVelocity = velocity;
    }

    private void EnterIdle()
    {
        _state = BossState.Idle;

        float homeOffset = _homePosition.x - transform.position.x;
        if (Mathf.Abs(homeOffset) > 0.2f)
        {
            _moveDirection = Mathf.Sign(homeOffset);
            UpdateFacing();
        }
    }

    private float CurrentChaseSpeed => _chaseSpeed * (_isPhaseTwo ? _phaseTwoSpeedMultiplier : 1f);

    private float ScaleCooldown(float cooldown)
    {
        return Mathf.Max(0.1f, cooldown * (_isPhaseTwo ? _phaseTwoCooldownMultiplier : 1f));
    }

    private bool CanCharge(float distance)
    {
        return distance >= _chargeMinRange && distance <= _chargeMaxRange;
    }

    private bool CanThrow(float distance)
    {
        return distance >= _throwMinRange && distance <= _throwMaxRange;
    }

    private void StartCharge()
    {
        _state = BossState.Charge;
        _chargeDirection = _moveDirection;
        _chargeHasHit = false;
        _stateEndTime = Time.time + Mathf.Max(0.05f, _chargeDuration);
        _nextChargeTime = Time.time + ScaleCooldown(_chargeCooldown);
        AudioManager.Instance?.PlayEnemyCharge();
    }

    private void UpdateCharge()
    {
        if (!_chargeHasHit && _player != null && _playerHealth != null && !_playerHealth.IsDead)
        {
            if (Vector2.Distance(transform.position, _player.position) <= _chargeHitRadius)
            {
                _chargeHasHit = true;
                _playerHealth.TakeDamage(_chargeDamage, transform.position);
            }
        }

        if (Time.time >= _stateEndTime)
        {
            EndCharge();
        }
    }

    private void EndCharge()
    {
        if (_state != BossState.Charge)
        {
            return;
        }

        _state = BossState.ChargeRecover;
        _stateEndTime = Time.time + Mathf.Max(0.05f, _chargeRecover);
    }

    private void ThrowRock()
    {
        _state = BossState.Chase;
        _nextThrowTime = Time.time + ScaleCooldown(_throwCooldown);

        if (_player == null)
        {
            return;
        }

        Vector2 origin = (Vector2)transform.position + _throwOffset;
        float horizontalDirection = _player.position.x >= origin.x ? 1f : -1f;
        float verticalDifference = _player.position.y - origin.y;
        float arc = Mathf.Clamp(_rockArc + verticalDifference * 0.4f, 0.5f, 5f);
        Vector2 velocity = new Vector2(horizontalDirection * _rockSpeed, arc);

        RockProjectile.Spawn(origin, velocity, _rockDamage, _groundLayer, _rockLifetime, _rockSize, _rockColor);
        AudioManager.Instance?.PlayEnemyThrow();
    }

    private bool TryGetTarget(out Vector2 targetPosition)
    {
        targetPosition = default;

        if (_player == null || !_player.gameObject.activeInHierarchy)
        {
            return false;
        }

        if (_playerHealth != null && _playerHealth.IsDead)
        {
            return false;
        }

        Vector2 playerPosition = _player.position;
        if (Mathf.Abs(playerPosition.y - transform.position.y) > _verticalDetectionTolerance)
        {
            return false;
        }

        if (Vector2.Distance(playerPosition, transform.position) > _detectionRange)
        {
            return false;
        }

        targetPosition = playerPosition;
        return true;
    }

    private void HandleDamaged(int currentHealth, int maxHealth)
    {
        if (_state == BossState.Dead || (_enemyHealth != null && _enemyHealth.IsDead))
        {
            return;
        }

        if (!_isPhaseTwo && maxHealth > 0 && currentHealth <= Mathf.RoundToInt(maxHealth * _phaseTwoHealthFraction))
        {
            EnterPhaseTwo();
        }

        // Boss có super armor khi đang lao/chuẩn bị lao hoặc đang chuyển phase.
        if (_state == BossState.Charge || _state == BossState.ChargeWindup || _state == BossState.PhaseTransition)
        {
            return;
        }

        // Không cho stun-lock: chỉ khựng tối đa mỗi _hurtStunCooldown giây.
        if (Time.time < _nextHurtStunTime)
        {
            return;
        }

        _nextHurtStunTime = Time.time + Mathf.Max(0f, _hurtStunCooldown);
        _state = BossState.Hurt;
        _stateEndTime = Time.time + Mathf.Max(0f, _hurtDuration);

        if (_rigidbody == null)
        {
            return;
        }

        float sourceX = _player != null ? _player.position.x : transform.position.x;
        float knockbackDirection = Mathf.Sign(transform.position.x - sourceX);
        if (Mathf.Approximately(knockbackDirection, 0f))
        {
            knockbackDirection = -_moveDirection;
        }

        Vector2 velocity = _rigidbody.linearVelocity;
        velocity.x = knockbackDirection * _hurtKnockbackSpeed;
        _rigidbody.linearVelocity = velocity;
    }

    private void EnterPhaseTwo()
    {
        _isPhaseTwo = true;
        _state = BossState.PhaseTransition;
        _stateEndTime = Time.time + Mathf.Max(0.05f, _phaseTransitionDuration);
        _nextChargeTime = Time.time + 0.5f;
        _nextThrowTime = Time.time + 1f;
        AudioManager.Instance?.PlayBossPhase();
        _actorAnimation?.PlayAttackPunch();
    }

    private void HandleDied()
    {
        if (_state == BossState.Dead)
        {
            return;
        }

        _state = BossState.Dead;
        IsDefeated = true;

        if (_bodyCollider != null)
        {
            _bodyCollider.enabled = false;
        }

        if (_rigidbody != null)
        {
            _rigidbody.linearVelocity = Vector2.zero;
            _rigidbody.angularVelocity = 0f;
            _rigidbody.simulated = false;
        }

        AudioManager.Instance?.PlayLevelUp();
        OnBossDefeated?.Invoke();
        Destroy(gameObject, Mathf.Max(0f, _deadDestroyDelay));
        enabled = false;
    }

    private bool IsBlocked(float direction)
    {
        if (direction == 0f)
        {
            return true;
        }

        return HasWallAhead(direction) || !HasGroundAhead(direction);
    }

    private bool HasWallAhead(float direction)
    {
        Vector2 origin = transform.position;
        float distance = _halfWidth + _wallCheckDistance;
        return Physics2D.Raycast(origin, new Vector2(direction, 0f), distance, _groundLayer).collider != null;
    }

    private bool HasGroundAhead(float direction)
    {
        Vector2 origin = (Vector2)transform.position + new Vector2(direction * (_halfWidth + _edgeLookAhead), 0f);
        float distance = _halfHeight + _groundCheckDepth;
        return Physics2D.Raycast(origin, Vector2.down, distance, _groundLayer).collider != null;
    }

    private void UpdateFacing()
    {
        if (_spriteRenderer != null)
        {
            _spriteRenderer.flipX = _moveDirection < 0f;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, _detectionRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, _chargeHitRadius);
    }
}
