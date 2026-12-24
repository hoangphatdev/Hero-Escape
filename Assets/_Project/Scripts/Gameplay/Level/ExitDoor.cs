using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class ExitDoor : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private Color _unlockedColor = new Color(0.4f, 1f, 0.5f, 1f);
    [SerializeField] private Color _lockedFlashColor = new Color(1f, 0.3f, 0.3f, 1f);
    [SerializeField] private float _flashDuration = 0.15f;
    [SerializeField] private float _openPulseDuration = 0.5f;

    private Color _baseColor;
    private bool _victoryTriggered;
    private Coroutine _feedbackRoutine;

    private void Awake()
    {
        if (_spriteRenderer == null)
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
        }

        if (_spriteRenderer != null)
        {
            _baseColor = _spriteRenderer.color;
        }
    }

    private void Start()
    {
        if (GameManager.Instance == null)
        {
            return;
        }

        // Đăng ký ở Start (sau Awake của GameManager) để không lỡ event OnKeyChanged khi load save.
        GameManager.Instance.OnKeyChanged -= HandleKeyChanged;
        GameManager.Instance.OnKeyChanged += HandleKeyChanged;
        BossController.OnBossDefeated -= HandleBossDefeated;
        BossController.OnBossDefeated += HandleBossDefeated;

        if (GameManager.Instance.HasKey && !BossController.IsAnyBossAlive)
        {
            SetColor(_unlockedColor);
        }
    }

    private void OnDisable()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnKeyChanged -= HandleKeyChanged;
        }

        BossController.OnBossDefeated -= HandleBossDefeated;

        if (_feedbackRoutine != null)
        {
            StopCoroutine(_feedbackRoutine);
            _feedbackRoutine = null;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        if (GameManager.Instance == null)
        {
            Debug.LogWarning("ExitDoor: không tìm thấy GameManager trong scene.", this);
            return;
        }

        if (GameManager.Instance.CurrentState != GameManager.GameState.Playing)
        {
            return;
        }

        if (BossController.IsAnyBossAlive)
        {
            StartFeedback(LockedFeedbackRoutine());
            GameManager.Instance.NotifyBossGateAttempt();
            AudioManager.Instance?.PlayLocked();
            return;
        }

        if (GameManager.Instance.HasKey)
        {
            if (_victoryTriggered)
            {
                return;
            }

            _victoryTriggered = true;
            StartFeedback(OpenFeedbackRoutine());
            AudioManager.Instance?.PlayDoorOpen();
            GameManager.Instance.Win();
        }
        else
        {
            StartFeedback(LockedFeedbackRoutine());
            GameManager.Instance.NotifyLockedDoorAttempt();
            AudioManager.Instance?.PlayLocked();
        }
    }

    private void HandleKeyChanged(bool hasKey)
    {
        if (hasKey && !BossController.IsAnyBossAlive)
        {
            SetColor(_unlockedColor);
        }
    }

    private void HandleBossDefeated()
    {
        if (GameManager.Instance != null && GameManager.Instance.HasKey)
        {
            SetColor(_unlockedColor);
        }
    }

    private void StartFeedback(IEnumerator routine)
    {
        if (_feedbackRoutine != null)
        {
            StopCoroutine(_feedbackRoutine);
        }

        _feedbackRoutine = StartCoroutine(routine);
    }

    private IEnumerator LockedFeedbackRoutine()
    {
        SetColor(_lockedFlashColor);
        yield return new WaitForSeconds(Mathf.Max(0.01f, _flashDuration));

        Color current = GameManager.Instance != null && GameManager.Instance.HasKey && !BossController.IsAnyBossAlive
            ? _unlockedColor
            : _baseColor;
        SetColor(current);
        _feedbackRoutine = null;
    }

    private IEnumerator OpenFeedbackRoutine()
    {
        Vector3 baseScale = transform.localScale;
        float elapsed = 0f;
        float duration = Mathf.Max(0.01f, _openPulseDuration);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float scale = 1f + 0.3f * Mathf.Sin(t * Mathf.PI);
            transform.localScale = baseScale * scale;
            SetColor(Color.Lerp(_unlockedColor, Color.white, Mathf.Sin(t * Mathf.PI)));
            yield return null;
        }

        transform.localScale = baseScale;
        SetColor(_unlockedColor);
        _feedbackRoutine = null;
    }

    private void SetColor(Color color)
    {
        if (_spriteRenderer != null)
        {
            _spriteRenderer.color = color;
        }
    }
}
