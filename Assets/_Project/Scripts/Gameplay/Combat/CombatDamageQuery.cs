using System.Collections.Generic;
using UnityEngine;

public static class CombatDamageQuery
{
    public static void DamageInBox(Vector2 position, Vector2 size, int damage, LayerMask layer, HashSet<IDamageable> damagedTargets, Vector2 sourcePosition)
    {
        Collider2D[] targets = Physics2D.OverlapBoxAll(position, size, 0f, layer);
        DamageTargets(targets, damage, damagedTargets, sourcePosition);
    }

    public static void DamageInCircle(Vector2 position, float radius, int damage, LayerMask layer, HashSet<IDamageable> damagedTargets, Vector2 sourcePosition)
    {
        Collider2D[] targets = Physics2D.OverlapCircleAll(position, radius, layer);
        DamageTargets(targets, damage, damagedTargets, sourcePosition);
    }

    private static void DamageTargets(Collider2D[] targets, int damage, HashSet<IDamageable> damagedTargets, Vector2 sourcePosition)
    {
        for (int i = 0; i < targets.Length; i++)
        {
            Collider2D target = targets[i];
            if (target == null)
            {
                continue;
            }

            IDamageable damageable = target.GetComponentInParent<IDamageable>();
            if (damageable == null || !damagedTargets.Add(damageable))
            {
                continue;
            }

            damageable.TakeDamage(damage, sourcePosition);
        }
    }
}
