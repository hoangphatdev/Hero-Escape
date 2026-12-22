using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerSkillController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerController _playerController;
    [SerializeField] private PlayerInput _playerInput;

    [SerializeField] private DashAttackSkill _dashAttackSkill;
    [SerializeField] private ParryShieldSkill _parryShieldSkill;
    [SerializeField] private Transform _spawnPoint;

    [Header("Positon In Player")]
    [SerializeField] private Transform _playerTopPosition;
    [SerializeField] private Transform _playerCenterPosition;
    [SerializeField] private Transform _playerBottomPosition;

    [Header("Skills Config")]
    [SerializeField] private SkillDataSO[] _skills;

    public event Action OnBasicSlashPerformed;

    // -- input action 
    private InputAction _skill1Action;
    private InputAction _skill2Action;
    private InputAction _skill3Action;
    private InputAction _skill4Action;
    private InputAction _skill5Action;
    private InputAction _skill6Action;

    private float[] _cooldownTimers;

    public event Action<int, float> OnSkillCooldownStarted;
    public event Action<int, SkillDataSO> OnSkillCast;

    public int SkillCount => _skills != null ? _skills.Length : 0;

    private void Awake()
    {
        if (_playerController == null) _playerController = GetComponent<PlayerController>();
        if (_playerInput == null) _playerInput = GetComponent<PlayerInput>();
        if (_dashAttackSkill == null) _dashAttackSkill = GetComponent<DashAttackSkill>();
        if (_parryShieldSkill == null) _parryShieldSkill = GetComponent<ParryShieldSkill>();

        _cooldownTimers = new float[_skills != null ? _skills.Length : 0];
    }

    private void OnEnable()
    {
        if (_playerInput == null || _playerInput.actions == null)
        {
            Debug.LogWarning("PlayerSkillController: PlayerInput hoặc Actions asset chưa được gán.", this);
            return;
        }

        _skill1Action = _playerInput.actions.FindAction("Skill1");        
        _skill2Action = _playerInput.actions.FindAction("Skill2");
        _skill3Action = _playerInput.actions.FindAction("Skill3");
        _skill4Action = _playerInput.actions.FindAction("Skill4");
        _skill5Action = _playerInput.actions.FindAction("Skill5");
        _skill6Action = _playerInput.actions.FindAction("Skill6");

        if(_skill1Action != null) _skill1Action.performed += HandleSkill1Performed;
        if(_skill2Action != null) _skill2Action.performed += HandleSkill2Performed;
        if(_skill3Action != null) _skill3Action.performed += HandleSkill3Performed;
        if(_skill4Action != null) _skill4Action.performed += HandleSkill4Performed;
        if(_skill5Action != null) _skill5Action.performed += HandleSkill5Performed;
        if(_skill6Action != null) _skill6Action.performed += HandleSkill6Performed;
        
    }

    private void OnDisable()
    {        
        if(_skill1Action != null) _skill1Action.performed -= HandleSkill1Performed;
        if(_skill2Action != null) _skill2Action.performed -= HandleSkill2Performed;
        if(_skill3Action != null) _skill3Action.performed -= HandleSkill3Performed;
        if(_skill4Action != null) _skill4Action.performed -= HandleSkill4Performed;
        if(_skill5Action != null) _skill5Action.performed -= HandleSkill5Performed;
        if(_skill6Action != null) _skill6Action.performed -= HandleSkill6Performed;

        _skill1Action = null;
        _skill2Action = null;
        _skill3Action = null;
        _skill4Action = null;
        _skill5Action = null;
        _skill6Action = null;
    }

    private void Update()
    {
        for (int i = 0; i < _cooldownTimers.Length; i++)
        {
            if (_cooldownTimers[i] > 0f)
                _cooldownTimers[i] = Mathf.Max(0f, _cooldownTimers[i] - Time.deltaTime);
        }
    }

    public SkillDataSO GetSkillData(int skillIndex)
    {
        return _skills != null && skillIndex >= 0 && skillIndex < _skills.Length ? _skills[skillIndex] : null;
    }

    public float GetCooldownRemaining(int skillIndex)
    {
        return _cooldownTimers != null && skillIndex >= 0 && skillIndex < _cooldownTimers.Length
            ? _cooldownTimers[skillIndex]
            : 0f;
    }

    public float GetCooldownFraction(int skillIndex)
    {
        SkillDataSO skill = GetSkillData(skillIndex);
        if (skill == null || skill.cooldown <= 0f)
        {
            return 0f;
        }

        return Mathf.Clamp01(GetCooldownRemaining(skillIndex) / skill.cooldown);
    }

    public void ResetCooldowns()
    {
        if (_cooldownTimers == null)
        {
            return;
        }

        for (int i = 0; i < _cooldownTimers.Length; i++)
        {
            _cooldownTimers[i] = 0f;
        }
    }

    private void HandleSkill1Performed(InputAction.CallbackContext context)
    {

        CastSkillByName("Basic Slash");
        OnBasicSlashPerformed?.Invoke();
    }

    private void HandleSkill2Performed(InputAction.CallbackContext context)
    {
        CastSkillByName("Dash Attack");
    }

    private void HandleSkill3Performed(InputAction.CallbackContext context)
    {
        CastSkillByName("Aoe Burst");
    }

    private void HandleSkill4Performed(InputAction.CallbackContext context)
    {
        CastSkillByName("Projectile");
    }

    private void HandleSkill5Performed(InputAction.CallbackContext context)
    {
        CastSkillByName("Dot Zone");
    }

    private void HandleSkill6Performed(InputAction.CallbackContext context)
    {
        Debug.Log("Parry");
        CastSkillByName("Parry Shield");
    }



    public void CastSkill(int skillIndex)
    {
        // Debug.Log($"[CastSkill] index={skillIndex}, cd={_cooldownTimers[skillIndex]}, prefab={_skills[skillIndex]?.skillPrefab}, spawn={_spawnPoint}");
        if (_skills == null || skillIndex < 0 || skillIndex >= _skills.Length) return;
        if (_cooldownTimers[skillIndex] > 0f) return;

        SkillDataSO skill = _skills[skillIndex];
        if (skill == null) return;

        float facingDir = (_playerController != null && !_playerController.IsFacingRight) ? -1f : 1f;

        // Nhóm 5: Dash Attack
        if (skill.skillType == SkillType.DashAttack && _dashAttackSkill != null)
        {
            if (_dashAttackSkill.IsDashing) return;
            StartCooldown(skillIndex, skill.cooldown);
            _dashAttackSkill.Execute(facingDir, skill.damage);
            OnSkillCast?.Invoke(skillIndex, skill);
            return;
        }

        // Nhóm 6: Parry / Shield
        if (skill.skillType == SkillType.ParryShield && _parryShieldSkill != null)
        {
            if (_parryShieldSkill.IsBlocking) return;
            StartCooldown(skillIndex, skill.cooldown);
            _parryShieldSkill.Execute();
            OnSkillCast?.Invoke(skillIndex, skill);
            return;
        }

        // Nhóm 1–4: Sinh Prefab
        if (skill.skillPrefab == null || _spawnPoint == null) return;

        StartCooldown(skillIndex, skill.cooldown);

        Vector3 spawnPos = _spawnPoint.position + new Vector3(skill.spawnOffset.x * facingDir, skill.spawnOffset.y, 0f);
        Transform parent = (skill.skillType == SkillType.AttachedMelee) ? transform : null;
        GameObject instance = Instantiate(skill.skillPrefab, spawnPos, Quaternion.identity, parent);

        // Nếu không làm con Player thì tự lật theo hướng mặt
        if (parent == null)
        {
            Vector3 scale = instance.transform.localScale;
            scale.x = Mathf.Abs(scale.x) * facingDir;
            instance.transform.localScale = scale;
        }

        if (instance.TryGetComponent<ProjectileSkill>(out var projectile))
            projectile.Launch(facingDir, skill.damage);
        else if (instance.TryGetComponent<SkillHitbox>(out var hitbox))
            hitbox.Init(skill.damage);
        else if (instance.TryGetComponent<DotZoneSkill>(out var dotZone))
            dotZone.Init(skill.damage, facingDir);

        OnSkillCast?.Invoke(skillIndex, skill);
    }

    private void StartCooldown(int skillIndex, float cooldown)
    {
        _cooldownTimers[skillIndex] = cooldown;
        OnSkillCooldownStarted?.Invoke(skillIndex, cooldown);
    }

    public void CastSkillByType(SkillType type)
    {
    if (_skills == null) return;

    for (int i = 0; i < _skills.Length; i++)
    {
        if (_skills[i] != null && _skills[i].skillType == type)
        {
            CastSkill(i);
            return;
        }
    }
    }

    public void CastSkillByName(string skillName)
{
    if (string.IsNullOrWhiteSpace(skillName)) return;

    for (int i = 0; i < _skills.Length; i++)
    {
        if (_skills[i] == null || string.IsNullOrWhiteSpace(_skills[i].skillName)) continue;

        if (string.Equals(_skills[i].skillName.Trim(), skillName.Trim(), System.StringComparison.OrdinalIgnoreCase))
        {
            CastSkill(i);
            return;
        }
    }

    Debug.LogWarning($"[CastSkillByName] Không tìm thấy skill tên: '{skillName}' trong mảng _skills!");
}
}