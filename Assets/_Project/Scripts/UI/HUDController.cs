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
    [SerializeField] private SkillSlotUI[] _skillSlots = new SkillSlotUI[3];
    [SerializeField] private Text[] _skillEntryTexts = new Text[3];
    [SerializeField] private GameObject _skillPanel;
    [SerializeField] private GameObject _pausePanel;
    [SerializeField] private GameObject _victoryPanel;
    [SerializeField] private Text _victoryStatsText;

    [Header("Messages")]
    [SerializeField] private string _lockedDoorMessage = "Cần chìa khóa!";
    [SerializeField] private string _victoryMessage = "VICTORY!";
    [SerializeField] private string _restartHint = "Nhấn R để chơi lại";
    [SerializeField] private float _messageDuration = 2f;

    [Header("Polish")]
    [SerializeField] private int _lowHealthThreshold = 2;
    [SerializeField] private Color _healthColor = new Color(1f, 0.95f, 0.85f);
    [SerializeField] private Color _lowHealthColor = new Color(1f, 0.25f, 0.2f);
    [SerializeField] private Color _scoreColor = new Color(1f, 0.85f, 0.3f);
    [SerializeField] private Color _keyIdleColor = new Color(0.75f, 0.75f, 0.75f);
    [SerializeField] private Color _keyOwnedColor = new Color(0.4f, 1f, 0.55f);

    private const string SkillPanelActionName = "SkillPanel";
    private const string UpgradeSkill1ActionName = "UpgradeSkill1";
    private const string UpgradeSkill2ActionName = "UpgradeSkill2";
    private const string UpgradeSkill3ActionName = "UpgradeSkill3";

    private float _messageHideTime;
    private int _currentHealth;
    private int _maxHealth;
    private bool _subscribed;
    private bool _skillPanelVisible;
    private InputAction _skillPanelAction;
    private InputAction _upgradeSkill1Action;
    private InputAction _upgradeSkill2Action;
    private InputAction _upgradeSkill3Action;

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
        SubscribeSkillActions();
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
        UpdateHealthPulse();
        UpdateSkillBar();
        UpdateSkillPanel();
    }

    private void OnDisable()
    {
        Unsubscribe();
        UnsubscribeSkillActions();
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

    private void UpdateSkillBar()
    {
        if (_skillSlots == null || _playerCombat == null)
        {
            return;
        }

        for (int i = 0; i < _skillSlots.Length; i++)
        {
            SkillSlotUI slot = _skillSlots[i];
            if (slot == null)
            {
                continue;
            }

            slot.Refresh(
                _playerCombat.GetSkillLevel(i),
                _playerCombat.MaxSkillLevel,
                _playerCombat.GetSkillCooldownRemaining(i),
                _playerCombat.GetSkillCooldownFraction(i));
        }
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
        _currentHealth = current;
        _maxHealth = max;

        if (_healthText == null)
        {
            return;
        }

        int filled = Mathf.Clamp(current, 0, max);
        string hearts = new string('♥', filled) + new string('♡', Mathf.Max(0, max - filled));
        _healthText.text = $"{hearts}  {current}/{max}";
        _healthText.color = IsLowHealth ? _lowHealthColor : _healthColor;
    }

    private bool IsLowHealth => _maxHealth > 0 && _currentHealth <= _lowHealthThreshold;

    private void UpdateHealthPulse()
    {
        if (_healthText == null || !IsLowHealth)
        {
            return;
        }

        Color color = _lowHealthColor;
        color.a = Mathf.Lerp(0.5f, 1f, (Mathf.Sin(Time.unscaledTime * 9f) + 1f) * 0.5f);
        _healthText.color = color;
    }

    private void HandleScoreChanged(int score)
    {
        if (_scoreText != null)
        {
            _scoreText.text = $"Coins: {score}";
            _scoreText.color = _scoreColor;
        }
    }

    private void HandleKeyChanged(bool hasKey)
    {
        if (_keyText != null)
        {
            _keyText.text = hasKey ? "Key: Yes" : "Key: No";
            _keyText.color = hasKey ? _keyOwnedColor : _keyIdleColor;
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
        if (_victoryPanel == null)
        {
            ShowMessage(_victoryMessage, 0f);
            return;
        }

        ClearMessage();
        UpdateVictoryStats();
        SetVictoryPanelVisible(true);
        SetHint(string.Empty);
    }

    private void UpdateVictoryStats()
    {
        if (_victoryStatsText == null || _gameManager == null)
        {
            return;
        }

        int totalSeconds = Mathf.FloorToInt(_gameManager.LevelElapsedTime);
        _victoryStatsText.text =
            $"Xu: {_gameManager.Score}\nSố lần chết: {_gameManager.DeathCount}\nThời gian: {totalSeconds / 60:00}:{totalSeconds % 60:00}";
    }

    private void SetVictoryPanelVisible(bool visible)
    {
        if (_victoryPanel != null && _victoryPanel.activeSelf != visible)
        {
            _victoryPanel.SetActive(visible);
        }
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
        else
        {
            SetVictoryPanelVisible(false);

            if (state == GameManager.GameState.Playing)
            {
                ClearMessage();
                SetHint(_restartHint);
            }
        }
    }

    private void SetPausePanelVisible(bool visible)
    {
        if (_pausePanel != null && _pausePanel.activeSelf != visible)
        {
            _pausePanel.SetActive(visible);
        }
    }

    private void SubscribeSkillActions()
    {
        if (_skillPanelAction != null || _playerInput == null || _playerInput.actions == null)
        {
            return;
        }

        _skillPanelAction = _playerInput.actions.FindAction(SkillPanelActionName, false);
        _upgradeSkill1Action = _playerInput.actions.FindAction(UpgradeSkill1ActionName, false);
        _upgradeSkill2Action = _playerInput.actions.FindAction(UpgradeSkill2ActionName, false);
        _upgradeSkill3Action = _playerInput.actions.FindAction(UpgradeSkill3ActionName, false);

        if (_skillPanelAction == null || _upgradeSkill1Action == null || _upgradeSkill2Action == null || _upgradeSkill3Action == null)
        {
            Debug.LogWarning("HUDController: thiếu action SkillPanel/UpgradeSkill trong PlayerInput actions.", this);
            return;
        }

        _skillPanelAction.performed += OnSkillPanelPerformed;
        _upgradeSkill1Action.performed += OnUpgradeSkill1Performed;
        _upgradeSkill2Action.performed += OnUpgradeSkill2Performed;
        _upgradeSkill3Action.performed += OnUpgradeSkill3Performed;
    }

    private void UnsubscribeSkillActions()
    {
        if (_skillPanelAction != null)
        {
            _skillPanelAction.performed -= OnSkillPanelPerformed;
            _skillPanelAction = null;
        }

        if (_upgradeSkill1Action != null)
        {
            _upgradeSkill1Action.performed -= OnUpgradeSkill1Performed;
            _upgradeSkill1Action = null;
        }

        if (_upgradeSkill2Action != null)
        {
            _upgradeSkill2Action.performed -= OnUpgradeSkill2Performed;
            _upgradeSkill2Action = null;
        }

        if (_upgradeSkill3Action != null)
        {
            _upgradeSkill3Action.performed -= OnUpgradeSkill3Performed;
            _upgradeSkill3Action = null;
        }
    }

    private void OnSkillPanelPerformed(InputAction.CallbackContext context)
    {
        if (_gameManager != null && _gameManager.CurrentState != GameManager.GameState.Playing)
        {
            return;
        }

        SetSkillPanelVisible(!_skillPanelVisible);
    }

    private void OnUpgradeSkill1Performed(InputAction.CallbackContext context)
    {
        TryUpgradeSkill(0);
    }

    private void OnUpgradeSkill2Performed(InputAction.CallbackContext context)
    {
        TryUpgradeSkill(1);
    }

    private void OnUpgradeSkill3Performed(InputAction.CallbackContext context)
    {
        TryUpgradeSkill(2);
    }

    private void TryUpgradeSkill(int slotIndex)
    {
        if (!_skillPanelVisible || _playerCombat == null)
        {
            return;
        }

        _playerCombat.TryUpgradeSkill(slotIndex);
    }

    private void UpdateSkillPanel()
    {
        if (!_skillPanelVisible || _playerCombat == null || _skillEntryTexts == null)
        {
            return;
        }

        for (int i = 0; i < _skillEntryTexts.Length && i < 3; i++)
        {
            Text entry = _skillEntryTexts[i];
            if (entry == null)
            {
                continue;
            }

            int level = _playerCombat.GetSkillLevel(i);
            int cost = _playerCombat.GetUpgradeCost(i);
            string header = $"{i + 1}. {_playerCombat.GetSkillName(i)}  <color=#7CFC7C>Lv.{level}/{_playerCombat.MaxSkillLevel}</color>";
            string effect = _playerCombat.GetSkillEffectText(i);
            string upgrade;

            if (cost <= 0)
            {
                upgrade = "<color=#9AD0FF>Đã tối đa</color>";
            }
            else if (_gameManager != null && _gameManager.Score >= cost)
            {
                upgrade = $"<color=#FFD34D>Nhấn {i + 1} để nâng cấp ({cost} xu)</color>";
            }
            else
            {
                upgrade = $"<color=#FF8080>Cần {cost} xu để nâng cấp</color>";
            }

            entry.text = $"{header}\n{effect}\n{upgrade}";
        }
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
