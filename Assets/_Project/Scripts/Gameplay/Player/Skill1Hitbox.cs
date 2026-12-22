using System.Collections.Generic;
using UnityEngine;

public class Skill1Hitbox : MonoBehaviour
{
    [SerializeField] private int _damage = 25;
    [SerializeField] private LayerMask _enemyLayer;

    // Lưu các enemy đã trúng trong 1 lần thi triển để không trừ máu 2 lần
    private readonly HashSet<IDamageable> _hitTargets = new HashSet<IDamageable>();

    private void OnEnable()
    {
        // Reset danh sách mỗi khi Skill1 được bật lại (dù dùng Instantiate hay SetActive)
        _hitTargets.Clear();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // 1. Chỉ xử lý va chạm với đúng Layer của Enemy
        if ((_enemyLayer.value & (1 << other.gameObject.layer)) == 0)
        {
            return;
        }

        // 2. Tìm interface IDamageable trên enemy vừa chạm
        if (other.TryGetComponent<IDamageable>(out var damageable))
        {
            // 3. Nếu enemy này chưa trúng đòn trong lần ra chiêu này thì mới trừ máu
            if (_hitTargets.Add(damageable))
            {
                damageable.TakeDamage(_damage, transform.position);
            }
        }
    }
}
