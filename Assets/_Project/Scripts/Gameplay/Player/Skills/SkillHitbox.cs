using System.Collections.Generic;
using UnityEngine;

public class SkillHitbox : MonoBehaviour
{
    [SerializeField] private LayerMask _enemyLayer;
    [SerializeField] private Collider2D _hitbox;
    [SerializeField] private float _autoDestroyTime = 0.5f; // Dự phòng nếu chưa gắn Animation Event

    private int _damage;
    private readonly HashSet<IDamageable> _hitTargets = new();

    private void Awake()
    {
        if (_hitbox == null) _hitbox = GetComponent<Collider2D>();
    }

    public void Init(int damage)
    {
        _damage = damage;
        _hitTargets.Clear();
        if (_autoDestroyTime > 0f) Destroy(gameObject, _autoDestroyTime);
    }

    // Gọi từ Animation Event (tùy chọn) nếu muốn bật/tắt khung va chạm theo frame
    public void EnableHitbox()
    {
        _hitTargets.Clear();
        if (_hitbox != null) _hitbox.enabled = true;
    }

    public void DisableHitbox()
    {
        if (_hitbox != null) _hitbox.enabled = false;
    }

    public void OnSkillFinished()
    {
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if ((_enemyLayer.value & (1 << other.gameObject.layer)) == 0) return;

        IDamageable damageable = other.GetComponentInParent<IDamageable>();
        if (damageable != null && _hitTargets.Add(damageable))
        {
            damageable.TakeDamage(_damage, transform.position);
        }
    }
}