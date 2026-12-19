using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Checkpoint : MonoBehaviour
{
    [SerializeField] private Color _activatedColor = new Color(0.35f, 1f, 0.45f, 1f);
    [SerializeField] private SpriteRenderer _spriteRenderer;

    private bool _activated;

    private void Awake()
    {
        if (_spriteRenderer == null)
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_activated || !other.CompareTag("Player"))
        {
            return;
        }

        if (GameManager.Instance == null)
        {
            Debug.LogWarning("Checkpoint: không tìm thấy GameManager trong scene.", this);
            return;
        }

        _activated = true;
        GameManager.Instance.SetCheckpoint(transform.position);

        if (_spriteRenderer != null)
        {
            _spriteRenderer.color = _activatedColor;
        }
    }
}
