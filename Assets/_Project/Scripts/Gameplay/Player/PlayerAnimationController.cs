using UnityEngine;

public class PlayerAnimationController : MonoBehaviour
{
    [SerializeField] private Animator _animator;
    [SerializeField] private PlayerCombat _playerCombat;

    public static PlayerAnimationController Instance {get; private set;}

    private static readonly int speedHash = Animator.StringToHash("speed"); 
    private static readonly int attackHash = Animator.StringToHash("attack");

    private void Awake(){
        if(_animator == null){
            _animator = GetComponent<Animator>();
        }

        if(_playerCombat == null){
            _playerCombat = GetComponent<PlayerCombat>();
        }

        if(Instance != null && Instance != this){
            Destroy(this);
        } else {
            Instance = this;
        }
    }

    private void OnEnable()
    {
        if(_playerCombat != null)
        {
            _playerCombat.OnAttackExecuted += PlayAttackAnimation;
        }
    }

    private void OnDisable()
    {
        if(_playerCombat != null)
        {
            _playerCombat.OnAttackExecuted -= PlayAttackAnimation;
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
