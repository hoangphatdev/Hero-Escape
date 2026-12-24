using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// Main Menu phong cách RPG: nền trời đêm nhiều lớp (trăng, sao, núi, lâu đài, sương, tro bay),
/// tiêu đề có huy hiệu + glow, cột menu có khung vàng và thẻ hồ sơ hành trình lấy từ SaveSystem.
/// UI được dựng sẵn trong prefab Main Menu; controller chỉ đọc reference đã serialize.
/// Phần dựng UI bằng code nằm trong partial Editor-only (MainMenuController.Builder.cs).
/// </summary>
public partial class MainMenuController : MonoBehaviour
{
    [Serializable]
    private sealed class SaveCardRefs
    {
        public GameObject EmptyState;
        public GameObject StatsState;
        public Text StatusLabel;
        public Text StatusValue;
        public Text CoinsValue;
        public Text TimeValue;
        public Text DeathsValue;
        public Text Footer;
    }

    private sealed class StarState
    {
        public Image Image;
        public Color Color;
        public float BaseAlpha;
        public float Speed;
        public float Phase;
    }

    private sealed class EmberState
    {
        public RectTransform Rect;
        public Image Image;
        public Color Color;
        public float Brightness;
        public float BaseX;
        public float Speed;
        public float Phase;
        public float Amplitude;
    }

    [Header("Prefab References")]
    [SerializeField] private Transform _canvasTransform;
    [SerializeField] private CanvasGroup _rootGroup;
    [SerializeField] private Text _descriptionText;
    [SerializeField] private Image _titleGlow;
    [SerializeField] private Image _crestGlow;
    [SerializeField] private Image _moonGlow;
    [SerializeField] private RectTransform _mountainFar;
    [SerializeField] private RectTransform _mountainMid;
    [SerializeField] private RectTransform _mountainNear;
    [SerializeField] private RectTransform _fogFar;
    [SerializeField] private RectTransform _fogMid;
    [SerializeField] private RectTransform _fogNear;
    [SerializeField] private MenuOptionVisual[] _optionVisuals;
    [SerializeField] private Button[] _optionButtons;
    [SerializeField] private Sprite[] _menuIconSprites = new Sprite[11];
    [SerializeField] private Image[] _starImages;
    [SerializeField] private Image[] _emberImages;
    [SerializeField] private SaveCardRefs _saveCard;

    private readonly List<StarState> _stars = new List<StarState>();
    private readonly List<EmberState> _embers = new List<EmberState>();

    private string[] _optionLabels;
    private string[] _optionDescriptions;
    private MenuTheme.MenuIconType[] _optionIcons;
    private float[] _optionHighlights;

    private SettingsPanel _settings;
    private int _selected;
    private bool _hasSave;
    private float _time;
    private float _introTime;

    private void Awake()
    {
        _selected = 0;
        EnsureAudioManager();
        SaveSystem.ReloadFromDisk();
        MenuTheme.EnsureEventSystem();
        EnsureCamera();

#if UNITY_EDITOR
        if (!HasPrefabLayout())
        {
            BuildRuntimeUI();
        }
#endif

        WireRuntimeEvents();
        BuildOptions();
        ConfigureOptions();
        ApplySaveCard();
        InitSceneAnimation();

        if (_rootGroup != null)
        {
            _rootGroup.alpha = 0f;
        }
    }

    private void Start()
    {
        SceneFader.Instance?.FadeIn();
    }

    private static void EnsureAudioManager()
    {
        if (AudioManager.Instance != null &&
            AudioManager.Instance.gameObject.scene == SceneManager.GetActiveScene())
        {
            return;
        }

        AudioManager prefab = Resources.Load<AudioManager>("AudioManager");
        if (prefab != null)
        {
            Instantiate(prefab);
        }
    }

#if UNITY_EDITOR
    private bool HasPrefabLayout()
    {
        return _canvasTransform != null && _optionVisuals != null && _optionVisuals.Length > 0;
    }
#endif

    private void BuildOptions()
    {
        _hasSave = SaveSystem.HasContinuableSave;
        if (_hasSave)
        {
            _optionLabels = new[] { "Chơi tiếp", "Chơi mới", "Cài đặt", "Thoát" };
            _optionDescriptions = new[]
            {
                "Tiếp tục hành trình đang dở dang.",
                "Bắt đầu lại từ Màn 1 và xoá tiến trình hiện tại.",
                "Điều chỉnh âm thanh và màn hình.",
                "Rời khỏi trò chơi."
            };
            _optionIcons = new[]
            {
                MenuTheme.MenuIconType.Continue,
                MenuTheme.MenuIconType.NewGame,
                MenuTheme.MenuIconType.Settings,
                MenuTheme.MenuIconType.Quit
            };
        }
        else
        {
            _optionLabels = new[] { "Chơi", "Cài đặt", "Thoát" };
            _optionDescriptions = new[]
            {
                "Bắt đầu chuyến phiêu lưu từ Màn 1.",
                "Điều chỉnh âm thanh và màn hình.",
                "Rời khỏi trò chơi."
            };
            _optionIcons = new[]
            {
                MenuTheme.MenuIconType.Play,
                MenuTheme.MenuIconType.Settings,
                MenuTheme.MenuIconType.Quit
            };
        }

        int visualCount = _optionVisuals != null ? _optionVisuals.Length : 0;
        _optionHighlights = new float[Mathf.Max(_optionLabels.Length, visualCount)];
    }

    private void WireRuntimeEvents()
    {
        if (_optionVisuals == null || _optionButtons == null)
        {
            return;
        }

        int count = Mathf.Min(_optionVisuals.Length, _optionButtons.Length);
        for (int i = 0; i < count; i++)
        {
            int index = i;
            if (_optionVisuals[i] != null && _optionVisuals[i].Body != null)
            {
                MenuTheme.AddHoverTrigger(_optionVisuals[i].Body.gameObject, () => SelectIndex(index));
            }

            if (_optionButtons[i] != null)
            {
                _optionButtons[i].onClick.AddListener(() => OnOptionClicked(index));
            }
        }
    }

    private void ConfigureOptions()
    {
        if (_optionVisuals == null)
        {
            return;
        }

        for (int i = 0; i < _optionVisuals.Length; i++)
        {
            MenuOptionVisual visual = _optionVisuals[i];
            if (visual == null)
            {
                continue;
            }

            bool active = i < _optionLabels.Length;
            if (visual.Root != null)
            {
                visual.Root.gameObject.SetActive(active);
            }

            if (!active)
            {
                continue;
            }

            if (visual.Label != null)
            {
                visual.Label.text = _optionLabels[i];
            }

            if (visual.Icon != null)
            {
                Sprite icon = GetIconSprite(_optionIcons[i]);
                if (icon != null)
                {
                    visual.Icon.sprite = icon;
                }
            }
        }

        RefreshSelection();
    }

    private Sprite GetIconSprite(MenuTheme.MenuIconType type)
    {
        int index = (int)type;
        if (_menuIconSprites != null && index >= 0 && index < _menuIconSprites.Length && _menuIconSprites[index] != null)
        {
            return _menuIconSprites[index];
        }

        return MenuTheme.MenuIcon(type);
    }

    private void ApplySaveCard()
    {
        if (_saveCard == null)
        {
            return;
        }

        SaveData data = SaveSystem.Data;
        bool hasData = data != null;

        if (_saveCard.EmptyState != null)
        {
            _saveCard.EmptyState.SetActive(!hasData);
        }

        if (_saveCard.StatsState != null)
        {
            _saveCard.StatsState.SetActive(hasData);
        }

        if (!hasData)
        {
            return;
        }

        bool completed = data.completed;
        if (_saveCard.StatusLabel != null)
        {
            _saveCard.StatusLabel.text = completed ? "Trạng thái" : "Màn hiện tại";
        }

        if (_saveCard.StatusValue != null)
        {
            _saveCard.StatusValue.text = completed
                ? "Đã phá đảo"
                : $"Màn {Mathf.Clamp(data.levelIndex + 1, 1, LevelFlow.LevelCount)} / {LevelFlow.LevelCount}";
        }

        if (_saveCard.CoinsValue != null)
        {
            _saveCard.CoinsValue.text = data.score.ToString();
        }

        if (_saveCard.TimeValue != null)
        {
            _saveCard.TimeValue.text = FormatTime(data.elapsedTime);
        }

        if (_saveCard.DeathsValue != null)
        {
            _saveCard.DeathsValue.text = data.deathCount.ToString();
        }

        if (_saveCard.Footer != null)
        {
            _saveCard.Footer.text = completed
                ? "Chọn Chơi để bắt đầu lại từ Màn 1."
                : "Tự động lưu · Chơi tiếp để vào đúng màn.";
        }
    }

    private void InitSceneAnimation()
    {
        _stars.Clear();
        _embers.Clear();

        if (_starImages != null)
        {
            for (int i = 0; i < _starImages.Length; i++)
            {
                Image image = _starImages[i];
                if (image == null)
                {
                    continue;
                }

                bool cool = Hash(i, 4) > 0.72f;
                Color color = cool
                    ? new Color(0.76f, 0.86f, 1f, 1f)
                    : new Color(1f, 0.94f, 0.80f, 1f);

                _stars.Add(new StarState
                {
                    Image = image,
                    Color = color,
                    BaseAlpha = Mathf.Lerp(0.25f, 0.85f, Hash(i, 5)),
                    Speed = Mathf.Lerp(0.7f, 2.2f, Hash(i, 6)),
                    Phase = Hash(i, 7) * Mathf.PI * 2f
                });
            }
        }

        if (_emberImages != null)
        {
            for (int i = 0; i < _emberImages.Length; i++)
            {
                Image image = _emberImages[i];
                if (image == null)
                {
                    continue;
                }

                Color color = Color.Lerp(
                    new Color(1f, 0.62f, 0.24f, 1f),
                    new Color(1f, 0.84f, 0.45f, 1f),
                    Hash(i, 12));

                _embers.Add(new EmberState
                {
                    Rect = image.rectTransform,
                    Image = image,
                    Color = color,
                    Brightness = Mathf.Lerp(0.35f, 0.75f, Hash(i, 13)),
                    BaseX = Mathf.Lerp(-960f, 960f, Hash(i, 14)),
                    Speed = Mathf.Lerp(0.035f, 0.075f, Hash(i, 15)),
                    Phase = Hash(i, 16),
                    Amplitude = Mathf.Lerp(14f, 42f, Hash(i, 17))
                });
            }
        }
    }

    private void Update()
    {
        float dt = Time.unscaledDeltaTime;
        _time += dt;
        _introTime += dt;

        AnimateScene();
        AnimateMenu(dt);

        if (_settings != null)
        {
            return;
        }

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return;
        }

        if (keyboard.wKey.wasPressedThisFrame || keyboard.upArrowKey.wasPressedThisFrame)
        {
            MoveSelection(-1);
        }
        else if (keyboard.sKey.wasPressedThisFrame || keyboard.downArrowKey.wasPressedThisFrame)
        {
            MoveSelection(1);
        }
        else if (keyboard.enterKey.wasPressedThisFrame || keyboard.spaceKey.wasPressedThisFrame)
        {
            Confirm();
        }
    }

    private void MoveSelection(int direction)
    {
        _selected = (_selected + direction + _optionLabels.Length) % _optionLabels.Length;
        RefreshSelection();
        AudioManager.Instance?.PlayUiHover();
    }

    private void SelectIndex(int index, bool withSound = true)
    {
        if (_settings != null || index < 0 || index >= _optionLabels.Length || index == _selected)
        {
            return;
        }

        _selected = index;
        RefreshSelection();
        if (withSound)
        {
            AudioManager.Instance?.PlayUiHover();
        }
    }

    private void OnOptionClicked(int index)
    {
        if (_settings != null)
        {
            return;
        }

        SelectIndex(index, false);
        Confirm();
    }

    private void Confirm()
    {
        AudioManager.Instance?.PlayUiClick();

        if (_hasSave)
        {
            switch (_selected)
            {
                case 0:
                    StartLevel();
                    break;
                case 1:
                    SaveSystem.Delete();
                    StartLevel();
                    break;
                case 2:
                    OpenSettings();
                    break;
                case 3:
                    QuitGame();
                    break;
            }

            return;
        }

        switch (_selected)
        {
            case 0:
                StartLevel();
                break;
            case 1:
                OpenSettings();
                break;
            case 2:
                QuitGame();
                break;
        }
    }

    private void StartLevel()
    {
        SaveData data = SaveSystem.Data;
        string sceneName = LevelFlow.GetScene(0);

        if (data != null && !data.completed)
        {
            // "Chơi tiếp": vào đúng màn đang dở.
            sceneName = LevelFlow.GetScene(data.levelIndex);
        }
        else if (data != null)
        {
            // Lượt trước đã phá đảo: xoá save để bắt đầu lượt mới từ màn 1.
            SaveSystem.Delete();
        }

        SceneFader.Instance?.LoadScene(sceneName);
    }

    private void OpenSettings()
    {
        Transform parent = _canvasTransform != null ? _canvasTransform : transform;
        _settings = SettingsPanel.Show(parent, () => _settings = null);
    }

    private void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#endif
    }

    private void RefreshSelection()
    {
        if (_descriptionText != null && _optionDescriptions != null &&
            _selected >= 0 && _selected < _optionDescriptions.Length)
        {
            _descriptionText.text = _optionDescriptions[_selected];
        }
    }

    // ---------------------------------------------------------------
    // Animation
    // ---------------------------------------------------------------

    private void AnimateScene()
    {
        if (_titleGlow != null)
        {
            _titleGlow.color = new Color(MenuTheme.Gold.r, MenuTheme.Gold.g, MenuTheme.Gold.b,
                0.16f + 0.06f * Mathf.Sin(_time * 1.4f));
        }

        if (_crestGlow != null)
        {
            _crestGlow.color = new Color(MenuTheme.Gold.r, MenuTheme.Gold.g, MenuTheme.Gold.b,
                0.18f + 0.07f * Mathf.Sin(_time * 1.4f + 1.1f));
        }

        if (_moonGlow != null)
        {
            _moonGlow.color = new Color(1f, 0.84f, 0.58f, 0.23f + 0.05f * Mathf.Sin(_time * 0.7f));
        }

        for (int i = 0; i < _stars.Count; i++)
        {
            StarState star = _stars[i];
            if (star.Image == null)
            {
                continue;
            }

            float pulse = 0.5f + 0.5f * Mathf.Sin(_time * star.Speed + star.Phase);
            Color color = star.Color;
            color.a = star.BaseAlpha * (0.30f + 0.70f * pulse);
            star.Image.color = color;
            float scale = 0.85f + 0.30f * pulse;
            star.Image.rectTransform.localScale = new Vector3(scale, scale, 1f);
        }

        if (_mountainFar != null)
        {
            _mountainFar.anchoredPosition = new Vector2(Mathf.Sin(_time * 0.07f) * 10f, -10f);
        }

        if (_mountainMid != null)
        {
            _mountainMid.anchoredPosition = new Vector2(Mathf.Sin(_time * 0.10f + 1.3f) * 16f, -25f);
        }

        if (_mountainNear != null)
        {
            _mountainNear.anchoredPosition = new Vector2(Mathf.Sin(_time * 0.14f + 2.4f) * 22f, -35f);
        }

        if (_fogFar != null)
        {
            _fogFar.anchoredPosition = new Vector2(Mathf.Sin(_time * 0.11f) * 55f, -180f);
        }

        if (_fogMid != null)
        {
            _fogMid.anchoredPosition = new Vector2(Mathf.Sin(_time * 0.08f + 1.7f) * 75f, -290f);
        }

        if (_fogNear != null)
        {
            _fogNear.anchoredPosition = new Vector2(Mathf.Sin(_time * 0.06f + 3.1f) * 95f, -410f);
        }

        for (int i = 0; i < _embers.Count; i++)
        {
            EmberState ember = _embers[i];
            if (ember.Image == null || ember.Rect == null)
            {
                continue;
            }

            float t = Mathf.Repeat(_time * ember.Speed + ember.Phase, 1f);
            float x = ember.BaseX + Mathf.Sin((t * 2f + ember.Phase) * Mathf.PI * 2f) * ember.Amplitude;
            float y = Mathf.Lerp(-570f, 300f, t);
            ember.Rect.anchoredPosition = new Vector2(x, y);

            Color color = ember.Color;
            color.a = Mathf.Sin(Mathf.PI * t) * ember.Brightness;
            ember.Image.color = color;

            float scale = 0.8f + 0.35f * Mathf.Sin(_time * 2.1f + ember.Phase * 6f);
            ember.Rect.localScale = new Vector3(scale, scale, 1f);
        }
    }

    private void AnimateMenu(float dt)
    {
        if (_rootGroup != null)
        {
            _rootGroup.alpha = Mathf.Clamp01(_introTime / 0.42f);
        }

        if (_optionVisuals == null)
        {
            return;
        }

        int activeCount = _optionLabels != null ? _optionLabels.Length : 0;
        for (int i = 0; i < _optionVisuals.Length; i++)
        {
            MenuOptionVisual visual = _optionVisuals[i];
            if (visual == null || visual.Group == null || visual.Root == null ||
                !visual.Root.gameObject.activeSelf || i >= _optionHighlights.Length)
            {
                continue;
            }

            float appear = Mathf.Clamp01((_introTime - (0.10f + i * 0.06f)) / 0.30f);
            visual.Group.alpha = appear;

            float target = i == _selected && _settings == null && i < activeCount ? 1f : 0f;
            float highlight = Mathf.Lerp(_optionHighlights[i], target, 1f - Mathf.Exp(-14f * dt));
            _optionHighlights[i] = highlight;
            MenuOptionBuilder.ApplyOptionVisual(visual, highlight, _time);
        }
    }

    private static float Hash(int index, int salt)
    {
        float value = Mathf.Sin((index + 1) * 12.9898f + salt * 78.233f) * 43758.5453f;
        return value - Mathf.Floor(value);
    }

    private static string FormatTime(float elapsedSeconds)
    {
        int total = Mathf.Max(0, Mathf.FloorToInt(elapsedSeconds));
        int hours = total / 3600;
        int minutes = (total % 3600) / 60;
        int seconds = total % 60;
        return hours > 0
            ? $"{hours:00}:{minutes:00}:{seconds:00}"
            : $"{minutes:00}:{seconds:00}";
    }

    private void EnsureCamera()
    {
        if (Camera.main != null)
        {
            return;
        }

        GameObject cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
        cameraObject.tag = "MainCamera";

        Camera camera = cameraObject.GetComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = 5f;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.02f, 0.025f, 0.05f);
        cameraObject.transform.position = new Vector3(0f, 0f, -10f);
    }
}
