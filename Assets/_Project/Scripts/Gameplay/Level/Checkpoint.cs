using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Checkpoint : MonoBehaviour
{
    [SerializeField] private Color _activatedColor = new Color(0.35f, 1f, 0.45f, 1f);
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private float _pulseDuration = 0.4f;
    [SerializeField] private float _pulseScale = 0.25f;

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
        AudioManager.Instance?.PlayCheckpoint();

        if (_spriteRenderer != null)
        {
            _spriteRenderer.color = _activatedColor;
        }

        StartCoroutine(PulseRoutine());
    }

    private IEnumerator PulseRoutine()
    {
        Vector3 baseScale = transform.localScale;
        float elapsed = 0f;
        float duration = Mathf.Max(0.01f, _pulseDuration);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float scale = 1f + _pulseScale * Mathf.Sin(t * Mathf.PI);
            transform.localScale = baseScale * scale;
            yield return null;
        }

        transform.localScale = baseScale;
    }
}
