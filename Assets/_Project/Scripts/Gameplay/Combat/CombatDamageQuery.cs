using System.Collections.Generic;
using UnityEngine;

public static class CombatDamageQuery
{
    public static void DamageInBox(Vector2 center, Vector2 size, int damage, LayerMask layer, HashSet<IDamageable> visited, Vector2 sourcePosition)
    {
        Collider2D[] hits = Physics2D.OverlapBoxAll(center, size, 0f, layer);
        DamageTargets(hits, damage, visited, sourcePosition);
    }

    public static void DamageInCircle(Vector2 center, float radius, int damage, LayerMask layer, HashSet<IDamageable> visited, Vector2 sourcePosition)
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(center, radius, layer);
        DamageTargets(hits, damage, visited, sourcePosition);
    }

    private static void DamageTargets(Collider2D[] hits, int damage, HashSet<IDamageable> visited, Vector2 sourcePosition)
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

            damageable.TakeDamage(damage, sourcePosition);
        }
    }
}
