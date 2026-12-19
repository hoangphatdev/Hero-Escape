using UnityEngine;
using UnityEngine.UI;

public class HUDController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerHealth _playerHealth;
    [SerializeField] private GameManager _gameManager;

    [Header("UI")]
    [SerializeField] private Text _healthText;
    [SerializeField] private Text _scoreText;
    [SerializeField] private Text _keyText;
    [SerializeField] private Text _messageText;
    [SerializeField] private Text _hintText;
    [SerializeField] private GameObject _pausePanel;

    [Header("Messages")]
    [SerializeField] private string _lockedDoorMessage = "Cần chìa khóa!";
    [SerializeField] private string _victoryMessage = "VICTORY!";
    [SerializeField] private string _restartHint = "Nhấn R để chơi lại";
    [SerializeField] private float _messageDuration = 2f;

    private float _messageHideTime;
    private bool _subscribed;

    private void Awake()
    {
        if (_playerHealth == null)
        {
            _playerHealth = FindAnyObjectByType<PlayerHealth>();
        }

        if (_gameManager == null)
        {
            _gameManager = GameManager.Instance;
        }
    }

    private void OnEnable()
    {
        Subscribe();
    }

    private void Start()
    {
        if (_gameManager == null)
        {
            _gameManager = GameManager.Instance;
        }

        Subscribe();
        RefreshAll();
        SetHint(_restartHint);
    }

    private void Update()
    {
        if (_messageText == null || string.IsNullOrEmpty(_messageText.text))
        {
            return;
        }

        if (Time.time >= _messageHideTime)
        {
            _messageText.text = string.Empty;
        }
    }

    private void OnDisable()
    {
        Unsubscribe();
    }

    private void Subscribe()
    {
        if (_subscribed)
        {
            return;
        }

        if (_playerHealth != null)
        {
            _playerHealth.OnHealthChanged += HandleHealthChanged;
        }

        if (_gameManager != null)
        {
            _gameManager.OnScoreChanged += HandleScoreChanged;
            _gameManager.OnKeyChanged += HandleKeyChanged;
            _gameManager.OnStateChanged += HandleStateChanged;
            _gameManager.OnVictory += HandleVictory;
            _gameManager.OnLockedDoorAttempt += HandleLockedDoorAttempt;
        }

        _subscribed = true;
    }

    private void Unsubscribe()
    {
        if (!_subscribed)
        {
            return;
        }

        if (_playerHealth != null)
        {
            _playerHealth.OnHealthChanged -= HandleHealthChanged;
        }

        if (_gameManager != null)
        {
            _gameManager.OnScoreChanged -= HandleScoreChanged;
            _gameManager.OnKeyChanged -= HandleKeyChanged;
            _gameManager.OnStateChanged -= HandleStateChanged;
            _gameManager.OnVictory -= HandleVictory;
            _gameManager.OnLockedDoorAttempt -= HandleLockedDoorAttempt;
        }

        _subscribed = false;
    }

    private void RefreshAll()
    {
        if (_playerHealth != null)
        {
            HandleHealthChanged(_playerHealth.CurrentHealth, _playerHealth.MaxHealth);
        }

        if (_gameManager != null)
        {
            HandleScoreChanged(_gameManager.Score);
            HandleKeyChanged(_gameManager.HasKey);
            HandleStateChanged(_gameManager.CurrentState);
        }
    }

    private void HandleHealthChanged(int current, int max)
    {
        if (_healthText != null)
        {
            _healthText.text = $"HP: {current}/{max}";
        }
    }

    private void HandleScoreChanged(int score)
    {
        if (_scoreText != null)
        {
            _scoreText.text = $"Coins: {score}";
        }
    }

    private void HandleKeyChanged(bool hasKey)
    {
        if (_keyText != null)
        {
            _keyText.text = hasKey ? "Key: Yes" : "Key: No";
        }
    }

    private void HandleLockedDoorAttempt()
    {
        ShowMessage(_lockedDoorMessage, _messageDuration);
    }

    private void HandleVictory()
    {
        ShowMessage(_victoryMessage, 0f);
    }

    private void HandleStateChanged(GameManager.GameState state)
    {
        SetPausePanelVisible(state == GameManager.GameState.Paused);

        if (state == GameManager.GameState.Victory)
        {
            HandleVictory();
        }
        else if (state == GameManager.GameState.Playing)
        {
            ClearMessage();
        }
    }

    private void SetPausePanelVisible(bool visible)
    {
        if (_pausePanel != null && _pausePanel.activeSelf != visible)
        {
            _pausePanel.SetActive(visible);
        }
    }

    private void ShowMessage(string message, float duration)
    {
        if (_messageText == null)
        {
            return;
        }

        _messageText.text = message;
        _messageHideTime = duration > 0f ? Time.time + duration : float.PositiveInfinity;
    }

    private void ClearMessage()
    {
        if (_messageText != null)
        {
            _messageText.text = string.Empty;
        }

        _messageHideTime = 0f;
    }

    private void SetHint(string hint)
    {
        if (_hintText != null)
        {
            _hintText.text = hint;
        }
    }
}
