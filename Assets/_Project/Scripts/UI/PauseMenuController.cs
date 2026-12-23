using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

public class PauseMenuController : MonoBehaviour
{
    private static readonly string[] OptionLabels = { "Tiếp tục", "Chơi lại", "Cài đặt", "Về Menu" };

    private readonly Button[] _buttons = new Button[OptionLabels.Length];
    private readonly Text[] _labels = new Text[OptionLabels.Length];

    private int _selected;
    private SettingsPanel _settings;
    private bool _built;

    private void Awake()
    {
        EnsureEventSystem();
        MovePauseHint();
        BuildButtons();
    }

    private void OnEnable()
    {
        _selected = 0;
        RefreshSelection();
    }

    private void OnDisable()
    {
        CloseSettings();
    }

    private void Update()
    {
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

    private void MoveSelection(int direction)
    {
        _selected = (_selected + direction + _buttons.Length) % _buttons.Length;
        RefreshSelection();
    }

    private void ActivateSelected()
    {
        if (_selected >= 0 && _selected < _buttons.Length && _buttons[_selected] != null)
        {
            _buttons[_selected].onClick.Invoke();
        }
    }

    private void RefreshSelection()
    {
        for (int i = 0; i < _labels.Length; i++)
        {
            if (_labels[i] == null)
            {
                continue;
            }

            bool selected = i == _selected;
            _labels[i].text = (selected ? "▶ " : "   ") + OptionLabels[i];
            _labels[i].color = selected ? HudTheme.Gold : HudTheme.TextPrimary;

            if (_buttons[i] != null)
            {
                Image image = _buttons[i].GetComponent<Image>();
                if (image != null)
                {
                    image.color = selected
                        ? new Color(0.55f, 0.42f, 0.15f, 0.55f)
                        : new Color(0.08f, 0.09f, 0.14f, 0.9f);
                }
            }
        }
    }

    private void BuildButtons()
    {
        if (_built)
        {
            return;
        }

        _built = true;
        float startY = -30f;
        const float spacing = 70f;

        for (int i = 0; i < _buttons.Length; i++)
        {
            GameObject buttonObject = new GameObject(
                $"Option {i}",
                typeof(RectTransform),
                typeof(CanvasRenderer),
                typeof(Image),
                typeof(Button));

            buttonObject.transform.SetParent(transform, false);

            RectTransform rect = buttonObject.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(0f, startY - i * spacing);
            rect.sizeDelta = new Vector2(460f, 56f);

            Image image = buttonObject.GetComponent<Image>();
            image.sprite = HudTheme.RoundedRect;
            image.type = Image.Type.Sliced;
            image.color = new Color(0.08f, 0.09f, 0.14f, 0.9f);

            Outline outline = buttonObject.AddComponent<Outline>();
            outline.effectColor = HudTheme.GoldDim;
            outline.effectDistance = new Vector2(1.5f, -1.5f);

            Button button = buttonObject.GetComponent<Button>();
            button.targetGraphic = image;
            button.navigation = new Navigation { mode = Navigation.Mode.None };

            int index = i;
            button.onClick.AddListener(() => OnOptionClicked(index));

            GameObject labelObject = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            labelObject.transform.SetParent(buttonObject.transform, false);

            RectTransform labelRect = labelObject.GetComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;

            Text label = labelObject.GetComponent<Text>();
            label.font = HudTheme.Font;
            label.fontSize = 28;
            label.color = HudTheme.TextPrimary;
            label.alignment = TextAnchor.MiddleCenter;
            label.raycastTarget = false;

            _buttons[i] = button;
            _labels[i] = label;
        }
    }

    private void OnOptionClicked(int index)
    {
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
            hint.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -330f);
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
