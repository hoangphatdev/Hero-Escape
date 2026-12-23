using UnityEngine;
using UnityEngine.UI;

// Thanh máu lớn của boss ở đỉnh màn hình. Tự dựng Canvas riêng để không phụ thuộc HUD.
[RequireComponent(typeof(EnemyHealth))]
public class BossHealthBarUI : MonoBehaviour
{
    [Header("Text")]
    [SerializeField] private string _bossName = "TRÙM";
    [SerializeField] private string _phaseTwoSuffix = " — GIẬN DỮ";

    [Header("Layout")]
    [SerializeField] private Vector2 _barSize = new Vector2(760f, 28f);
    [SerializeField] private float _topOffset = 56f;
    [SerializeField] private float _showRange = 14f;

    [Header("Colors")]
    [SerializeField] private Color _fillColor = new Color(0.85f, 0.18f, 0.15f);
    [SerializeField] private Color _lowFillColor = new Color(0.5f, 0.07f, 0.07f);
    [SerializeField] private Color _backgroundColor = new Color(0.05f, 0.04f, 0.06f, 0.92f);
    [SerializeField] private Color _borderColor = new Color(0.85f, 0.7f, 0.3f);
    [SerializeField] private Color _nameColor = new Color(1f, 0.85f, 0.45f);

    private EnemyHealth _enemyHealth;
    private BossController _bossController;
    private Transform _player;
    private GameObject _canvasObject;
    private CanvasGroup _canvasGroup;
    private RectTransform _fillRect;
    private Image _fillImage;
    private Text _nameText;
    private Text _healthText;
    private Sprite _whiteSprite;
    private Texture2D _whiteTexture;
    private bool _isDefeated;
    private bool _phaseTwoShown;

    private void Awake()
    {
        _enemyHealth = GetComponent<EnemyHealth>();
        _bossController = GetComponent<BossController>();

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            _player = playerObject.transform;
        }

        BuildUI();
    }

    private void Start()
    {
        if (_enemyHealth != null)
        {
            Refresh(_enemyHealth.CurrentHealth, _enemyHealth.MaxHealth);
        }
    }

    private void OnEnable()
    {
        if (_enemyHealth == null)
        {
            _enemyHealth = GetComponent<EnemyHealth>();
        }

        if (_enemyHealth != null)
        {
            _enemyHealth.OnDamaged += HandleDamaged;
            _enemyHealth.OnDied += HandleDied;
        }
    }

    private void OnDisable()
    {
        if (_enemyHealth != null)
        {
            _enemyHealth.OnDamaged -= HandleDamaged;
            _enemyHealth.OnDied -= HandleDied;
        }
    }

    private void OnDestroy()
    {
        if (_canvasObject != null)
        {
            Destroy(_canvasObject);
        }

        if (_whiteSprite != null)
        {
            Destroy(_whiteSprite);
        }

        if (_whiteTexture != null)
        {
            Destroy(_whiteTexture);
        }
    }

    private void Update()
    {
        if (_canvasGroup == null)
        {
            return;
        }

        bool inRange = _player == null || Vector2.Distance(transform.position, _player.position) <= _showRange;
        bool gameAllows = GameManager.Instance == null || GameManager.Instance.CurrentState != GameManager.GameState.Victory;
        float targetAlpha = !_isDefeated && inRange && gameAllows ? 1f : 0f;
        _canvasGroup.alpha = Mathf.MoveTowards(_canvasGroup.alpha, targetAlpha, Time.unscaledDeltaTime * 4f);

        UpdatePhaseLabel();
    }

    private void HandleDamaged(int current, int max)
    {
        Refresh(current, max);
    }

    private void HandleDied()
    {
        _isDefeated = true;
        if (_canvasGroup != null)
        {
            _canvasGroup.alpha = 0f;
        }
    }

    private void Refresh(int current, int max)
    {
        float fraction = max > 0 ? Mathf.Clamp01((float)current / max) : 0f;

        if (_fillRect != null)
        {
            _fillRect.localScale = new Vector3(fraction, 1f, 1f);
        }

        if (_fillImage != null)
        {
            _fillImage.color = Color.Lerp(_lowFillColor, _fillColor, fraction);
        }

        if (_healthText != null)
        {
            _healthText.text = $"{current} / {max}";
        }

        UpdatePhaseLabel();
    }

    private void UpdatePhaseLabel()
    {
        if (_nameText == null)
        {
            return;
        }

        bool phaseTwo = _bossController != null && _bossController.IsPhaseTwo;
        if (phaseTwo == _phaseTwoShown)
        {
            return;
        }

        _phaseTwoShown = phaseTwo;
        _nameText.text = phaseTwo ? _bossName + _phaseTwoSuffix : _bossName;
    }

    private void BuildUI()
    {
        _whiteTexture = new Texture2D(1, 1);
        _whiteTexture.SetPixel(0, 0, Color.white);
        _whiteTexture.Apply();
        _whiteSprite = Sprite.Create(_whiteTexture, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);

        _canvasObject = new GameObject("Boss Health Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(CanvasGroup));
        Canvas canvas = _canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = -1;

        CanvasScaler scaler = _canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        _canvasGroup = _canvasObject.GetComponent<CanvasGroup>();
        _canvasGroup.alpha = 0f;
        _canvasGroup.interactable = false;
        _canvasGroup.blocksRaycasts = false;

        RectTransform panel = CreateRect("Boss Bar", _canvasObject.transform);
        panel.anchorMin = new Vector2(0.5f, 1f);
        panel.anchorMax = new Vector2(0.5f, 1f);
        panel.pivot = new Vector2(0.5f, 1f);
        panel.anchoredPosition = new Vector2(0f, -_topOffset);
        panel.sizeDelta = _barSize;

        Image border = CreateImage("Border", panel, _borderColor);
        Stretch(border.rectTransform, 0f);

        Image background = CreateImage("Background", panel, _backgroundColor);
        Stretch(background.rectTransform, 2f);

        RectTransform fill = CreateRect("Fill", panel);
        fill.anchorMin = Vector2.zero;
        fill.anchorMax = Vector2.one;
        fill.pivot = new Vector2(0f, 0.5f);
        fill.offsetMin = new Vector2(4f, 4f);
        fill.offsetMax = new Vector2(-4f, -4f);
        _fillRect = fill;
        _fillImage = fill.gameObject.AddComponent<Image>();
        _fillImage.sprite = _whiteSprite;
        _fillImage.color = _fillColor;
        _fillImage.raycastTarget = false;

        _healthText = CreateText("Health Text", panel, 16, Color.white, TextAnchor.MiddleCenter);
        Stretch(_healthText.rectTransform, 0f);
        _healthText.fontStyle = FontStyle.Bold;

        Outline outline = _healthText.gameObject.AddComponent<Outline>();
        outline.effectColor = new Color(0f, 0f, 0f, 0.85f);
        outline.effectDistance = new Vector2(1f, -1f);

        _nameText = CreateText("Boss Name", panel, 26, _nameColor, TextAnchor.MiddleCenter);
        RectTransform nameRect = _nameText.rectTransform;
        nameRect.anchorMin = new Vector2(0.5f, 1f);
        nameRect.anchorMax = new Vector2(0.5f, 1f);
        nameRect.pivot = new Vector2(0.5f, 0f);
        nameRect.anchoredPosition = new Vector2(0f, 8f);
        nameRect.sizeDelta = new Vector2(720f, 34f);
        _nameText.text = _bossName;
        _nameText.fontStyle = FontStyle.Bold;
    }

    private Image CreateImage(string objectName, Transform parent, Color color)
    {
        GameObject go = new GameObject(objectName, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);

        Image image = go.GetComponent<Image>();
        image.sprite = _whiteSprite;
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    private Text CreateText(string objectName, Transform parent, int fontSize, Color color, TextAnchor alignment)
    {
        GameObject go = new GameObject(objectName, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);

        Text text = go.GetComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = fontSize;
        text.color = color;
        text.alignment = alignment;
        text.raycastTarget = false;
        return text;
    }

    private static RectTransform CreateRect(string objectName, Transform parent)
    {
        GameObject go = new GameObject(objectName, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return (RectTransform)go.transform;
    }

    private static void Stretch(RectTransform rect, float inset)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = new Vector2(inset, inset);
        rect.offsetMax = new Vector2(-inset, -inset);
    }
}
