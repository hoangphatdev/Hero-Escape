using UnityEngine;

[RequireComponent(typeof(EnemyController), typeof(EnemyHealth))]
public class OrcThrower : MonoBehaviour
{
    [Header("Range")]
    [SerializeField] private float _minThrowRange = 2f;
    [SerializeField] private float _maxThrowRange = 6f;
    [SerializeField] private float _maxVerticalDifference = 2.5f;

    [Header("Throw")]
    [SerializeField] private float _throwCooldown = 2.5f;
    [SerializeField] private float _throwWindup = 0.3f;
    [SerializeField] private float _rockSpeed = 6.5f;
    [SerializeField] private float _rockArc = 2.2f;
    [SerializeField] private int _rockDamage = 1;
    [SerializeField] private Vector2 _throwOffset = new Vector2(0f, 0.5f);
    [SerializeField] private float _rockLifetime = 5f;
    [SerializeField] private float _rockSize = 0.3f;
    [SerializeField] private Color _rockColor = new Color(0.55f, 0.5f, 0.45f);

    [Header("References")]
    [SerializeField] private Transform _player;
    [SerializeField] private LayerMask _groundLayer;
    [SerializeField] private ActorAnimation _actorAnimation;

    private EnemyController _enemyController;
    private EnemyHealth _enemyHealth;
    private PlayerHealth _playerHealth;
    private float _nextThrowTime;
    private float _windupEndTime;
    private bool _windingUp;

    public bool IsWindingUp => _windingUp;
    public int ThrownRockCount { get; private set; }
    public float ThrowCooldownRemaining => Mathf.Max(0f, _nextThrowTime - Time.time);

    private void Awake()
    {
        _enemyController = GetComponent<EnemyController>();
        _enemyHealth = GetComponent<EnemyHealth>();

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

        if (_player == null)
        {
            Debug.LogWarning("OrcThrower: chưa tìm thấy Player (tag Player).", this);
        }

        if (_groundLayer.value == 0)
        {
            Debug.LogWarning("OrcThrower: Ground LayerMask đang trống.", this);
        }
    }

    private void Update()
    {
        if (_windingUp)
        {
            if (!CanKeepThrowing())
            {
                _windingUp = false;
                return;
            }

            if (Time.time >= _windupEndTime)
            {
                _windingUp = false;
                ThrowRock();
            }

            return;
        }

        if (Time.time < _nextThrowTime || !CanKeepThrowing())
        {
            return;
        }

        float distance = Vector2.Distance(transform.position, _player.position);
        if (distance < _minThrowRange || distance > _maxThrowRange)
        {
            return;
        }

        if (Mathf.Abs(_player.position.y - transform.position.y) > _maxVerticalDifference)
        {
            return;
        }

        Vector2 origin = (Vector2)transform.position + _throwOffset;
        if (IsLineBlocked(origin, _player.position))
        {
            return;
        }

        _windingUp = true;
        _windupEndTime = Time.time + _throwWindup;
        _nextThrowTime = Time.time + _throwCooldown;
        AudioManager.Instance?.PlayEnemyAttack();
        _actorAnimation?.PlayAttackPunch();
    }

    private bool CanKeepThrowing()
    {
        if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameManager.GameState.Playing)
        {
            return false;
        }

        if (_enemyHealth == null || _enemyHealth.IsDead)
        {
            return false;
        }

        if (_player == null || _playerHealth == null || _playerHealth.IsDead)
        {
            return false;
        }

        // Chỉ ném khi đang đuổi: lúc quá gần Orc sẽ chuyển sang Attack cận chiến.
        return _enemyController != null && _enemyController.CurrentState == EnemyController.EnemyState.Chase;
    }

    private bool IsLineBlocked(Vector2 origin, Vector2 target)
    {
        Vector2 direction = target - origin;
        float distance = direction.magnitude;
        if (distance <= 0.01f)
        {
            return false;
        }

        RaycastHit2D hit = Physics2D.Raycast(origin, direction / distance, distance, _groundLayer);
        return hit.collider != null;
    }

    private void ThrowRock()
    {
        Vector2 origin = (Vector2)transform.position + _throwOffset;
        float horizontalDirection = _player.position.x >= origin.x ? 1f : -1f;
        float verticalDifference = _player.position.y - origin.y;
        float arc = Mathf.Clamp(_rockArc + verticalDifference * 0.4f, 0.5f, 5f);
        Vector2 velocity = new Vector2(horizontalDirection * _rockSpeed, arc);

        RockProjectile.Spawn(origin, velocity, _rockDamage, _groundLayer, _rockLifetime, _rockSize, _rockColor);
        ThrownRockCount++;
        AudioManager.Instance?.PlayEnemyThrow();
    }
}
