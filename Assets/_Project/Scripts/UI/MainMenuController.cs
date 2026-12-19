using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class MainMenuController : MonoBehaviour
{
    private static readonly string[] OptionLabels = { "Chơi", "Cài đặt", "Thoát" };

    private readonly Text[] _optionTexts = new Text[OptionLabels.Length];

    private Transform _canvasTransform;
    private SettingsPanel _settings;
    private int _selected;

    private void Awake()
    {
        EnsureCamera();
        BuildUI();
    }

    private void Start()
    {
        SceneFader.Instance?.FadeIn();
    }

    private void Update()
    {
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
        _selected = (_selected + direction + OptionLabels.Length) % OptionLabels.Length;
        RefreshSelection();
    }

    private void Confirm()
    {
        switch (_selected)
        {
            case 0:
                SceneFader.Instance?.LoadScene("Level01");
                break;
            case 1:
                _settings = SettingsPanel.Show(_canvasTransform, () => _settings = null);
                break;
            case 2:
                QuitGame();
                break;
        }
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
        for (int i = 0; i < _optionTexts.Length; i++)
        {
            if (_optionTexts[i] == null)
            {
                continue;
            }

            bool selected = i == _selected;
            _optionTexts[i].text = (selected ? "▶ " : "   ") + OptionLabels[i];
            _optionTexts[i].color = selected ? new Color(1f, 0.85f, 0.3f) : new Color(0.85f, 0.87f, 0.92f);
        }
    }

    private void BuildUI()
    {
        GameObject canvasObject = new GameObject(
            "Main Menu Canvas",
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster));

        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        _canvasTransform = canvasObject.transform;

        GameObject backgroundObject = new GameObject("Background", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        backgroundObject.transform.SetParent(_canvasTransform, false);
        Stretch(backgroundObject.GetComponent<RectTransform>());
        Image background = backgroundObject.GetComponent<Image>();
        background.color = new Color(0.05f, 0.07f, 0.13f, 1f);
        background.raycastTarget = false;

        CreateText("Title", "HERO ESCAPE", new Vector2(0f, 220f), 110, new Color(1f, 0.85f, 0.3f), FontStyle.Bold);
        CreateText("Subtitle", "2D Action Platformer", new Vector2(0f, 120f), 32, new Color(0.7f, 0.78f, 0.9f), FontStyle.Normal);

        for (int i = 0; i < OptionLabels.Length; i++)
        {
            _optionTexts[i] = CreateText($"Option {i}", OptionLabels[i], new Vector2(0f, 20f - i * 80f), 48, Color.white, FontStyle.Normal);
        }

        CreateText("Hint", "W/S chọn · Enter xác nhận", new Vector2(0f, -280f), 26,
            new Color(0.7f, 0.75f, 0.85f), FontStyle.Normal);

        RefreshSelection();
    }

    private Text CreateText(string name, string content, Vector2 anchoredPosition, int fontSize, Color color, FontStyle style)
    {
        GameObject textObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        textObject.transform.SetParent(_canvasTransform, false);

        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = new Vector2(1400f, 120f);

        Text text = textObject.GetComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = fontSize;
        text.fontStyle = style;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = color;
        text.text = content;
        text.raycastTarget = false;
        return text;
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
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
        camera.backgroundColor = new Color(0.05f, 0.07f, 0.13f);
        cameraObject.transform.position = new Vector3(0f, 0f, -10f);
    }
}
