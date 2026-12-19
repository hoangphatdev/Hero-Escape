using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Hazard : MonoBehaviour
{
    [SerializeField] private int _damage = 1;

    private Collider2D _collider;
    private ContactFilter2D _filter;
    private readonly List<Collider2D> _overlaps = new List<Collider2D>(2);

    private void Awake()
    {
        _collider = GetComponent<Collider2D>();
        _filter = new ContactFilter2D();
        _filter.SetLayerMask(LayerMask.GetMask("Player"));
        _filter.useTriggers = true;
    }

    private void Update()
    {
        if (_collider == null)
        {
            return;
        }

        if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameManager.GameState.Playing)
        {
            return;
        }

        Bounds bounds = _collider.bounds;
        _overlaps.Clear();
        int count = Physics2D.OverlapBox(bounds.center, bounds.size, 0f, _filter, _overlaps);
        for (int i = 0; i < count; i++)
        {
            Collider2D other = _overlaps[i];
            if (other == null || !other.CompareTag("Player"))
            {
                continue;
            }

            PlayerHealth playerHealth = other.GetComponentInParent<PlayerHealth>();
            if (playerHealth == null || playerHealth.IsDead)
            {
                continue;
            }

            playerHealth.TakeDamage(_damage, transform.position);
        }
    }
}
