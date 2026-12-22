using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class HUDController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerHealth _playerHealth;
    [SerializeField] private PlayerSkillController _playerSkillController;
    [SerializeField] private PlayerInput _playerInput;
    [SerializeField] private GameManager _gameManager;

    [Header("UI")]
    [SerializeField] private Text _healthText;
    [SerializeField] private Text _scoreText;
    [SerializeField] private Text _keyText;
    [SerializeField] private Text _messageText;
    [SerializeField] private Text _hintText;
    [SerializeField] private SkillSlotUI[] _skillSlots = new SkillSlotUI[6];
    [SerializeField] private Text[] _skillEntryTexts = new Text[6];
    [SerializeField] private GameObject _skillPanel;
    [SerializeField] private GameObject _pausePanel;
    [SerializeField] private GameObject _victoryPanel;
    [SerializeField] private Text _victoryStatsText;

    [Header("Messages")]
    [SerializeField] private string _lockedDoorMessage = "Cần chìa khóa!";
    [SerializeField] private string _victoryMessage = "VICTORY!";
    [SerializeField] private string _controlsHint = "Tab: kỹ năng · Esc: tạm dừng";
    [SerializeField] private float _messageDuration = 2f;

    [Header("Polish")]
    [SerializeField] private int _lowHealthThreshold = 2;
    [SerializeField] private Color _healthColor = new Color(1f, 0.95f, 0.85f);
    [SerializeField] private Color _lowHealthColor = new Color(1f, 0.25f, 0.2f);
    [SerializeField] private Color _scoreColor = new Color(1f, 0.85f, 0.3f);
    [SerializeField] private Color _keyIdleColor = new Color(0.75f, 0.75f, 0.75f);
    [SerializeField] private Color _keyOwnedColor = new Color(0.4f, 1f, 0.55f);

    private const string SkillPanelActionName = "SkillPanel";

    private float _messageHideTime;
    private int _currentHealth;
    private int _maxHealth;
    private bool _subscribed;
    private bool _skillPanelVisible;
    private InputAction _skillPanelAction;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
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

        if (_healthText == null)
        {
            BuildRuntimeUI();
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
        SetHint(_controlsHint);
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
        if (_skillSlots == null || _playerSkillController == null)
        {
            return;
        }

        int skillCount = _playerSkillController.SkillCount;
        for (int i = 0; i < _skillSlots.Length; i++)
        {
            SkillSlotUI slot = _skillSlots[i];
            if (slot == null)
            {
                continue;
            }

            float cooldownRemaining = i < skillCount ? _playerSkillController.GetCooldownRemaining(i) : 0f;
            float cooldownFraction = i < skillCount ? _playerSkillController.GetCooldownFraction(i) : 0f;
            slot.Refresh(cooldownRemaining, cooldownFraction);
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
                SetHint(_controlsHint);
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

        if (_skillPanelAction == null)
        {
            Debug.LogWarning("HUDController: thiếu action SkillPanel trong PlayerInput actions.", this);
            return;
        }

        _skillPanelAction.performed += OnSkillPanelPerformed;
    }

    private void UnsubscribeSkillActions()
    {
        if (_skillPanelAction != null)
        {
            _skillPanelAction.performed -= OnSkillPanelPerformed;
            _skillPanelAction = null;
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

    private void UpdateSkillPanel()
    {
        if (!_skillPanelVisible || _playerSkillController == null || _skillEntryTexts == null)
        {
            return;
        }

        int skillCount = _playerSkillController.SkillCount;
        for (int i = 0; i < _skillEntryTexts.Length; i++)
        {
            Text entry = _skillEntryTexts[i];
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
            float cooldownRemaining = _playerSkillController.GetCooldownRemaining(i);
            entry.text = SkillDisplay.GetEntryText(i, data, cooldownRemaining);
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

    // ------------------------------------------------------------------
    // Runtime UI (HUD tự dựng khi scene chưa có HUD Canvas)
    // ------------------------------------------------------------------

    private static readonly Color PanelColor = new Color(0.05f, 0.06f, 0.09f, 0.94f);
    private static readonly Color SlotColor = new Color(0.05f, 0.06f, 0.1f, 0.92f);
    private static readonly Color GoldColor = new Color(1f, 0.85f, 0.3f, 1f);

    private static readonly string[] SkillKeys = { "J", "K", "L", "U", "I", "O" };
    private static readonly string[] SkillShortNames = { "Chém", "Lướt", "Nổ", "Kiếm khí", "Vùng lửa", "Khiên" };

    private static readonly Color[] SkillIconColors =
    {
        new Color(0.95f, 0.75f, 0.3f, 1f),
        new Color(0.35f, 0.75f, 1f, 1f),
        new Color(1f, 0.5f, 0.25f, 1f),
        new Color(0.65f, 0.9f, 0.45f, 1f),
        new Color(0.9f, 0.35f, 0.3f, 1f),
        new Color(0.55f, 0.65f, 1f, 1f)
    };

    private void BuildRuntimeUI()
    {
        Transform root = transform;

        _healthText = CreateText(root, "Health Text", new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(24f, -20f), new Vector2(500f, 44f), 34, TextAnchor.MiddleLeft,
            _healthColor, FontStyle.Bold, "HP: 5/5");

        _scoreText = CreateText(root, "Score Text", new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(24f, -70f), new Vector2(500f, 44f), 34, TextAnchor.MiddleLeft,
            _scoreColor, FontStyle.Bold, "Coins: 0");

        _keyText = CreateText(root, "Key Text", new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(24f, -120f), new Vector2(500f, 44f), 34, TextAnchor.MiddleLeft,
            _keyIdleColor, FontStyle.Bold, "Key: No");

        _messageText = CreateText(root, "Message Text", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(0f, 40f), new Vector2(1200f, 120f), 60, TextAnchor.MiddleCenter,
            GoldColor, FontStyle.Bold);

        _hintText = CreateText(root, "Hint Text", new Vector2(1f, 0f), new Vector2(1f, 0f),
            new Vector2(-24f, 24f), new Vector2(500f, 44f), 28, TextAnchor.LowerRight,
            new Color(1f, 1f, 1f, 0.85f), FontStyle.Normal);

        BuildSkillBar(root);
        BuildSkillPanel(root);
        BuildPausePanel(root);
        BuildVictoryPanel(root);
    }

    private void BuildSkillBar(Transform root)
    {
        GameObject barObject = new GameObject("Skill Bar", typeof(RectTransform));
        barObject.transform.SetParent(root, false);

        RectTransform barRect = barObject.GetComponent<RectTransform>();
        barRect.anchorMin = new Vector2(0.5f, 0f);
        barRect.anchorMax = new Vector2(0.5f, 0f);
        barRect.pivot = new Vector2(0.5f, 0f);
        barRect.anchoredPosition = new Vector2(0f, 16f);
        barRect.sizeDelta = new Vector2(620f, 120f);

        _skillSlots = new SkillSlotUI[SkillKeys.Length];
        for (int i = 0; i < SkillKeys.Length; i++)
        {
            _skillSlots[i] = BuildSkillSlot(barRect, i);
        }
    }

    private SkillSlotUI BuildSkillSlot(Transform parent, int index)
    {
        GameObject slotObject = new GameObject($"Skill Slot {SkillKeys[index]}",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Outline));
        slotObject.transform.SetParent(parent, false);

        RectTransform slotRect = slotObject.GetComponent<RectTransform>();
        slotRect.anchorMin = new Vector2(0.5f, 0f);
        slotRect.anchorMax = new Vector2(0.5f, 0f);
        slotRect.pivot = new Vector2(0.5f, 0f);
        slotRect.anchoredPosition = new Vector2((index - 2.5f) * 100f, 26f);
        slotRect.sizeDelta = new Vector2(84f, 84f);

        Image background = slotObject.GetComponent<Image>();
        background.color = SlotColor;

        Outline outline = slotObject.GetComponent<Outline>();
        outline.effectColor = GoldColor;
        outline.effectDistance = new Vector2(2f, -2f);

        Image icon = CreateImage(slotRect, "Icon", SkillIconColors[index]);
        CreateText(icon.transform, "Icon Letter", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero,
            40, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold, (index + 1).ToString());

        Image overlay = CreateImage(slotRect, "Cooldown Overlay", new Color(0f, 0f, 0f, 0.72f));
        overlay.type = Image.Type.Filled;
        overlay.fillMethod = Image.FillMethod.Radial360;
        overlay.fillOrigin = (int)Image.Origin360.Top;
        overlay.fillClockwise = false;
        overlay.fillAmount = 0f;

        CreateText(slotRect, "Cooldown Text", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero,
            24, TextAnchor.MiddleCenter, GoldColor, FontStyle.Bold);

        CreateText(slotRect, "Key Label", new Vector2(1f, 0f), new Vector2(1f, 0f),
            new Vector2(-4f, 4f), new Vector2(40f, 20f), 16, TextAnchor.MiddleRight,
            GoldColor, FontStyle.Bold, SkillKeys[index]);

        CreateText(slotRect, "Level Text", new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(4f, -4f), new Vector2(40f, 18f), 12, TextAnchor.MiddleLeft,
            Color.white, FontStyle.Bold);

        CreateText(slotRect, "Name Text", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
            new Vector2(0f, -16f), new Vector2(120f, 16f), 13, TextAnchor.MiddleCenter,
            new Color(0.85f, 0.85f, 0.9f), FontStyle.Normal, SkillShortNames[index]);

        return slotObject.AddComponent<SkillSlotUI>();
    }

    private void BuildSkillPanel(Transform root)
    {
        GameObject panel = CreatePanel(root, "Skill Panel", PanelColor, false);
        RectTransform rect = (RectTransform)panel.transform;
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = new Vector2(1100f, 720f);

        CreateText(panel.transform, "Skill Title", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(0f, 290f), new Vector2(1000f, 80f), 54, TextAnchor.MiddleCenter,
            GoldColor, FontStyle.Bold, "KỸ NĂNG");

        _skillEntryTexts = new Text[SkillKeys.Length];
        for (int i = 0; i < SkillKeys.Length; i++)
        {
            _skillEntryTexts[i] = CreateText(panel.transform, $"Skill Entry {i + 1}",
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, 170f - i * 82f), new Vector2(1000f, 76f), 22,
                TextAnchor.MiddleLeft, Color.white, FontStyle.Normal);
        }

        CreateText(panel.transform, "Skill Panel Hint", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(0f, -310f), new Vector2(1000f, 60f), 26, TextAnchor.MiddleCenter,
            new Color(0.8f, 0.8f, 0.8f), FontStyle.Normal, "Tab để đóng");

        _skillPanel = panel;
        panel.SetActive(false);
    }

    private void BuildPausePanel(Transform root)
    {
        GameObject panel = CreatePanel(root, "Pause Panel", new Color(0f, 0f, 0f, 0.7f), true);

        CreateText(panel.transform, "Pause Title", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(0f, 80f), new Vector2(1200f, 160f), 80, TextAnchor.MiddleCenter,
            new Color(1f, 0.9f, 0.3f), FontStyle.Bold, "TẠM DỪNG");

        CreateText(panel.transform, "Pause Hint", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(0f, -330f), new Vector2(1200f, 100f), 32, TextAnchor.MiddleCenter,
            Color.white, FontStyle.Normal, "W/S chọn · Enter xác nhận");

        panel.AddComponent<PauseMenuController>();

        _pausePanel = panel;
        panel.SetActive(false);
    }

    private void BuildVictoryPanel(Transform root)
    {
        GameObject panel = CreatePanel(root, "Victory Panel", new Color(0.02f, 0.02f, 0.04f, 0.78f), true);

        CreateText(panel.transform, "Victory Title", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(0f, 150f), new Vector2(1400f, 200f), 96, TextAnchor.MiddleCenter,
            GoldColor, FontStyle.Bold, "CHIẾN THẮNG!");

        _victoryStatsText = CreateText(panel.transform, "Victory Stats", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(0f, -10f), new Vector2(1200f, 240f), 44, TextAnchor.MiddleCenter,
            Color.white, FontStyle.Normal, "Xu: 0\nSố lần chết: 0\nThời gian: 00:00");
        _victoryStatsText.lineSpacing = 1.15f;

        CreateText(panel.transform, "Victory Hint", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(0f, -190f), new Vector2(1200f, 80f), 36, TextAnchor.MiddleCenter,
            new Color(0.75f, 0.85f, 1f), FontStyle.Normal, "R: chơi lại · M: về Menu");

        _victoryPanel = panel;
        panel.SetActive(false);
    }

    private GameObject CreatePanel(Transform root, string name, Color color, bool stretch)
    {
        GameObject panel = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        panel.transform.SetParent(root, false);

        RectTransform rect = (RectTransform)panel.transform;
        if (stretch)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        Image image = panel.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        return panel;
    }

    private static Image CreateImage(Transform parent, string name, Color color)
    {
        GameObject imageObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        imageObject.transform.SetParent(parent, false);

        RectTransform rect = (RectTransform)imageObject.transform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Image image = imageObject.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    private static Text CreateText(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax,
        Vector2 anchoredPosition, Vector2 sizeDelta, int fontSize, TextAnchor alignment,
        Color color, FontStyle style, string content = "")
    {
        GameObject textObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        textObject.transform.SetParent(parent, false);

        RectTransform rect = (RectTransform)textObject.transform;
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = sizeDelta;

        Text text = textObject.GetComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = fontSize;
        text.alignment = alignment;
        text.color = color;
        text.fontStyle = style;
        text.text = content;
        text.raycastTarget = false;

        Shadow shadow = textObject.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.5f);
        shadow.effectDistance = new Vector2(1f, -1f);

        return text;
    }
}
