using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput))]
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement & Jump")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float jumpForce = 12f;

    [Header("Ground Check")] 
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    private PlayerInput playerInput;
    private InputAction moveAction;
    private InputAction jumpAction;
    private Rigidbody2D rb;
    private Animator animator;

    private Vector2 moveInput;
    private bool isGrounded;
    private bool isFacingRight = true;

    // ma hoa ten bien animator thanh ID so nguyen de toi uu hieu nang
    private static readonly int SpeedHash = Animator.StringToHash("Speed");

    private void Awake()
    {
       playerInput = GetComponent<PlayerInput>(); 
       moveAction = playerInput.actions["Move"];
       jumpAction = playerInput.actions["Jump"];

       rb = GetComponent<Rigidbody2D>();
       animator = GetComponent<Animator>();
    }

    private void OnEnable() => jumpAction.performed += OnJump;

    private void OnDisable()
    {
        // playerInput.onActionTriggered -= OnActionTriggered;
        jumpAction.performed -= OnJump;        
    }

    private void OnJump(InputAction.CallbackContext context)
    {
        if(!isGrounded) return;
        
        // Giữ nguyên vận tốc ngang (x) và đẩy vận tốc dọc (y) hướng lên trên
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
    }

    private void OnDrawGizmosSelected()
    {
        if(groundCheck == null) return;

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
    
    private void OnMove(InputAction.CallbackContext context)
    {
        if(context.phase == InputActionPhase.Performed)
        {
            moveInput = context.ReadValue<Vector2>();
        }
        else if(context.phase == InputActionPhase.Canceled)
        {
            moveInput = Vector2.zero;
        }
    }

    private void Update()
    {
        moveInput = moveAction.ReadValue<Vector2>();     

    // gui gia tri tuyet doi cua truc X vao Animator (luon >=0 du di chuyen sang trai hay phai)
        animator.SetFloat(SpeedHash, Mathf.Abs(moveInput.x));
        // lat huong nhan vat theo chieu di chuyen
        HandleFlip();
    }

    private void HandleFlip()
    {
        if(moveInput.x >0 && !isFacingRight)
        {
            Flip();
        }
        else if(moveInput.x <0 && isFacingRight)
        {
            Flip();
        }
    }

    private void Flip()
    {
        isFacingRight = !isFacingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    private void FixedUpdate()
    {
        // 1. Tạo một vòng tròn nhỏ dưới chân để kiểm tra có chạm Layer Ground không
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        // 2. Di chuyển ngang trên trục X và GIỮ NGUYÊN vận tốc trục Y (để không cản lực nhảy/rơi)
        rb.linearVelocity = new Vector2(moveInput.x * moveSpeed, rb.linearVelocity.y);

        // Vector2 velocity = rb.linearVelocity;
        // velocity.x = moveInput.x * moveSpeed;
        // rb.linearVelocity = velocity;
    }

    // private void OnActionTriggered(InputAction.CallbackContext context)
    // {
    //     // Only process actions from the Player action map.
    //     if(context.action.actionMap.name != "Player")
    //     {
    //         return;
    //     }

    //     switch(context.action.name){
    //         case "Move":
    //             if(context.phase == InputActionPhase.Performed)
    //             {
    //                 moveInput = context.ReadValue<Vector2>();
    //             }
    //             else if(context.phase == InputActionPhase.Canceled)
    //             {
    //                 moveInput = Vector2.zero;
    //             }

    //             break;
            
    //         case "Jump":
    //             if(context.phase == InputActionPhase.Performed)
    //             {
    //                 Debug.Log("Jump Pressed");
    //             }
                
    //             break;
    //     }
    // }

    
}