using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class SettingsPanel : MonoBehaviour
{
    private enum Row
    {
        SfxVolume,
        MusicVolume,
        Fullscreen,
        Back,
        Count
    }

    private readonly Text[] _rowTexts = new Text[(int)Row.Count];

    private Row _selected = Row.SfxVolume;
    private Action _onClosed;

    public static SettingsPanel Show(Transform parent, Action onClosed = null)
    {
        GameObject panelObject = new GameObject(
            "Settings Panel",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image),
            typeof(SettingsPanel));

        panelObject.transform.SetParent(parent, false);

        RectTransform rect = panelObject.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Image background = panelObject.GetComponent<Image>();
        background.color = new Color(0.02f, 0.02f, 0.05f, 0.94f);
        background.raycastTarget = true;

        SettingsPanel panel = panelObject.GetComponent<SettingsPanel>();
        panel._onClosed = onClosed;
        panel.Build();
        panel.transform.SetAsLastSibling();
        return panel;
    }

    private void Build()
    {
        CreateText("Settings Title", "CÀI ĐẶT", new Vector2(0f, 200f), 64, new Color(1f, 0.85f, 0.3f), FontStyle.Bold);

        for (int i = 0; i < (int)Row.Count; i++)
        {
            _rowTexts[i] = CreateText($"Setting {i}", string.Empty, new Vector2(0f, 70f - i * 75f), 40, Color.white, FontStyle.Normal);
        }

        CreateText("Settings Hint", "W/S chọn · A/D chỉnh · Enter xác nhận · Esc quay lại",
            new Vector2(0f, -280f), 26, new Color(0.75f, 0.8f, 0.9f), FontStyle.Normal);

        Refresh();
    }

    private Text CreateText(string name, string content, Vector2 anchoredPosition, int fontSize, Color color, FontStyle style)
    {
        GameObject textObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        textObject.transform.SetParent(transform, false);

        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = new Vector2(1100f, 70f);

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

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameManager.GameState.Paused)
        {
            Close();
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
        else if (keyboard.aKey.wasPressedThisFrame || keyboard.leftArrowKey.wasPressedThisFrame)
        {
            Adjust(-1);
        }
        else if (keyboard.dKey.wasPressedThisFrame || keyboard.rightArrowKey.wasPressedThisFrame)
        {
            Adjust(1);
        }
        else if (keyboard.enterKey.wasPressedThisFrame || keyboard.spaceKey.wasPressedThisFrame)
        {
            Confirm();
        }
        else if (keyboard.escapeKey.wasPressedThisFrame)
        {
            Close();
        }
    }

    private void MoveSelection(int direction)
    {
        int count = (int)Row.Count;
        _selected = (Row)(((int)_selected + direction + count) % count);
        Refresh();
    }

    private void Adjust(int direction)
    {
        switch (_selected)
        {
            case Row.SfxVolume:
                GameSettings.SfxVolume += direction * GameSettings.VolumeStep;
                break;
            case Row.MusicVolume:
                GameSettings.MusicVolume += direction * GameSettings.VolumeStep;
                break;
            case Row.Fullscreen:
                GameSettings.Fullscreen = !GameSettings.Fullscreen;
                break;
            default:
                MoveSelection(direction);
                return;
        }

        Refresh();
    }

    private void Confirm()
    {
        if (_selected == Row.Back)
        {
            Close();
            return;
        }

        if (_selected == Row.Fullscreen)
        {
            GameSettings.Fullscreen = !GameSettings.Fullscreen;
            Refresh();
        }
    }

    private void Refresh()
    {
        SetRow(Row.SfxVolume, $"Âm lượng SFX: {Mathf.RoundToInt(GameSettings.SfxVolume * 100)}%");
        SetRow(Row.MusicVolume, $"Âm lượng nhạc: {Mathf.RoundToInt(GameSettings.MusicVolume * 100)}%");
        SetRow(Row.Fullscreen, $"Toàn màn hình: {(GameSettings.Fullscreen ? "Bật" : "Tắt")}");
        SetRow(Row.Back, "Quay lại");
    }

    private void SetRow(Row row, string content)
    {
        Text text = _rowTexts[(int)row];
        if (text == null)
        {
            return;
        }

        bool selected = _selected == row;
        string marker = selected ? "▶ " : "   ";
        string value = selected && row != Row.Back ? $"   ◀  {content}  ▶" : $"   {content}";
        text.text = marker + value;
        text.color = selected ? new Color(1f, 0.85f, 0.3f) : Color.white;
    }

    private void Close()
    {
        _onClosed?.Invoke();
        Destroy(gameObject);
    }
}
