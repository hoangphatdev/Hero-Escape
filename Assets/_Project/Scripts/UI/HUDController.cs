using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class HUDController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerHealth _playerHealth;
    [SerializeField] private PlayerCombat _playerCombat;
    [SerializeField] private PlayerInput _playerInput;
    [SerializeField] private GameManager _gameManager;

    [Header("UI")]
    [SerializeField] private Text _healthText;
    [SerializeField] private Text _scoreText;
    [SerializeField] private Text _keyText;
    [SerializeField] private Text _messageText;
    [SerializeField] private Text _hintText;
    [SerializeField] private Text _skillText;
    [SerializeField] private GameObject _skillPanel;
    [SerializeField] private GameObject _pausePanel;

    [Header("Messages")]
    [SerializeField] private string _lockedDoorMessage = "Cần chìa khóa!";
    [SerializeField] private string _victoryMessage = "VICTORY!";
    [SerializeField] private string _restartHint = "Nhấn R để chơi lại";
    [SerializeField] private float _messageDuration = 2f;

    private const string SkillPanelActionName = "SkillPanel";

    private float _messageHideTime;
    private bool _subscribed;
    private bool _skillPanelVisible;
    private InputAction _skillPanelAction;

    private void Awake()
    {
        if (_playerHealth == null)
        {
            _playerHealth = FindAnyObjectByType<PlayerHealth>();
        }

        if (_playerCombat == null)
        {
            _playerCombat = FindAnyObjectByType<PlayerCombat>();
        }

        if (_playerInput == null)
        {
            _playerInput = FindAnyObjectByType<PlayerInput>();
        }

        if (_gameManager == null)
        {
            _gameManager = GameManager.Instance;
        }
    }

    private void OnEnable()
    {
        Subscribe();
        SubscribeSkillPanelAction();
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
        UpdateMessage();
        UpdateSkillText();
    }

    private void OnDisable()
    {
        Unsubscribe();
        UnsubscribeSkillPanelAction();
    }

    private void UpdateMessage()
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

    private void UpdateSkillText()
    {
        if (_skillText == null || _playerCombat == null)
        {
            return;
        }

        string status =
            $"J Đánh tay: {FormatCooldown(_playerCombat.AttackCooldownRemaining)}\n" +
            $"K Dash: {FormatCooldown(_playerCombat.DashCooldownRemaining)}\n" +
            $"L Ultimate: {FormatCooldown(_playerCombat.UltimateCooldownRemaining)}";

        if (_skillText.text != status)
        {
            _skillText.text = status;
        }
    }

    private static string FormatCooldown(float remaining)
    {
        return remaining <= 0f
            ? "<color=#7CFC7C>Sẵn sàng</color>"
            : $"<color=#FFD34D>{remaining:0.0}s</color>";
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

    public void ShowTutorialMessage(string message, float duration)
    {
        if (_gameManager != null && _gameManager.CurrentState == GameManager.GameState.Victory)
        {
            return;
        }

        ShowMessage(message, duration);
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

        if (state != GameManager.GameState.Playing)
        {
            SetSkillPanelVisible(false);
        }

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

    private void SubscribeSkillPanelAction()
    {
        if (_skillPanelAction != null || _playerInput == null || _playerInput.actions == null)
        {
            return;
        }

        _skillPanelAction = _playerInput.actions.FindAction(SkillPanelActionName, false);
        if (_skillPanelAction == null)
        {
            Debug.LogWarning("HUDController: thiếu action SkillPanel trong PlayerInput actions.", this);
            return;
        }

        _skillPanelAction.performed += OnSkillPanelPerformed;
    }

    private void UnsubscribeSkillPanelAction()
    {
        if (_skillPanelAction == null)
        {
            return;
        }

        _skillPanelAction.performed -= OnSkillPanelPerformed;
        _skillPanelAction = null;
    }

    private void OnSkillPanelPerformed(InputAction.CallbackContext context)
    {
        if (_gameManager != null && _gameManager.CurrentState != GameManager.GameState.Playing)
        {
            return;
        }

        SetSkillPanelVisible(!_skillPanelVisible);
    }

    private void SetSkillPanelVisible(bool visible)
    {
        _skillPanelVisible = visible;

        if (_skillPanel != null && _skillPanel.activeSelf != visible)
        {
            _skillPanel.SetActive(visible);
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
