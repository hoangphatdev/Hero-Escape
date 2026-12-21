using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D), typeof(PlayerInput))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float _moveSpeed = 6f;
    [SerializeField] private float _jumpForce = 12.5f;
    [SerializeField] private float _gravityScaleNormal = 3f;
    [SerializeField] private float _gravityScaleFall = 4.5f;
    [SerializeField] private float _moveInputDeadZone = 0.01f;

    [Header("Jump Feel")]
    [SerializeField] private float _coyoteTime = 0.1f;
    [SerializeField] private float _jumpBufferTime = 0.1f;
    [SerializeField, Range(0f, 1f)] private float _jumpCutMultiplier = 0.5f;

    [Header("Ground Check")]
    [SerializeField] private Transform _groundCheck;
    [SerializeField] private Vector2 _groundCheckSize = new Vector2(0.55f, 0.12f);
    [SerializeField] private LayerMask _groundLayer;

    [Header("References")]
    [SerializeField] private PlayerInput _playerInput;
    [SerializeField] private SpriteRenderer _spriteRenderer;

    private const string MoveActionName = "Move";
    private const string JumpActionName = "Jump";

    private Rigidbody2D _rigidbody;
    private InputAction _moveAction;
    private InputAction _jumpAction;

    private Vector2 _moveInput;
    private bool _isGrounded;
    private bool _isFacingRight = true;
    private bool _jumpHeld;
    private bool _jumpRequested;
    private bool _canCutJump;
    private float _lastGroundedTime = float.NegativeInfinity;
    private float _lastJumpPressedTime = float.NegativeInfinity;
    private float _horizontalControlLockedUntil = float.NegativeInfinity;
    private PhysicsMaterial2D _frictionlessMaterial;
    private bool _isDashing;
    private Vector2 _dashVelocity;
    private float _dashEndTime;

    public bool IsGrounded => _isGrounded;
    public bool IsFacingRight => _isFacingRight;
    public int FacingDirection => _isFacingRight ? 1 : -1;

    public event Action OnMoveExecuted;
    public event Action OnMoveStopped;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();

        if (_playerInput == null)
        {
            _playerInput = GetComponent<PlayerInput>();
        }

        if (_spriteRenderer == null)
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
        }

        _rigidbody.gravityScale = _gravityScaleNormal;

        // Vật liệu không ma sát để giữ nhảy không bị dính khi đang ép vào tường/bậc.
        _frictionlessMaterial = new PhysicsMaterial2D("PlayerFrictionless")
        {
            friction = 0f,
            bounciness = 0f
        };
        Collider2D playerCollider = GetComponent<Collider2D>();
        if (playerCollider != null)
        {
            playerCollider.sharedMaterial = _frictionlessMaterial;
        }

        if (_groundCheck == null)
        {
            Debug.LogWarning("PlayerController: chưa gán GroundCheck transform.", this);
        }

        if (_groundLayer.value == 0)
        {
            Debug.LogWarning("PlayerController: Ground LayerMask đang trống.", this);
        }
    }

    private void OnEnable()
    {
        _lastGroundedTime = float.NegativeInfinity;
        _lastJumpPressedTime = float.NegativeInfinity;
        _jumpHeld = false;
        _jumpRequested = false;
        _canCutJump = false;
        _moveInput = Vector2.zero;

        if (_playerInput == null || _playerInput.actions == null)
        {
            Debug.LogWarning("PlayerController: PlayerInput hoặc Actions asset chưa được gán.", this);
            return;
        }

        _moveAction = _playerInput.actions.FindAction(MoveActionName, false);
        _jumpAction = _playerInput.actions.FindAction(JumpActionName, false);

        if (_moveAction == null || _jumpAction == null)
        {
            Debug.LogWarning("PlayerController: thiếu action Move hoặc Jump trong PlayerInput actions.", this);
            return;
        }

        _jumpAction.performed += OnJumpPerformed;
        _jumpAction.canceled += OnJumpCanceled;

        _moveAction.performed += OnMovePerformed;
        _moveAction.canceled += HandleMoveStopped;
    }

    private void OnDisable()
    {
        if (_jumpAction != null)
        {
            _jumpAction.performed -= OnJumpPerformed;
            _jumpAction.canceled -= OnJumpCanceled;
        }

        if( _moveAction != null)
        {
            _moveAction.performed -= OnMovePerformed;
            _moveAction.canceled -= HandleMoveStopped;
        }

        _moveAction = null;
        _jumpAction = null;
        _moveInput = Vector2.zero;
        _jumpHeld = false;
        _jumpRequested = false;
        _canCutJump = false;
        EndDash();
    }

    private void OnDestroy()
    {
        if (_frictionlessMaterial != null)
        {
            Destroy(_frictionlessMaterial);
        }
    }

    private void Update()
    {
        if (_moveAction == null)
        {
            return;
        }

        Vector2 move = _moveAction.ReadValue<Vector2>();
        _moveInput = new Vector2(Mathf.Abs(move.x) >= _moveInputDeadZone ? move.x : 0f, 0f);

        PlayerAnimationController.Instance?.SetRunning(_moveInput.x);

        UpdateGrounded();
        UpdateFacing();
        TryQueueJump();
    }

    private void FixedUpdate()
    {
        if (_isDashing)
        {
            if (Time.time < _dashEndTime)
            {
                _rigidbody.gravityScale = 0f;
                _rigidbody.linearVelocity = _dashVelocity;
                return;
            }

            EndDash();
        }

        Vector2 velocity = _rigidbody.linearVelocity;

        if (_jumpRequested)
        {
            _jumpRequested = false;
            velocity.y = _jumpForce;
            _canCutJump = true;
            AudioManager.Instance?.PlayJump();
        }

        if (Time.time >= _horizontalControlLockedUntil)
        {
            velocity.x = _moveInput.x * _moveSpeed;
        }

        if (_canCutJump)
        {
            if (!_jumpHeld && velocity.y > 0f)
            {
                velocity.y *= _jumpCutMultiplier;
                _canCutJump = false;
            }
            else if (velocity.y <= 0f)
            {
                _canCutJump = false;
            }
        }

        _rigidbody.gravityScale = velocity.y < 0f ? _gravityScaleFall : _gravityScaleNormal;
        _rigidbody.linearVelocity = velocity;
    }
   
    private void OnJumpPerformed(InputAction.CallbackContext context)
    {
        _lastJumpPressedTime = Time.time;
        _jumpHeld = true;
    }

    private void OnJumpCanceled(InputAction.CallbackContext context)
    {
        _jumpHeld = false;
    }

    private void OnMovePerformed(InputAction.CallbackContext context)
    {
        OnMoveExecuted?.Invoke();
    }

    private void HandleMoveStopped(InputAction.CallbackContext context)
    {
        OnMoveStopped?.Invoke();
    }

    public void ResetMovementState()
    {
        _moveInput = Vector2.zero;
        _jumpHeld = false;
        _jumpRequested = false;
        _canCutJump = false;
        _isGrounded = false;
        _lastGroundedTime = float.NegativeInfinity;
        _lastJumpPressedTime = float.NegativeInfinity;
        _horizontalControlLockedUntil = float.NegativeInfinity;
        _isDashing = false;

        if (_rigidbody != null)
        {
            _rigidbody.gravityScale = _gravityScaleNormal;
        }
    }

    public void StartDash(float direction, float speed, float duration)
    {
        if (duration <= 0f || speed <= 0f)
        {
            return;
        }

        float normalizedDirection = direction >= 0f ? 1f : -1f;
        _isDashing = true;
        _dashEndTime = Time.time + duration;
        _dashVelocity = new Vector2(normalizedDirection * speed, 0f);
        _horizontalControlLockedUntil = _dashEndTime;

        if (_rigidbody != null)
        {
            _rigidbody.gravityScale = 0f;
            _rigidbody.linearVelocity = _dashVelocity;
        }
    }

    private void EndDash()
    {
        if (!_isDashing)
        {
            return;
        }

        _isDashing = false;

        if (_rigidbody != null)
        {
            Vector2 velocity = _rigidbody.linearVelocity;
            velocity.x = Mathf.Clamp(velocity.x, -_moveSpeed, _moveSpeed);
            _rigidbody.linearVelocity = velocity;
            _rigidbody.gravityScale = _gravityScaleNormal;
        }
    }

    public void ApplyKnockback(Vector2 velocity, float horizontalControlLockDuration)
    {
        _horizontalControlLockedUntil = Time.time + Mathf.Max(0f, horizontalControlLockDuration);

        if (_rigidbody != null)
        {
            _rigidbody.linearVelocity = velocity;
        }
    }

    private void UpdateGrounded()
    {
        if (_groundCheck == null)
        {
            _isGrounded = false;
            return;
        }

        bool wasGrounded = _isGrounded;
        _isGrounded = Physics2D.OverlapBox(_groundCheck.position, _groundCheckSize, 0f, _groundLayer) != null;

        if (_isGrounded)
        {
            _lastGroundedTime = Time.time;
            _canCutJump = false;

            if (!wasGrounded && _rigidbody != null && _rigidbody.linearVelocity.y < -0.5f)
            {
                CombatFeedback.Instance?.PlayLandingDust(_groundCheck.position);
                AudioManager.Instance?.PlayLanding();
            }
        }
    }

    private void UpdateFacing()
    {
    if (_moveInput.x == 0f)
    {
        return;
    }

    bool shouldFaceRight = _moveInput.x > 0f;
    if (shouldFaceRight == _isFacingRight)
    {
        return;
    }

    _isFacingRight = shouldFaceRight;

    Vector3 scale = transform.localScale;
    scale.x = Mathf.Abs(scale.x) * (_isFacingRight ? 1f : -1f);
    transform.localScale = scale;
}
    // private void UpdateFacing()
    // {
    //     if (_moveInput.x == 0f)
    //     {
    //         return;
    //     }

    //     bool shouldFaceRight = _moveInput.x > 0f;
    //     if (shouldFaceRight == _isFacingRight)
    //     {
    //         return;
    //     }

    //     _isFacingRight = shouldFaceRight;

    //     if (_spriteRenderer != null)
    //     {
    //         _spriteRenderer.flipX = !_isFacingRight;
    //     }
    // }

    private void TryQueueJump()
    {
        bool hasBufferedJump = Time.time - _lastJumpPressedTime <= _jumpBufferTime;
        bool hasCoyoteTime = Time.time - _lastGroundedTime <= _coyoteTime;

        if (!hasBufferedJump || !hasCoyoteTime)
        {
            return;
        }

        _jumpRequested = true;
        _lastJumpPressedTime = float.NegativeInfinity;
        _lastGroundedTime = float.NegativeInfinity;
    }

    private void OnDrawGizmosSelected()
    {
        if (_groundCheck == null)
        {
            return;
        }

        Gizmos.color = Application.isPlaying && _isGrounded ? Color.green : Color.yellow;
        Gizmos.DrawWireCube(_groundCheck.position, _groundCheckSize);
    }
}
