using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput), typeof(PlayerAnimation))]
public class PlayerCombat : MonoBehaviour
{
    [Header("Attack Settings")]
    [SerializeField] private Transform _attackPoint;
    [SerializeField] private float _attackRange = 0.6f;
    [SerializeField] private int _attackDamage = 25;
    [SerializeField] private float _attackCooldown = 0.4f;
    [SerializeField] private LayerMask _enemyLayer;

    private PlayerInput _playerInput;
    private InputAction _attackAction;
    private PlayerAnimation playerAnimation;
    private float _nextAttackTime;

    private void Awake()
    {
        _playerInput = GetComponent<PlayerInput>();
        _attackAction = _playerInput.actions["Attack"];

        playerAnimation = GetComponent<PlayerAnimation>();
    }

    private void OnEnable()
    {
        _attackAction.performed += OnAttack;
    }

    private void OnDisable()
    {
        _attackAction.performed -= OnAttack;
    }

    private void OnAttack(InputAction.CallbackContext context)
    {
        // Kiểm tra xem đã hết thời gian hồi chiêu chưa
        if (Time.time < _nextAttackTime) return;

        playerAnimation.TriggerAttack();

        PerformAttack();
        _nextAttackTime = Time.time + _attackCooldown;
    }

    private void PerformAttack()
    {
        // Quét tất cả các Collider thuộc Layer Enemy nằm trong vùng đánh
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(_attackPoint.position, _attackRange, _enemyLayer);
        Debug.Log("2. Số mục tiêu quét trúng: " + hitEnemies.Length); // Kiểm tra vùng đánh & Layer
        foreach (Collider2D enemy in hitEnemies)
        {
            // Kiểm tra xem vật thể bị trúng đòn có thực thi IDamageable không
            IDamageable damageable = enemy.GetComponent<IDamageable>();
            if (damageable != null)
            {
                damageable.TakeDamage(_attackDamage);
            }
            else
            {
                Debug.LogWarning($"3. Đánh trúng {enemy.name} nhưng object này thiếu script EnemyHealth (IDamageable)!");
            }
        }
    }

    // Vẽ vòng tròn tầm đánh màu đỏ trong cửa sổ Scene để dễ căn chỉnh
    private void OnDrawGizmosSelected()
    {
        if (_attackPoint == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(_attackPoint.position, _attackRange);
    }
}