using UnityEngine;

public enum SkillType
{
    AttachedMelee, // Nhóm 1: Cận chiến bám người
    Projectile,    // Nhóm 2: Kiếm khí / Phi tiêu / Cầu lửa
    AoeBurst,      // Nhóm 3: Nổ / Diện rộng tại chỗ
    DotZone,       // Nhóm 4: Vùng DoT / Lửa / Độc / Lốc xoáy
    DashAttack,    // Nhóm 5: Lướt xuyên quái
    ParryShield    // Nhóm 6: Giơ khiên / Phản đòn
}

[CreateAssetMenu(fileName = "NewSkill", menuName = "HeroEscape/Skill Data")]
public class SkillDataSO : ScriptableObject
{
    public string skillName;
    public SkillType skillType;
    public int damage = 20;
    public float cooldown = 2f;
    [Header("Spawn")] 
    public Vector2 spawnOffset = Vector2.zero; //mac dinh la (0,0), xuat hien ngay tai _spawnPoint
    public GameObject skillPrefab; // Để trống nếu là DashAttack hoặc ParryShield
}