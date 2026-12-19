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

    [Header("References")]
    [SerializeField] private LayerMask _enemyLayer;
    [SerializeField] private PlayerInput _playerInput;
    [SerializeField] private PlayerController _playerController;

    private const string AttackActionName = "Attack";
    private const string DashActionName = "Dash";
    private const string UltimateActionName = "Ultimate";

    private InputAction _attackAction;
    private InputAction _dashAction;
    private InputAction _ultimateAction;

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

    private Sprite _strikeSprite;
    private Texture2D _strikeTexture;

    public float AttackCooldownRemaining => Mathf.Max(0f, _nextAttackTime - Time.time);
    public float DashCooldownRemaining => Mathf.Max(0f, _nextDashTime - Time.time);
    public float UltimateCooldownRemaining => Mathf.Max(0f, _nextUltimateTime - Time.time);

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
            Debug.LogWarning("PlayerCombat: chưa gán AttackPoint transform.", this);
        }

        if (_enemyLayer.value == 0)
        {
            Debug.LogWarning("PlayerCombat: Enemy LayerMask đang trống.", this);
        }

        CreateStrikeSprite();
    }

    private void OnEnable()
    {
        if (_playerInput == null || _playerInput.actions == null)
        {
            Debug.LogWarning("PlayerCombat: PlayerInput hoặc Actions asset chưa được gán.", this);
            return;
        }

        _attackAction = _playerInput.actions.FindAction(AttackActionName, false);
        _dashAction = _playerInput.actions.FindAction(DashActionName, false);
        _ultimateAction = _playerInput.actions.FindAction(UltimateActionName, false);

        if (_attackAction == null || _dashAction == null || _ultimateAction == null)
        {
            Debug.LogWarning("PlayerCombat: thiếu action Attack/Dash/Ultimate trong PlayerInput actions.", this);
        }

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

        _attackAction = null;
        _dashAction = null;
        _ultimateAction = null;

        StopSkillRoutines();
    }

    private void OnDestroy()
    {
        if (_strikeSprite != null)
        {
            Destroy(_strikeSprite);
        }

        if (_strikeTexture != null)
        {
            Destroy(_strikeTexture);
        }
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

        _damagedTargets.Clear();
        DamageInBox(GetAttackCenter(), _attackSize, _attackDamage, _damagedTargets);
    }

    public void TryDash()
    {
        if (_playerController == null || Time.time < _nextDashTime)
        {
            return;
        }

        _nextDashTime = Time.time + Mathf.Max(0f, _dashCooldown);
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

        if (_ultimateRoutine != null)
        {
            StopCoroutine(_ultimateRoutine);
        }

        _ultimateRoutine = StartCoroutine(UltimateRoutine());
    }

    private IEnumerator DashRoutine(float direction)
    {
        float endTime = Time.time + Mathf.Max(0f, _dashDuration);
        ApplyEnemyCollisionExclusion(true);

        while (Time.time < endTime)
        {
            Vector2 center = (Vector2)transform.position + new Vector2(direction * _dashHitOffset, 0f);
            DamageInBox(center, _dashHitSize, _dashDamage, _dashTargets);
            yield return null;
        }

        ApplyEnemyCollisionExclusion(false);
        _dashRoutine = null;
    }

    private IEnumerator UltimateRoutine()
    {
        for (int i = 0; i < _ultimateStrikes; i++)
        {
            float t = (i + 0.5f) / Mathf.Max(1, _ultimateStrikes);
            float offsetX = Mathf.Lerp(-_ultimateRadius, _ultimateRadius, t);
            Vector2 strikePosition = (Vector2)transform.position + new Vector2(offsetX, 0.5f);

            SpawnStrikeEffect(strikePosition);
            _strikeTargets.Clear();
            DamageInCircle(strikePosition, _ultimateStrikeRadius, _ultimateDamage, _strikeTargets);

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

    private void DamageInBox(Vector2 center, Vector2 size, int damage, HashSet<IDamageable> visited)
    {
        Collider2D[] hits = Physics2D.OverlapBoxAll(center, size, 0f, _enemyLayer);
        DamageTargets(hits, damage, visited);
    }

    private void DamageInCircle(Vector2 center, float radius, int damage, HashSet<IDamageable> visited)
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(center, radius, _enemyLayer);
        DamageTargets(hits, damage, visited);
    }

    private void DamageTargets(Collider2D[] hits, int damage, HashSet<IDamageable> visited)
    {
        for (int i = 0; i < hits.Length; i++)
        {
            Collider2D hit = hits[i];
            if (hit == null)
            {
                continue;
            }

            IDamageable damageable = hit.GetComponentInParent<IDamageable>();
            if (damageable == null || !visited.Add(damageable))
            {
                continue;
            }

            damageable.TakeDamage(damage, transform.position);
        }
    }

    private void SpawnStrikeEffect(Vector2 position)
    {
        if (_strikeSprite == null)
        {
            return;
        }

        GameObject effect = new GameObject("UltimateStrike");
        effect.transform.position = new Vector3(position.x, position.y + 1.5f, 0f);
        effect.transform.localScale = new Vector3(0.3f, 2.2f, 1f);

        SpriteRenderer renderer = effect.AddComponent<SpriteRenderer>();
        renderer.sprite = _strikeSprite;
        renderer.color = _ultimateEffectColor;
        renderer.sortingOrder = 5;

        Destroy(effect, 0.15f);
    }

    private void CreateStrikeSprite()
    {
        _strikeTexture = new Texture2D(1, 1);
        _strikeTexture.SetPixel(0, 0, Color.white);
        _strikeTexture.Apply();
        _strikeSprite = Sprite.Create(_strikeTexture, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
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
