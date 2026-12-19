using UnityEngine;
using UnityEngine.UI;

public class SkillSlotUI : MonoBehaviour
{
    [SerializeField] private Image _cooldownOverlay;
    [SerializeField] private Text _cooldownText;
    [SerializeField] private Text _levelText;
    [SerializeField] private Outline _outline;
    [SerializeField] private Color _readyColor = new Color(1f, 0.85f, 0.3f, 1f);
    [SerializeField] private Color _cooldownColor = new Color(0.45f, 0.45f, 0.5f, 1f);

    private void Awake()
    {
        if (_cooldownOverlay == null)
        {
            Transform overlay = transform.Find("Cooldown Overlay");
            _cooldownOverlay = overlay != null ? overlay.GetComponent<Image>() : null;
        }

        if (_cooldownText == null)
        {
            Transform text = transform.Find("Cooldown Text");
            _cooldownText = text != null ? text.GetComponent<Text>() : null;
        }

        if (_levelText == null)
        {
            Transform level = transform.Find("Level Text");
            _levelText = level != null ? level.GetComponent<Text>() : null;
        }

        if (_outline == null)
        {
            _outline = GetComponent<Outline>();
        }
    }

    public void Refresh(int level, int maxLevel, float cooldownRemaining, float cooldownFraction)
    {
        if (_cooldownOverlay != null)
        {
            _cooldownOverlay.fillAmount = Mathf.Clamp01(cooldownFraction);
        }

        if (_cooldownText != null)
        {
            _cooldownText.text = cooldownRemaining > 0.05f ? cooldownRemaining.ToString("0.0") : string.Empty;
        }

        if (_levelText != null)
        {
            _levelText.text = level >= maxLevel ? "MAX" : "Lv." + level;
        }

        if (_outline != null)
        {
            _outline.effectColor = cooldownRemaining > 0.05f ? _cooldownColor : _readyColor;
        }
    }
}
