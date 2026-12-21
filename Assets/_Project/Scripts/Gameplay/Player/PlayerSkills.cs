using UnityEngine;

public class PlayerSkills : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerCombat _playerCombat;
    [SerializeField] private Transform _skill1SpawnPoint;

    [Header("Skill Prefab")]
    [SerializeField] private GameObject _skill1Prefab;
    [SerializeField] private bool _attachToPlayer = true; // Tick nếu là chém cận chiến bám theo người

    private void Awake()
    {
        if(_playerCombat == null)
        {
            _playerCombat = GetComponent<PlayerCombat>();
        }
    }

    private void OnEnable()
    {
        if(_playerCombat != null)
        {
            _playerCombat.OnSkill1Executed += HandleSkill1Executed;
            _playerCombat.OnSkill1Canceled += HandleSkill1Canceled;
        }
    }

    private void OnDisable()
    {
        if(_playerCombat != null)
        {
            _playerCombat.OnSkill1Executed -= HandleSkill1Executed;
            _playerCombat.OnSkill1Canceled -= HandleSkill1Canceled;
        }
    }

    private void HandleSkill1Executed()
    {
        if(_skill1Prefab == null && _skill1SpawnPoint == null) return;

        // Xác định hướng Player đang quay mặt (dựa theo localScale.x)
        float facingDir = transform.localScale.x >= 0 ? 1f : -1f;

        // Tạo hiệu ứng tại vị trí _spawnPoint
        GameObject vfx = _attachToPlayer
            ? Instantiate(_skill1Prefab, _skill1SpawnPoint.position, Quaternion.identity, transform)
            : Instantiate(_skill1Prefab, _skill1SpawnPoint.position, Quaternion.identity);

        // Nếu không gắn làm con của Player thì tự lật hướng VFX theo hướng nhân vật
        if (!_attachToPlayer)
        {
            Vector3 scale = vfx.transform.localScale;
            scale.x = Mathf.Abs(scale.x) * facingDir;
            vfx.transform.localScale = scale;
        }
 
    }

    private void HandleSkill1Canceled()
    {
        
    }
}
