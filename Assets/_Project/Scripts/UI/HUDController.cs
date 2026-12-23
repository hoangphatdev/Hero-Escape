using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HUDController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerHealth _playerHealth;
    [SerializeField] private PlayerSkillController _playerSkillController;
    [SerializeField] private PlayerInput _playerInput;
    [SerializeField] private GameManager _gameManager;

    [Header("Messages")]
    [SerializeField] private string _lockedDoorMessage = "Cần chìa khóa!";
    [SerializeField] private string _bossGateMessage = "Hạ boss trước!";
    [SerializeField] private string _victoryMessage = "VICTORY!";
    [SerializeField] private string _controlsHint = "Tab: kỹ năng · Esc: tạm dừng";
    [SerializeField] private float _messageDuration = 2f;

    [Header("Polish")]
    [SerializeField] private int _lowHealthThreshold = 2;
    [SerializeField] private Color _healthColor = new Color(0.82f, 0.16f, 0.18f);
    [SerializeField] private Color _lowHealthColor = new Color(1f, 0.25f, 0.2f);
    [SerializeField] private Color _keyIdleColor = new Color(0.62f, 0.65f, 0.72f);
    [SerializeField] private Color _keyOwnedColor = new Color(0.95f, 0.78f, 0.38f);

    private const string SkillPanelActionName = "SkillPanel";
    private const string SkillPanelFooterDefault = "1–6: nâng cấp · Tab để đóng";
    private static readonly string[] UpgradeActionNames =
    {
        "UpgradeSkill1", "UpgradeSkill2", "UpgradeSkill3",
        "UpgradeSkill4", "UpgradeSkill5", "UpgradeSkill6"
    };

    private HudWidgets _widgets;
    private float _messageHideTime;
    private float _messageTargetAlpha;
    private int _currentHealth;
    private int _maxHealth;
    private bool _subscribed;
    private bool _skillPanelVisible;
    private InputAction _skillPanelAction;
    private InputAction[] _upgradeActions;
    private Action<InputAction.CallbackContext>[] _upgradeHandlers;
    private float _skillPanelFeedbackUntil;

    private float _healthTarget = 1f;
    private float _healthFill = 1f;
    private float _healthChip = 1f;
    private float _chipDelay;
    private float _damageFlash;
    private float _scorePop;
    private int _lastScore;
    private bool _scoreInitialized;
    private float _timerRefresh;

    // Domain reload đang tắt: gỡ handler cũ mỗi lần vào Play để không cộng dồn subscription.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        SceneManager.sceneLoaded -= HandleSceneLoaded;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        // HUD được dựng bằng code nên nó mất khi reload scene (R). Dựng lại sau mỗi lần load scene.
        SceneManager.sceneLoaded -= HandleSceneLoaded;
        SceneManager.sceneLoaded += HandleSceneLoaded;
        TryCreateHud();
    }

    private static void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        TryCreateHud();
    }

    private static void TryCreateHud()
    {
        if (FindAnyObjectByType<HUDController>() != null)
        {
            return;
        }

        if (FindAnyObjectByType<GameManager>() == null)
        {
            return;
        }

        GameObject hudObject = new GameObject("HUD Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));

        Canvas canvas = hudObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = hudObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        hudObject.AddComponent<HUDController>();
    }

    private void Awake()
    {
        if (_playerHealth == null)
        {
            _playerHealth = FindAnyObjectByType<PlayerHealth>();
        }

        if (_playerSkillController == null)
        {
            _playerSkillController = FindAnyObjectByType<PlayerSkillController>();
        }

        if (_playerInput == null)
        {
            _playerInput = FindAnyObjectByType<PlayerInput>();
        }

        if (_gameManager == null)
        {
            _gameManager = GameManager.Instance;
        }

        _widgets = RpgHUDBuilder.Build(transform);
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
        SetHint(_controlsHint);
    }

    private void Update()
    {
        UpdateHealthVisuals();
        UpdateMessage();
        UpdateTimer();
        UpdateScorePop();
        UpdateSkillBar();
        UpdateSkillPanel();
    }

    private void OnDisable()
    {
        Unsubscribe();
        UnsubscribeSkillActions();
    }

    private void UpdateHealthVisuals()
    {
        if (_widgets == null)
        {
            return;
        }

        float deltaTime = Time.unscaledDeltaTime;
        _healthFill = Mathf.Lerp(_healthFill, _healthTarget, 1f - Mathf.Exp(-12f * deltaTime));

        if (_chipDelay > 0f)
        {
            _chipDelay -= deltaTime;
        }
        else
        {
            _healthChip = Mathf.Lerp(_healthChip, _healthTarget, 1f - Mathf.Exp(-4f * deltaTime));
        }

        _healthChip = Mathf.Max(_healthChip, _healthFill);

        if (_widgets.HealthFill != null)
        {
            _widgets.HealthFill.fillAmount = _healthFill;
            _widgets.HealthFill.color = Color.Lerp(_healthColor, _lowHealthColor, IsLowHealth ? 1f : 0f);
        }

        if (_widgets.HealthChip != null)
        {
            _widgets.HealthChip.fillAmount = _healthChip;
        }

        _damageFlash = Mathf.MoveTowards(_damageFlash, 0f, deltaTime * 2.5f);
        float lowPulse = IsLowHealth ? (Mathf.Sin(Time.unscaledTime * 6f) + 1f) * 0.5f : 0f;

        if (_widgets.HealthGlow != null)
        {
            Color glow = _lowHealthColor;
            glow.a = Mathf.Clamp01(Mathf.Max(_damageFlash, lowPulse * 0.8f)) * 0.45f;
            _widgets.HealthGlow.color = glow;
        }

        if (_widgets.LowHealthVignette != null)
        {
            Color vignette = HudTheme.Danger;
            vignette.a = lowPulse * 0.35f + _damageFlash * 0.18f;
            _widgets.LowHealthVignette.color = vignette;
        }
    }

    private void UpdateMessage()
    {
        if (_widgets == null || _widgets.MessageGroup == null)
        {
            return;
        }

        if (_messageTargetAlpha > 0f && Time.unscaledTime >= _messageHideTime)
        {
            _messageTargetAlpha = 0f;
        }

        _widgets.MessageGroup.alpha = Mathf.MoveTowards(_widgets.MessageGroup.alpha, _messageTargetAlpha,
            Time.unscaledDeltaTime * 6f);

        if (_messageTargetAlpha <= 0f && _widgets.MessageGroup.alpha <= 0.01f && _widgets.MessageText != null)
        {
            _widgets.MessageText.text = string.Empty;
        }
    }

    private void UpdateTimer()
    {
        if (_widgets == null || _widgets.TimerText == null || _gameManager == null)
        {
            return;
        }

        _timerRefresh -= Time.unscaledDeltaTime;
        if (_timerRefresh > 0f)
        {
            return;
        }

        _timerRefresh = 0.2f;
        int totalSeconds = Mathf.FloorToInt(_gameManager.LevelElapsedTime);
        _widgets.TimerText.text = $"{totalSeconds / 60:00}:{totalSeconds % 60:00}";
    }

    private void UpdateScorePop()
    {
        if (_widgets == null || _widgets.ScorePill == null)
        {
            return;
        }

        _scorePop = Mathf.MoveTowards(_scorePop, 0f, Time.unscaledDeltaTime * 5f);
        float scale = 1f + 0.18f * _scorePop;
        _widgets.ScorePill.localScale = new Vector3(scale, scale, 1f);
    }

    private void UpdateSkillBar()
    {
        if (_widgets == null || _widgets.SkillSlots == null || _playerSkillController == null)
        {
            return;
        }

        int skillCount = _playerSkillController.SkillCount;
        int maxLevel = _playerSkillController.MaxSkillLevel;
        for (int i = 0; i < _widgets.SkillSlots.Length; i++)
        {
            SkillSlotUI slot = _widgets.SkillSlots[i];
            if (slot == null)
            {
                continue;
            }

            float remaining = i < skillCount ? _playerSkillController.GetCooldownRemaining(i) : 0f;
            float fraction = i < skillCount ? _playerSkillController.GetCooldownFraction(i) : 0f;
            int level = i < skillCount ? _playerSkillController.GetSkillLevel(i) : 1;
            slot.Refresh(remaining, fraction, level, maxLevel);
        }
    }

    private void UpdateSkillPanel()
    {
        if (!_skillPanelVisible || _playerSkillController == null || _widgets == null)
        {
            return;
        }

        if (_widgets.SkillPanelFooterText != null && _skillPanelFeedbackUntil > 0f &&
            Time.unscaledTime >= _skillPanelFeedbackUntil)
        {
            _skillPanelFeedbackUntil = 0f;
            _widgets.SkillPanelFooterText.text = SkillPanelFooterDefault;
            _widgets.SkillPanelFooterText.color = HudTheme.TextMuted;
        }

        if (_widgets.SkillEntryTexts == null)
        {
            return;
        }

        int skillCount = _playerSkillController.SkillCount;
        int maxLevel = _playerSkillController.MaxSkillLevel;
        for (int i = 0; i < _widgets.SkillEntryTexts.Length; i++)
        {
            Text entry = _widgets.SkillEntryTexts[i];
            if (entry == null)
            {
                continue;
            }

            if (i >= skillCount)
            {
                entry.text = string.Empty;
                continue;
            }

            SkillDataSO data = _playerSkillController.GetSkillData(i);
            float remaining = _playerSkillController.GetCooldownRemaining(i);
            entry.text = SkillDisplay.GetCardText(i, data, remaining,
                _playerSkillController.GetSkillLevel(i), maxLevel,
                _playerSkillController.GetUpgradeCost(i),
                _playerSkillController.GetEffectiveDamage(i),
                _playerSkillController.GetEffectiveCooldown(i));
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
            _gameManager.OnBossGateAttempt += HandleBossGateAttempt;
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
            _gameManager.OnBossGateAttempt -= HandleBossGateAttempt;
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
        _healthTarget = max > 0 ? Mathf.Clamp01(current / (float)max) : 0f;

        if (_healthTarget < _healthFill - 0.001f)
        {
            _chipDelay = 0.35f;
            _damageFlash = 1f;
        }
        else if (_healthTarget > _healthFill)
        {
            _healthFill = _healthTarget;
            _healthChip = _healthTarget;
        }

        if (_widgets == null || _widgets.HealthText == null)
        {
            return;
        }

        _widgets.HealthText.text = $"{current} / {max}";
        _widgets.HealthText.color = IsLowHealth ? _lowHealthColor : HudTheme.TextMuted;
    }

    private bool IsLowHealth => _maxHealth > 0 && _currentHealth <= _lowHealthThreshold;

    private void HandleScoreChanged(int score)
    {
        if (_widgets == null || _widgets.ScoreText == null)
        {
            return;
        }

        _widgets.ScoreText.text = score.ToString();

        if (_scoreInitialized && score != _lastScore)
        {
            _scorePop = 1f;
        }

        _lastScore = score;
        _scoreInitialized = true;
    }

    private void HandleKeyChanged(bool hasKey)
    {
        if (_widgets == null || _widgets.KeyText == null)
        {
            return;
        }

        Color color = hasKey ? _keyOwnedColor : _keyIdleColor;
        _widgets.KeyText.text = "KEY";
        _widgets.KeyText.color = color;

        if (_widgets.KeyIcon != null)
        {
            _widgets.KeyIcon.color = color;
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

    private void HandleBossGateAttempt()
    {
        ShowMessage(_bossGateMessage, _messageDuration);
    }

    private void HandleVictory()
    {
        if (_widgets == null || _widgets.VictoryPanel == null)
        {
            ShowMessage(_victoryMessage, 0f);
            return;
        }

        ClearMessage();
        UpdateVictoryStats();
        UpdateVictoryTexts();
        SetVictoryPanelVisible(true);
        SetHint(string.Empty);
    }

    private void UpdateVictoryTexts()
    {
        if (_widgets == null)
        {
            return;
        }

        string currentScene = SceneManager.GetActiveScene().name;
        int levelNumber = Mathf.Max(0, LevelFlow.GetIndex(currentScene)) + 1;
        string nextScene;
        bool hasNextLevel = LevelFlow.TryGetNextScene(currentScene, out nextScene);

        if (_widgets.VictorySubtitleText != null)
        {
            _widgets.VictorySubtitleText.text = hasNextLevel
                ? $"Màn {levelNumber} hoàn thành"
                : "Bạn đã phá đảo Hero Escape!";
        }

        if (_widgets.VictoryHintText != null)
        {
            _widgets.VictoryHintText.text = hasNextLevel
                ? $"Đang chuyển sang màn {levelNumber + 1}..."
                : "R: chơi lại · M: về Menu";
        }
    }

    private void UpdateVictoryStats()
    {
        if (_widgets == null || _widgets.VictoryStatsText == null || _gameManager == null)
        {
            return;
        }

        int totalSeconds = Mathf.FloorToInt(_gameManager.LevelElapsedTime);
        _widgets.VictoryStatsText.text =
            $"Xu: {_gameManager.Score}\nSố lần chết: {_gameManager.DeathCount}\nThời gian: {totalSeconds / 60:00}:{totalSeconds % 60:00}";
    }

    private void SetVictoryPanelVisible(bool visible)
    {
        if (_widgets != null && _widgets.VictoryPanel != null && _widgets.VictoryPanel.activeSelf != visible)
        {
            _widgets.VictoryPanel.SetActive(visible);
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
                SetHint(_controlsHint);
            }
        }
    }

    private void SetPausePanelVisible(bool visible)
    {
        if (_widgets != null && _widgets.PausePanel != null && _widgets.PausePanel.activeSelf != visible)
        {
            _widgets.PausePanel.SetActive(visible);
        }
    }

    private void SubscribeSkillActions()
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

        _upgradeActions = new InputAction[UpgradeActionNames.Length];
        _upgradeHandlers = new Action<InputAction.CallbackContext>[UpgradeActionNames.Length];
        for (int i = 0; i < UpgradeActionNames.Length; i++)
        {
            InputAction action = _playerInput.actions.FindAction(UpgradeActionNames[i], false);
            if (action == null)
            {
                Debug.LogWarning($"HUDController: thiếu action {UpgradeActionNames[i]} trong PlayerInput actions.", this);
                continue;
            }

            int skillIndex = i;
            Action<InputAction.CallbackContext> handler = context => OnUpgradePerformed(skillIndex);
            _upgradeActions[i] = action;
            _upgradeHandlers[i] = handler;
            action.performed += handler;
        }
    }

    private void UnsubscribeSkillActions()
    {
        if (_skillPanelAction != null)
        {
            _skillPanelAction.performed -= OnSkillPanelPerformed;
            _skillPanelAction = null;
        }

        if (_upgradeActions != null)
        {
            for (int i = 0; i < _upgradeActions.Length; i++)
            {
                if (_upgradeActions[i] != null && _upgradeHandlers[i] != null)
                {
                    _upgradeActions[i].performed -= _upgradeHandlers[i];
                }

                _upgradeActions[i] = null;
                _upgradeHandlers[i] = null;
            }

            _upgradeActions = null;
            _upgradeHandlers = null;
        }
    }

    private void OnUpgradePerformed(int skillIndex)
    {
        if (!_skillPanelVisible || _playerSkillController == null)
        {
            return;
        }

        if (_gameManager != null && _gameManager.CurrentState != GameManager.GameState.Playing)
        {
            return;
        }

        if (_playerSkillController.GetSkillData(skillIndex) == null)
        {
            return;
        }

        int level = _playerSkillController.GetSkillLevel(skillIndex);
        int maxLevel = _playerSkillController.MaxSkillLevel;
        string skillName = SkillDisplay.GetName(skillIndex);

        if (level >= maxLevel)
        {
            ShowSkillPanelFeedback($"{skillName} đã đạt cấp tối đa");
            return;
        }

        int cost = _playerSkillController.GetUpgradeCost(skillIndex);
        if (_playerSkillController.TryUpgradeSkill(skillIndex))
        {
            ShowSkillPanelFeedback($"Đã nâng {skillName} lên Lv.{level + 1}");
        }
        else
        {
            ShowSkillPanelFeedback($"Không đủ xu! Cần {cost} xu");
        }
    }

    private void ShowSkillPanelFeedback(string message)
    {
        if (_widgets == null || _widgets.SkillPanelFooterText == null)
        {
            return;
        }

        _widgets.SkillPanelFooterText.text = message;
        _widgets.SkillPanelFooterText.color = HudTheme.Gold;
        _skillPanelFeedbackUntil = Time.unscaledTime + 1.8f;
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

        if (!visible)
        {
            _skillPanelFeedbackUntil = 0f;
            if (_widgets != null && _widgets.SkillPanelFooterText != null)
            {
                _widgets.SkillPanelFooterText.text = SkillPanelFooterDefault;
                _widgets.SkillPanelFooterText.color = HudTheme.TextMuted;
            }
        }

        if (_widgets != null && _widgets.SkillPanel != null && _widgets.SkillPanel.activeSelf != visible)
        {
            _widgets.SkillPanel.SetActive(visible);
        }
    }

    private void ShowMessage(string message, float duration)
    {
        if (_widgets == null || _widgets.MessageText == null)
        {
            return;
        }

        _widgets.MessageText.text = message;
        _messageHideTime = duration > 0f ? Time.unscaledTime + duration : float.PositiveInfinity;
        _messageTargetAlpha = 1f;
    }

    private void ClearMessage()
    {
        _messageTargetAlpha = 0f;
        _messageHideTime = 0f;
    }

    private void SetHint(string hint)
    {
        if (_widgets != null && _widgets.HintText != null)
        {
            _widgets.HintText.text = hint;
        }
    }
}
