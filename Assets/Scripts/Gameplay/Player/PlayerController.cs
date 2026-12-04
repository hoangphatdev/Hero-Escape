using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(PlayerInput))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(PlayerAnimation))]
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
    private PlayerAnimation playerAnimation;

    private Vector2 moveInput;
    private bool isGrounded;
    private bool isFacingRight = true;

    private void Awake()
    {
       playerInput = GetComponent<PlayerInput>(); 
       moveAction = playerInput.actions["Move"];
       jumpAction = playerInput.actions["Jump"];

       rb = GetComponent<Rigidbody2D>();

       playerAnimation = GetComponent<PlayerAnimation>();

    }

    private void OnEnable()
    {
        moveAction.performed += OnMove;
        moveAction.canceled += OnMove;

        jumpAction.performed += OnJump;
    }  

    private void OnDisable()
    {
        moveAction.performed -= OnMove;
        moveAction.canceled -= OnMove;

        jumpAction.performed -= OnJump;        
    }

    private void Update()
    {
    // gui gia tri tuyet doi cua truc X vao Animator (luon >=0 du di chuyen sang trai hay phai)
        playerAnimation.UpdateMovement(Mathf.Abs(moveInput.x));
        HandleFlip();
    }

    private void FixedUpdate()
    {
        // 1. Tạo một vòng tròn nhỏ dưới chân để kiểm tra có chạm Layer Ground không
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        // 2. Di chuyển ngang trên trục X và GIỮ NGUYÊN vận tốc trục Y 
        rb.linearVelocity = new Vector2(moveInput.x * moveSpeed, rb.linearVelocity.y);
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

    // xoay sprite cua player theo chieu di chuyen (ca cac GameObject con nhu Attack Point, vu khi,...)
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
 
}