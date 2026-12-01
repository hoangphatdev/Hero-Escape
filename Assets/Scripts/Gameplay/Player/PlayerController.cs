using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput))]
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;

    private PlayerInput playerInput;
    private Rigidbody2D rb;

    private Vector2 moveInput;

    private void Awake()
    {
       playerInput = GetComponent<PlayerInput>(); 
       rb = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        playerInput.onActionTriggered += OnActionTriggered;

    }

    private void OnDisable()
    {
        playerInput.onActionTriggered -= OnActionTriggered;
    }

    private void OnActionTriggered(InputAction.CallbackContext context)
    {
        // Only process actions from the Player action map.
        if(context.action.actionMap.name != "Player")
        {
            return;
        }

        switch(context.action.name){
            case "Move":
                if(context.phase == InputActionPhase.Performed)
                {
                    moveInput = context.ReadValue<Vector2>();
                }
                else if(context.phase == InputActionPhase.Canceled)
                {
                    moveInput = Vector2.zero;
                }

                break;
            
            case "Jump":
                if(context.phase == InputActionPhase.Performed)
                {
                    Debug.Log("Jump Pressed");
                }
                
                break;
        }
    }

    private void FixedUpdate()
    {
        Vector2 velocity = rb.linearVelocity;
        velocity.x = moveInput.x * moveSpeed;
        rb.linearVelocity = velocity;
    }
}