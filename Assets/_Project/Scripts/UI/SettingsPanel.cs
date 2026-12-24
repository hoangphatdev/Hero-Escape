using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Bảng cài đặt dùng chung cho Main Menu và Pause Menu, cùng theme RPG với MenuTheme.
/// Toàn bộ giao diện nằm trong prefab Resources/SettingsPanel; controller chỉ điều khiển logic.
/// Hỗ trợ bàn phím (W/S, A/D, Enter/Space, Esc) và chuột (hover chọn, click nửa trái/phải để chỉnh).
/// </summary>
public class SettingsPanel : MonoBehaviour
{
    private enum Row
    {
        SfxVolume,
        MusicVolume,
        MusicTrack,
        Fullscreen,
        Back,
        Count
    }

    [Serializable]
    private sealed class SettingRowVisual
    {
        public MenuOptionVisual Visual;
        public Text Value;
        public bool Adjustable;
    }

    private const string ResourcePath = "SettingsPanel";

    [SerializeField] private CanvasGroup _panelGroup;
    [SerializeField] private SettingRowVisual[] _rows = new SettingRowVisual[(int)Row.Count];

    private readonly float[] _highlights = new float[(int)Row.Count];
    private readonly string[] _rawValues = new string[(int)Row.Count];

    private Row _selected = Row.SfxVolume;
    private Action _onClosed;
    private bool _closed;
    private float _time;
    private float _introTime;

    public static SettingsPanel Show(Transform parent, Action onClosed = null)
    {
        SettingsPanel template = Resources.Load<SettingsPanel>(ResourcePath);
        if (template == null)
        {
            Debug.LogError("[SettingsPanel] Thiếu prefab Resources/SettingsPanel.prefab.");
            return null;
        }

        SettingsPanel panel = Instantiate(template, parent, false);
        panel.name = "Settings Panel";
        panel._onClosed = onClosed;
        panel.transform.SetAsLastSibling();
        AudioManager.Instance?.PlayUiWhoosh();
        return panel;
    }

    private void Awake()
    {
        _closed = false;
        _selected = Row.SfxVolume;
        _time = 0f;
        _introTime = 0f;

        if (_panelGroup != null)
        {
            _panelGroup.alpha = 0f;
        }

        for (int i = 0; i < _highlights.Length; i++)
        {
            _highlights[i] = 0f;
            _rawValues[i] = string.Empty;
        }

        EnsureMusicRow();
        WireRows();
        Refresh();
    }

    private void EnsureMusicRow()
    {
        int expected = (int)Row.Count;
        if (_rows == null || _rows.Length >= expected)
        {
            return;
        }

        if (_rows.Length != 4 || _rows[1] == null || _rows[1].Visual == null || _rows[1].Visual.Root == null)
        {
            return;
        }

        RectTransform templateRoot = _rows[1].Visual.Root;
        GameObject clone = Instantiate(templateRoot.gameObject, templateRoot.parent);
        clone.name = "Setting MusicTrack";
        clone.transform.SetSiblingIndex(templateRoot.GetSiblingIndex() + 1);

        MenuOptionVisual visual = CloneRowVisual(_rows[1].Visual, clone);
        Text value = FindChildByName(clone.transform, "Value")?.GetComponent<Text>();
        if (value != null)
        {
            value.fontSize = 18;
            value.resizeTextForBestFit = true;
            value.resizeTextMinSize = 11;
            value.resizeTextMaxSize = 18;
        }

        if (visual != null && visual.Label != null)
        {
            visual.Label.text = "Nhạc nền";
        }

        SettingRowVisual musicRow = new SettingRowVisual
        {
            Visual = visual,
            Value = value,
            Adjustable = true
        };

        SettingRowVisual[] expanded = new SettingRowVisual[expected];
        expanded[0] = _rows[0];
        expanded[1] = _rows[1];
        expanded[2] = musicRow;
        expanded[3] = _rows[2];
        expanded[4] = _rows[3];
        _rows = expanded;

        LayoutRows();
    }

    private void LayoutRows()
    {
        const float topY = 116f;
        const float spacing = 72f;
        for (int i = 0; i < _rows.Length; i++)
        {
            SettingRowVisual row = _rows[i];
            if (row == null || row.Visual == null || row.Visual.Root == null)
            {
                continue;
            }

            Vector2 position = row.Visual.Root.anchoredPosition;
            position.y = topY - i * spacing;
            row.Visual.Root.anchoredPosition = position;
        }
    }

    private static MenuOptionVisual CloneRowVisual(MenuOptionVisual source, GameObject root)
    {
        if (source == null || root == null)
        {
            return null;
        }

        Transform rootTransform = root.transform;
        return new MenuOptionVisual
        {
            Root = root.GetComponent<RectTransform>(),
            Group = root.GetComponent<CanvasGroup>(),
            Glow = CloneImage(source.Glow, rootTransform),
            Body = CloneImage(source.Body, rootTransform),
            Frame = CloneImage(source.Frame, rootTransform),
            Icon = CloneImage(source.Icon, rootTransform),
            Indicator = CloneImage(source.Indicator, rootTransform),
            RightMark = CloneImage(source.RightMark, rootTransform),
            Label = CloneText(source.Label, rootTransform),
            Highlight = 0f
        };
    }

    private static Image CloneImage(Image source, Transform root)
    {
        if (source == null)
        {
            return null;
        }

        Transform child = FindChildByName(root, source.gameObject.name);
        return child != null ? child.GetComponent<Image>() : null;
    }

    private static Text CloneText(Text source, Transform root)
    {
        if (source == null)
        {
            return null;
        }

        Transform child = FindChildByName(root, source.gameObject.name);
        return child != null ? child.GetComponent<Text>() : null;
    }

    private static Transform FindChildByName(Transform root, string childName)
    {
        if (root == null || string.IsNullOrEmpty(childName))
        {
            return null;
        }

        for (int i = 0; i < root.childCount; i++)
        {
            Transform child = root.GetChild(i);
            if (child.name == childName)
            {
                return child;
            }

            Transform nested = FindChildByName(child, childName);
            if (nested != null)
            {
                return nested;
            }
        }

        return null;
    }

    private void WireRows()
    {
        if (_rows == null)
        {
            return;
        }

        for (int i = 0; i < _rows.Length; i++)
        {
            SettingRowVisual rowVisual = _rows[i];
            if (rowVisual == null || rowVisual.Visual == null || rowVisual.Visual.Body == null)
            {
                continue;
            }

            Row row = (Row)i;
            MenuTheme.AddHoverTrigger(rowVisual.Visual.Body.gameObject, () => SelectRow(row));
            MenuTheme.AddTrigger(rowVisual.Visual.Body.gameObject, EventTriggerType.PointerClick,
                data => HandleRowClick(row, data));
        }
    }

    private void HandleRowClick(Row row, BaseEventData data)
    {
        if (_closed)
        {
            return;
        }

        AudioManager.Instance?.PlayUiClick();
        SelectRow(row, false);
        if (row == Row.Back)
        {
            Close();
            return;
        }

        if (row == Row.Fullscreen)
        {
            GameSettings.Fullscreen = !GameSettings.Fullscreen;
            Refresh();
            return;
        }

        PointerEventData pointer = data as PointerEventData;
        int direction = 1;
        if (pointer != null)
        {
            int index = (int)row;
            SettingRowVisual rowVisual = _rows != null && index >= 0 && index < _rows.Length ? _rows[index] : null;
            if (rowVisual != null && rowVisual.Visual != null && rowVisual.Visual.Root != null)
            {
                Vector2 local;
                if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    rowVisual.Visual.Root, pointer.position, pointer.pressEventCamera, out local))
                {
                    direction = local.x >= 0f ? 1 : -1;
                }
            }
        }

        AdjustRow(row, direction);
    }

    private void Update()
    {
        float dt = Time.unscaledDeltaTime;
        _time += dt;
        _introTime += dt;

        if (_panelGroup != null)
        {
            _panelGroup.alpha = Mathf.Clamp01(_introTime / 0.22f);
        }

        AnimateRows(dt);

        if (_closed)
        {
            return;
        }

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
            AudioManager.Instance?.PlayUiClick();
            Adjust(-1);
        }
        else if (keyboard.dKey.wasPressedThisFrame || keyboard.rightArrowKey.wasPressedThisFrame)
        {
            AudioManager.Instance?.PlayUiClick();
            Adjust(1);
        }
        else if (keyboard.enterKey.wasPressedThisFrame || keyboard.spaceKey.wasPressedThisFrame)
        {
            AudioManager.Instance?.PlayUiClick();
            Confirm();
        }
        else if (keyboard.escapeKey.wasPressedThisFrame)
        {
            AudioManager.Instance?.PlayUiClick();
            Close();
        }
    }

    private void AnimateRows(float dt)
    {
        if (_rows == null)
        {
            return;
        }

        for (int i = 0; i < _rows.Length && i < _highlights.Length; i++)
        {
            SettingRowVisual row = _rows[i];
            if (row == null || row.Visual == null)
            {
                continue;
            }

            float target = i == (int)_selected ? 1f : 0f;
            float highlight = Mathf.Lerp(_highlights[i], target, 1f - Mathf.Exp(-14f * dt));
            _highlights[i] = highlight;
            MenuOptionBuilder.ApplyOptionVisual(row.Visual, highlight, _time);

            if (row.Value != null)
            {
                bool selected = i == (int)_selected;
                string raw = _rawValues[i] ?? string.Empty;
                if (selected && row.Adjustable)
                {
                    row.Value.text = "◀  " + raw + "  ▶";
                }
                else
                {
                    row.Value.text = raw;
                }

                row.Value.color = Color.Lerp(MenuTheme.CreamMuted, MenuTheme.GoldBright, highlight);
            }
        }
    }

    private void MoveSelection(int direction)
    {
        int count = (int)Row.Count;
        _selected = (Row)(((int)_selected + direction + count) % count);
        Refresh();
        AudioManager.Instance?.PlayUiHover();
    }

    private void SelectRow(Row row, bool withSound = true)
    {
        if (_closed || _selected == row)
        {
            return;
        }

        _selected = row;
        Refresh();
        if (withSound)
        {
            AudioManager.Instance?.PlayUiHover();
        }
    }

    private void Adjust(int direction)
    {
        if (_selected == Row.Back)
        {
            MoveSelection(direction);
            return;
        }

        AdjustRow(_selected, direction);
    }

    private void AdjustRow(Row row, int direction)
    {
        switch (row)
        {
            case Row.SfxVolume:
                GameSettings.SfxVolume += direction * GameSettings.VolumeStep;
                break;
            case Row.MusicVolume:
                GameSettings.MusicVolume += direction * GameSettings.VolumeStep;
                break;
            case Row.MusicTrack:
                CycleMusicTrack(direction);
                break;
            case Row.Fullscreen:
                GameSettings.Fullscreen = !GameSettings.Fullscreen;
                break;
            default:
                return;
        }

        Refresh();
    }

    private void CycleMusicTrack(int direction)
    {
        int trackCount = AudioManager.Instance != null ? AudioManager.Instance.MusicTrackCount : 0;
        int optionCount = trackCount + 1;
        int slot = Mathf.Clamp(GameSettings.MusicTrackIndex + 1, 0, optionCount - 1);
        slot = (slot + direction + optionCount) % optionCount;
        GameSettings.MusicTrackIndex = slot - 1;
    }

    private string GetMusicTrackLabel()
    {
        int index = GameSettings.MusicTrackIndex;
        if (index < 0 || AudioManager.Instance == null)
        {
            return "Theo màn";
        }

        string displayName = AudioManager.Instance.GetMusicDisplayName(index);
        return string.IsNullOrEmpty(displayName) ? "Theo màn" : displayName;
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
        _rawValues[(int)Row.SfxVolume] = $"{Mathf.RoundToInt(GameSettings.SfxVolume * 100f)}%";
        _rawValues[(int)Row.MusicVolume] = $"{Mathf.RoundToInt(GameSettings.MusicVolume * 100f)}%";
        _rawValues[(int)Row.MusicTrack] = GetMusicTrackLabel();
        _rawValues[(int)Row.Fullscreen] = GameSettings.Fullscreen ? "Bật" : "Tắt";
        _rawValues[(int)Row.Back] = string.Empty;
    }

    private void Close()
    {
        if (_closed)
        {
            return;
        }

        _closed = true;
        _onClosed?.Invoke();
        Destroy(gameObject);
    }
}
