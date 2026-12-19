using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Coin : MonoBehaviour
{
    [SerializeField] private int _scoreValue = 1;

    private bool _collected;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_collected || !other.CompareTag("Player"))
        {
            return;
        }

        if (GameManager.Instance == null)
        {
            return;
        }

        _collected = true;
        GameManager.Instance.AddScore(_scoreValue);
        AudioManager.Instance?.PlayCoin();
        Destroy(gameObject);
    }
}
