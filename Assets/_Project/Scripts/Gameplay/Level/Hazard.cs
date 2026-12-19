using UnityEngine;

public class Hazard : MonoBehaviour
{
    [SerializeField] private int _damage = 1;

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        PlayerHealth playerHealth = other.GetComponentInParent<PlayerHealth>();
        if (playerHealth == null)
        {
            return;
        }

        playerHealth.TakeDamage(_damage, transform.position);
    }
}
