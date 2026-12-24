using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Tham chiếu tới các widget HUD được lưu trong prefab <c>HUD.prefab</c> (root Canvas).
/// </summary>
[Serializable]
public class HudWidgets
{
    public Image LowHealthVignette;

    public Image HealthFill;
    public Image HealthChip;
    public Text HealthText;
    public Image HealthGlow;

    public Text ScoreText;
    public RectTransform ScorePill;
    public Text KeyText;
    public Image KeyIcon;
    public Text TimerText;

    public CanvasGroup MessageGroup;
    public Text MessageText;
    public Text HintText;

    public SkillSlotUI[] SkillSlots;
    public Text[] SkillEntryTexts;
    public Text[] SkillEntryStatusTexts;

    public GameObject SkillPanel;
    public Text SkillPanelFooterText;
    public GameObject PausePanel;
    public GameObject VictoryPanel;
    public Text VictorySubtitleText;
    public Text VictoryStatsText;
    public Text VictoryHintText;
}
