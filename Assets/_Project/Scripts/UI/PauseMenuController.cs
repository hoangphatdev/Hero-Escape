using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

/// <summary>
/// Pause menu theo theme RPG (MenuTheme): 4 nút có khung vàng, icon, glow và hiệu ứng chọn.
/// Các nút được serialize sẵn trong prefab HUD; controller chỉ gắn sự kiện và điều khiển.
/// </summary>
public class PauseMenuController : MonoBehaviour
{
    private const int OptionCount = 4;

    [SerializeField] private Button[] _buttons = new Button[OptionCount];
    [SerializeField] private MenuOptionVisual[] _visuals = new MenuOptionVisual[OptionCount];

    private readonly float[] _highlights = new float[OptionCount];

    private int _selected;
    private SettingsPanel _settings;
    private bool _wired;
    private float _time;

    private void Awake()
    {
        EnsureEventSystem();
        MovePauseHint();
        WireOptionEvents();
    }

    private void OnEnable()
    {
        _selected = 0;
        if (!_wired)
        {
            WireOptionEvents();
        }

        for (int i = 0; i < _highlights.Length; i++)
        {
            _highlights[i] = 0f;
        }
    }

    private void OnDisable()
    {
        CloseSettings();
    }

    private void Update()
    {
        float dt = Time.unscaledDeltaTime;
        _time += dt;
        AnimateSelection(dt);

        if (_settings != null)
        {
            return;
        }

        if (GameManager.Instance == null || !GameManager.Instance.IsPaused)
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
            ActivateSelected();
        }
    }

    private void WireOptionEvents()
    {
        if (_wired)
        {
            return;
        }

        _wired = true;
        for (int i = 0; i < OptionCount; i++)
        {
            int index = i;
            Button button = _buttons != null && i < _buttons.Length ? _buttons[i] : null;
            if (button != null)
            {
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(() => OnOptionClicked(index));
            }

            MenuOptionVisual visual = _visuals != null && i < _visuals.Length ? _visuals[i] : null;
            if (visual != null && visual.Body != null)
            {
                MenuTheme.AddHoverTrigger(visual.Body.gameObject, () => SelectIndex(index));
            }
        }
    }

    private void AnimateSelection(float dt)
    {
        if (_visuals == null)
        {
            return;
        }

        for (int i = 0; i < _visuals.Length && i < OptionCount; i++)
        {
            MenuOptionVisual visual = _visuals[i];
            if (visual == null)
            {
                continue;
            }

            float target = i == _selected && _settings == null ? 1f : 0f;
            float highlight = Mathf.Lerp(_highlights[i], target, 1f - Mathf.Exp(-14f * dt));
            _highlights[i] = highlight;
            MenuOptionBuilder.ApplyOptionVisual(visual, highlight, _time);
        }
    }

    private void MoveSelection(int direction)
    {
        _selected = (_selected + direction + OptionCount) % OptionCount;
        AudioManager.Instance?.PlayUiHover();
    }

    private void SelectIndex(int index)
    {
        if (_settings != null || index < 0 || index >= OptionCount || index == _selected)
        {
            return;
        }

        _selected = index;
        AudioManager.Instance?.PlayUiHover();
    }

    private void ActivateSelected()
    {
        if (_selected >= 0 && _selected < OptionCount && _buttons != null &&
            _selected < _buttons.Length && _buttons[_selected] != null)
        {
            _buttons[_selected].onClick.Invoke();
        }
    }

    private void OnOptionClicked(int index)
    {
        if (_settings != null)
        {
            return;
        }

        AudioManager.Instance?.PlayUiClick();

        switch (index)
        {
            case 0:
                GameManager.Instance?.ResumeGame();
                break;
            case 1:
                GameManager.Instance?.RestartLevel();
                break;
            case 2:
                OpenSettings();
                break;
            case 3:
                GameManager.Instance?.SaveProgress();
                Time.timeScale = 1f;
                SceneFader.Instance?.LoadScene("MainMenu");
                break;
        }
    }

    private void OpenSettings()
    {
        if (_settings != null)
        {
            return;
        }

        Canvas canvas = GetComponentInParent<Canvas>();
        Transform parent = canvas != null ? canvas.transform : transform;
        _settings = SettingsPanel.Show(parent, HandleSettingsClosed);
        GameManager.Instance?.SetPauseInputEnabled(false);
    }

    private void HandleSettingsClosed()
    {
        _settings = null;
        GameManager.Instance?.SetPauseInputEnabled(true);
    }

    private void CloseSettings()
    {
        if (_settings != null)
        {
            Destroy(_settings.gameObject);
            _settings = null;
        }

        GameManager.Instance?.SetPauseInputEnabled(true);
    }

    private void MovePauseHint()
    {
        Transform hint = transform.Find("Pause Hint");
        if (hint != null)
        {
            hint.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -252f);
        }
    }

    private static void EnsureEventSystem()
    {
        if (EventSystem.current != null)
        {
            return;
        }

        GameObject eventSystemObject = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        InputSystemUIInputModule module = eventSystemObject.GetComponent<InputSystemUIInputModule>();
        if (module.actionsAsset == null)
        {
            module.AssignDefaultActions();
        }
    }
}
