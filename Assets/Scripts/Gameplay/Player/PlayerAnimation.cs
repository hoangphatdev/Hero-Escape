using UnityEngine;

[RequireComponent(typeof(Animator))]
public class PlayerAnimation : MonoBehaviour
{
    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    // private static readonly int IsGroundedHash = Animator.StringToHash("IsGrounded");
    // private static readonly int VerticalVelocityHash = Animator.StringToHash("VerticalVelocity");
    private static readonly int AttackHash = Animator.StringToHash("isAttack");

    private Animator animator;
    
    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        
    }

    public void UpdateMovement(float moveInputX)
    {
        animator.SetFloat(SpeedHash, moveInputX);
    }
    public void TriggerAttack()
    {
        animator.SetTrigger(AttackHash);
    }
}
