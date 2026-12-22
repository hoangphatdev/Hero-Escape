using UnityEngine;

public class PlayerAnimationController : MonoBehaviour
{
    [SerializeField] private Animator _animator;
    [SerializeField] private PlayerSkillController _playerSkillController;

    public static PlayerAnimationController Instance {get; private set;}

    private static readonly int speedHash = Animator.StringToHash("speed"); 
    private static readonly int attackHash = Animator.StringToHash("attack");

    private void Awake(){
        if(_animator == null){
            _animator = GetComponent<Animator>();
        }

        if(Instance != null && Instance != this){
            Destroy(this);
        } else {
            Instance = this;
        }
    }

    private void OnEnable()
    {
        if(_playerSkillController != null)
        {
            _playerSkillController.OnBasicSlashPerformed += PlayAttackAnimation;
        }
    }

    private void OnDisable()
    {
        if(_playerSkillController != null)
        {
            _playerSkillController.OnBasicSlashPerformed -= PlayAttackAnimation;
        }
    }

    public void SetRunning(float speed){
        _animator.SetFloat(speedHash, Mathf.Abs(speed));
    }

    public void PlayAttackAnimation(){
        _animator.ResetTrigger(attackHash);
        _animator.SetTrigger(attackHash);
    }


}
