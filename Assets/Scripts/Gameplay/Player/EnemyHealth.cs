using UnityEngine;

public class EnemyHealth : MonoBehaviour, IDamageable
{
    [SerializeField] private int _maxHealth = 100;
    private int _currentHealth;

    private void Awake() => _currentHealth = _maxHealth;

    public void TakeDamage(int damageAmount)
    {
        _currentHealth -= damageAmount;
        Debug.Log($"{gameObject.name} nhận {damageAmount} sát thương! Máu còn: {_currentHealth}");

        if (_currentHealth <= 0)
        {
            Destroy(gameObject);
        }
    }
}