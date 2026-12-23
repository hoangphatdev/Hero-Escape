using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class HealthPickup : MonoBehaviour
{
    [SerializeField] private int _healAmount = 1;

    private bool _collected;
    private string _saveId;

    private void Awake()
    {
        _saveId = SaveSystem.GetObjectId(gameObject);
    }

    private void Start()
    {
        if (!SaveSystem.IsPickupCollected(_saveId))
        {
            return;
        }

        _collected = true;
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryCollect(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        TryCollect(other);
    }

    private void TryCollect(Collider2D other)
    {
        if (_collected || !other.CompareTag("Player"))
        {
            return;
        }

        PlayerHealth playerHealth = other.GetComponentInParent<PlayerHealth>();
        if (playerHealth == null || playerHealth.IsDead || playerHealth.CurrentHealth >= playerHealth.MaxHealth)
        {
            return;
        }

        _collected = true;
        SaveSystem.MarkPickupCollected(_saveId);
        playerHealth.Heal(_healAmount);
        AudioManager.Instance?.PlayHealth();
        Destroy(gameObject);
    }
}
