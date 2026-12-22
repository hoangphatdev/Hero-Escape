using System.Collections.Generic;
using UnityEngine;

public class DotZoneSkill : MonoBehaviour
{
    [SerializeField] private float _tickInterval = 0.4f;
    [SerializeField] private float _duration = 3f;
    [SerializeField] private float _moveSpeed = 0f; // > 0 nếu là Lốc xoáy trôi tới trước
    [SerializeField] private LayerMask _enemyLayer;

    private int _damagePerTick;
    private float _direction = 1f;
    private readonly Dictionary<IDamageable, float> _nextTickTimes = new();

    public void Init(int damage, float facingDirection = 1f)
    {
        _damagePerTick = damage;
        _direction = facingDirection >= 0f ? 1f : -1f;
        Destroy(gameObject, _duration);
    }

    private void Update()
    {
        if (_moveSpeed != 0f)
        {
            transform.position += Vector3.right * (_direction * _moveSpeed * Time.deltaTime);
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if ((_enemyLayer.value & (1 << other.gameObject.layer)) == 0) return;

        IDamageable damageable = other.GetComponentInParent<IDamageable>();
        if (damageable == null) return;

        if (!_nextTickTimes.TryGetValue(damageable, out float nextTime) || Time.time >= nextTime)
        {
            damageable.TakeDamage(_damagePerTick, transform.position);
            _nextTickTimes[damageable] = Time.time + _tickInterval;
        }
    }
}