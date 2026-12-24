using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D), typeof(EnemyHealth))]
public class SlimeController : MonoBehaviour
{
    private enum SlimeState
    {
        Idle,
        Hurt,
        Dead
    }

    [Header("Movement")]
    [SerializeField] private float _hopSpeed = 2.2f;
    [SerializeField] private float _hopForce = 7f;
    [SerializeField] private float _hopInterval = 0.9f;
    [SerializeField] private float _chaseHopInterval = 0.5f;
    [SerializeField] private float _edgeLookAhead = 0.15f;
    [SerializeField] private float _groundCheckDepth = 0.12f;
    [SerializeField] private float _wallCheckDistance = 0.08f;

    [Header("Detection")]
    [SerializeField] private float _detectionRange = 5f;
    [SerializeField] private float _verticalDetectionTolerance = 1.5f;

    [Header("Contact Damage")]
    [SerializeField] private int _contactDamage = 1;
    [SerializeField] private float _contactDamageCooldown = 1f;

    [Header("Hurt & Death")]
    [SerializeField] private float _hurtDuration = 0.2f;
    [SerializeField] private float _hurtKnockbackSpeed = 2f;
    [SerializeField] private float _deadDestroyDelay = 0.3f;

    [Header("References")]
    [SerializeField] private Transform _player;
    [SerializeField] private EnemyHealth _enemyHealth;
    [SerializeField] private Rigidbody2D _rigidbody;
    [SerializeField] private BoxCollider2D _bodyCollider;
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private LayerMask _groundLayer;

    private PlayerHealth _playerHealth;
    private SlimeState _state = SlimeState.Idle;
    private float _moveDirection = 1f;
    private float _nextHopTime;
    private float _hurtEndTime;
    private float _nextContactDamageTime;
    private float _halfWidth = 0.45f;
    private float _halfHeight = 0.3f;
    private bool _grounded;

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
            Debug.LogWarning("SlimeController: Ground LayerMask đang trống.", this);
        }

        if (_player == null)
        {
            Debug.LogWarning("SlimeController: chưa tìm thấy Player (tag Player).", this);
        }

        UpdateFacing();
    }

    private void OnEnable()
    {
        if (_enemyHealth != null)
        {
            _enemyHealth.OnDamaged += HandleDamaged;
            _enemyHealth.OnDied += HandleDied;
        }

        _nextHopTime = Time.time + Random.Range(0.2f, 0.6f);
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
        if (_state == SlimeState.Dead)
        {
            return;
        }

        if (_state == SlimeState.Hurt && Time.time < _hurtEndTime)
        {
            return;
        }

        _state = SlimeState.Idle;
        _grounded = IsGrounded();

        bool hasTarget = TryGetTarget(out Vector2 targetPosition);
        if (hasTarget)
        {
            float horizontalOffset = targetPosition.x - transform.position.x;
            if (Mathf.Abs(horizontalOffset) > 0.01f)
            {
                _moveDirection = Mathf.Sign(horizontalOffset);
                UpdateFacing();
            }
        }
        else if (IsBlocked(_moveDirection) && !IsBlocked(-_moveDirection))
        {
            _moveDirection = -_moveDirection;
            UpdateFacing();
        }

        if (!_grounded || Time.time < _nextHopTime)
        {
            return;
        }

        float interval = hasTarget ? _chaseHopInterval : _hopInterval;
        _nextHopTime = Time.time + Mathf.Max(0.05f, interval);

        if (IsBlocked(_moveDirection))
        {
            if (!IsBlocked(-_moveDirection))
            {
                _moveDirection = -_moveDirection;
                UpdateFacing();
            }
            else
            {
                Hop(Vector2.up);
                return;
            }
        }

        Hop(new Vector2(_moveDirection * _hopSpeed, _hopForce));
    }

    private void Hop(Vector2 velocity)
    {
        if (_rigidbody == null)
        {
            return;
        }

        AudioManager.Instance?.PlaySlimeHop();
        _rigidbody.linearVelocity = velocity;
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (_state == SlimeState.Dead || Time.time < _nextContactDamageTime)
        {
            return;
        }

        if (!collision.collider.CompareTag("Player"))
        {
            return;
        }

        PlayerHealth playerHealth = collision.collider.GetComponentInParent<PlayerHealth>();
        if (playerHealth == null || playerHealth.IsDead)
        {
            return;
        }

        _nextContactDamageTime = Time.time + Mathf.Max(0.1f, _contactDamageCooldown);
        playerHealth.TakeDamage(_contactDamage, transform.position);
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

    private bool IsGrounded()
    {
        return Physics2D.Raycast(transform.position, Vector2.down, _halfHeight + _groundCheckDepth, _groundLayer).collider != null;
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
        return Physics2D.Raycast(origin, new Vector2(direction, 0f), _halfWidth + _wallCheckDistance, _groundLayer).collider != null;
    }

    private bool HasGroundAhead(float direction)
    {
        Vector2 origin = (Vector2)transform.position + new Vector2(direction * (_halfWidth + _edgeLookAhead), 0f);
        return Physics2D.Raycast(origin, Vector2.down, _halfHeight + 0.4f, _groundLayer).collider != null;
    }

    private void HandleDamaged(int currentHealth, int maxHealth)
    {
        if (_state == SlimeState.Dead)
        {
            return;
        }

        if (_enemyHealth != null && _enemyHealth.IsDead)
        {
            return;
        }

        _state = SlimeState.Hurt;
        _hurtEndTime = Time.time + Mathf.Max(0f, _hurtDuration);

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

    private void HandleDied()
    {
        if (_state == SlimeState.Dead)
        {
            return;
        }

        _state = SlimeState.Dead;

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

    private void UpdateFacing()
    {
        if (_spriteRenderer != null)
        {
            _spriteRenderer.flipX = _moveDirection < 0f;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(transform.position, new Vector3(_halfWidth * 2f, _halfHeight * 2f, 0f));
        Gizmos.DrawLine(transform.position, transform.position + Vector3.down * (_halfHeight + _groundCheckDepth));
    }
}
