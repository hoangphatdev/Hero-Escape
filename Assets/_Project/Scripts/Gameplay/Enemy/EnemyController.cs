using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D), typeof(EnemyHealth))]
public class EnemyController : MonoBehaviour
{
    public enum EnemyState
    {
        Patrol,
        Chase,
        Attack,
        Hurt,
        Dead
    }

    [Header("Movement")]
    [SerializeField] private float _patrolSpeed = 2f;
    [SerializeField] private float _chaseSpeed = 3f;
    [SerializeField] private float _edgeLookAhead = 0.15f;
    [SerializeField] private float _groundCheckDepth = 0.3f;
    [SerializeField] private float _wallCheckDistance = 0.08f;

    [Header("Detection & Attack")]
    [SerializeField] private float _detectionRange = 5f;
    [SerializeField] private float _verticalDetectionTolerance = 1.5f;
    [SerializeField] private float _attackRange = 1.2f;
    [SerializeField] private int _attackDamage = 1;
    [SerializeField] private float _attackCooldown = 1f;

    [Header("Hurt & Death")]
    [SerializeField] private float _hurtDuration = 0.2f;
    [SerializeField] private float _hurtKnockbackSpeed = 2.5f;
    [SerializeField] private float _deadDestroyDelay = 0.3f;

    [Header("References")]
    [SerializeField] private Transform _player;
    [SerializeField] private EnemyHealth _enemyHealth;
    [SerializeField] private Rigidbody2D _rigidbody;
    [SerializeField] private BoxCollider2D _bodyCollider;
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private LayerMask _groundLayer;

    public EnemyState CurrentState { get; private set; } = EnemyState.Patrol;

    private PlayerHealth _playerHealth;
    private float _moveDirection = 1f;
    private float _hurtEndTime;
    private float _nextAttackTime;
    private float _halfWidth = 0.35f;
    private float _halfHeight = 0.7f;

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
            Debug.LogWarning("EnemyController: Ground LayerMask đang trống.", this);
        }

        if (_player == null)
        {
            Debug.LogWarning("EnemyController: chưa tìm thấy Player (tag Player).", this);
        }

        _moveDirection = _moveDirection >= 0f ? 1f : -1f;
        UpdateFacing();
    }

    private void OnEnable()
    {
        if (_enemyHealth != null)
        {
            _enemyHealth.OnDamaged += HandleDamaged;
            _enemyHealth.OnDied += HandleDied;
        }

        _nextAttackTime = 0f;
    }

    private void OnDisable()
    {
        if (_enemyHealth != null)
        {
            _enemyHealth.OnDamaged -= HandleDamaged;
            _enemyHealth.OnDied -= HandleDied;
        }
    }

    private void Update()
    {
        if (CurrentState == EnemyState.Dead)
        {
            return;
        }

        if (CurrentState == EnemyState.Hurt && Time.time < _hurtEndTime)
        {
            return;
        }

        if (!TryGetTarget(out Vector2 targetPosition))
        {
            if (CurrentState != EnemyState.Patrol)
            {
                CurrentState = EnemyState.Patrol;
            }

            return;
        }

        float distance = Vector2.Distance(transform.position, targetPosition);
        if (distance <= _attackRange)
        {
            CurrentState = EnemyState.Attack;

            float horizontalOffset = targetPosition.x - transform.position.x;
            if (Mathf.Abs(horizontalOffset) > 0.01f)
            {
                _moveDirection = Mathf.Sign(horizontalOffset);
                UpdateFacing();
            }

            if (Time.time >= _nextAttackTime)
            {
                AttackPlayer();
            }

            return;
        }

        CurrentState = EnemyState.Chase;

        float directionToTarget = targetPosition.x - transform.position.x;
        if (Mathf.Abs(directionToTarget) > 0.01f)
        {
            _moveDirection = Mathf.Sign(directionToTarget);
            UpdateFacing();
        }
    }

    private void FixedUpdate()
    {
        if (CurrentState == EnemyState.Dead || _rigidbody == null)
        {
            return;
        }

        Vector2 velocity = _rigidbody.linearVelocity;

        switch (CurrentState)
        {
            case EnemyState.Patrol:
                if (IsBlocked(_moveDirection) && !IsBlocked(-_moveDirection))
                {
                    _moveDirection = -_moveDirection;
                    UpdateFacing();
                }

                velocity.x = IsBlocked(_moveDirection) ? 0f : _moveDirection * _patrolSpeed;
                break;

            case EnemyState.Chase:
                velocity.x = IsBlocked(_moveDirection) ? 0f : _moveDirection * _chaseSpeed;
                break;

            case EnemyState.Attack:
                velocity.x = 0f;
                break;

            case EnemyState.Hurt:
                if (Mathf.Abs(velocity.x) > 0.01f && IsBlocked(Mathf.Sign(velocity.x)))
                {
                    velocity.x = 0f;
                }
                break;

            case EnemyState.Dead:
                return;
        }

        _rigidbody.linearVelocity = velocity;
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

    private void AttackPlayer()
    {
        _nextAttackTime = Time.time + Mathf.Max(0f, _attackCooldown);

        if (_playerHealth == null)
        {
            return;
        }

        AudioManager.Instance?.PlayEnemyAttack();
        _playerHealth.TakeDamage(_attackDamage, transform.position);
    }

    private void HandleDamaged(int currentHealth, int maxHealth)
    {
        if (CurrentState == EnemyState.Dead)
        {
            return;
        }

        if (_enemyHealth != null && _enemyHealth.IsDead)
        {
            return;
        }

        CurrentState = EnemyState.Hurt;
        _hurtEndTime = Time.time + Mathf.Max(0f, _hurtDuration);

        if (_rigidbody == null)
        {
            return;
        }

        Vector2 sourcePosition = _player != null ? (Vector2)_player.position : (Vector2)transform.position;
        float knockbackDirection = Mathf.Sign(transform.position.x - sourcePosition.x);
        if (Mathf.Approximately(knockbackDirection, 0f))
        {
            knockbackDirection = -_moveDirection;
        }

        Vector2 velocity = _rigidbody.linearVelocity;
        velocity.x = knockbackDirection * _hurtKnockbackSpeed;
        _rigidbody.linearVelocity = velocity;
    }

    private void HandleDied()
    {
        if (CurrentState == EnemyState.Dead)
        {
            return;
        }

        CurrentState = EnemyState.Dead;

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
}
