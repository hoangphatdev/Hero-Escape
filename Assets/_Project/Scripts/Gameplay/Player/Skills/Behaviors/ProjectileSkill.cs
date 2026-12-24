using System.Collections.Generic;
using UnityEngine;

public class ProjectileSkill : MonoBehaviour
{
    [SerializeField] private float _speed = 12f;
    [SerializeField] private float _lifeTime = 2f;
    [SerializeField] private bool _pierceEnemies = false; // Bật cho Sóng kiếm
    [SerializeField] private GameObject _impactPrefab;   // Gắn prefab nổ cho Cầu lửa
    [SerializeField] private LayerMask _enemyLayer;
    [SerializeField] private LayerMask _groundLayer;

    private float _direction = 1f;
    private int _damage;
    private readonly HashSet<IDamageable> _hitTargets = new();

    public void Launch(float facingDirection, int damage)
    {
        _direction = facingDirection >= 0f ? 1f : -1f;
        _damage = damage;

        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * _direction;
        transform.localScale = scale;

        Destroy(gameObject, _lifeTime);
    }

    private void Update()
    {
        transform.position += Vector3.right * (_direction * _speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if ((_groundLayer.value & (1 << other.gameObject.layer)) != 0)
        {
            SpawnImpactAndDestroy();
            return;
        }

        if ((_enemyLayer.value & (1 << other.gameObject.layer)) != 0)
        {
            IDamageable damageable = other.GetComponentInParent<IDamageable>();
            if (damageable != null && _hitTargets.Add(damageable))
            {
                damageable.TakeDamage(_damage, transform.position);
            }

            if (!_pierceEnemies) SpawnImpactAndDestroy();
        }
    }

    private void SpawnImpactAndDestroy()
    {
        if (_impactPrefab != null)
        {
            GameObject impact = Instantiate(_impactPrefab, transform.position, Quaternion.identity);
            if (impact.TryGetComponent<SkillHitbox>(out var hitbox))
                hitbox.Init(_damage);
        }

        AudioManager.Instance?.PlayExplosion(0.55f);
        Destroy(gameObject);
    }
}