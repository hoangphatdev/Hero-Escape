using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class KeyPickup : MonoBehaviour
{
    private bool _collected;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_collected || !other.CompareTag("Player"))
        {
            return;
        }

        if (GameManager.Instance == null || GameManager.Instance.HasKey)
        {
            return;
        }

        _collected = true;
        GameManager.Instance.CollectKey();
        AudioManager.Instance?.PlayKey();
        Destroy(gameObject);
    }
}
