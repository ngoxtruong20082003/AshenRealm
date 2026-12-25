using System;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerInputReader))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private PlayerMovementConfig config;
    [SerializeField] private ThirdPersonCamera cameraController;

    private CharacterController controller;
    private PlayerInputReader input;

    private float verticalVelocity;
    private float coyoteTimer;
    private float jumpBufferTimer;
    private bool wasGrounded;

    public bool IsGrounded { get; private set; }
    public float VerticalVelocity => verticalVelocity;
    public float NormalizedSpeed { get; private set; } // 0 = idle, 0.5 = walk, 1 = run
    public bool HasMoveInput => input.MoveInput.sqrMagnitude > 0.01f;

    private float dodgeTimer;
    private float dodgeCooldownTimer;
    private float dodgeBufferTimer;
    private Vector3 dodgeDirection;

    public bool IsDodging { get; private set; }
    public bool IsInvincible { get; private set; }

    public event Action OnDodged;
    public event Action OnDodgeEnded;

    public event Action OnJumped;
    public event Action OnLanded;

    private PlayerStamina stamina;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        input = GetComponent<PlayerInputReader>();
        wasGrounded = controller.isGrounded;
        IsGrounded = wasGrounded;
        stamina = GetComponent<PlayerStamina>();
    }

    void Update()
    {
        UpdateTimers();
        TryStartDodge();

        Vector3 horizontalVelocity = IsDodging
            ? CalculateDodgeVelocity()
            : CalculateHorizontalVelocity();

        HandleJumpAndGravity();

        // Chỉ gọi controller.Move DUY NHẤT 1 lần mỗi frame
        Vector3 finalVelocity = horizontalVelocity + Vector3.up * verticalVelocity;
        controller.Move(finalVelocity * Time.deltaTime);

        UpdateGroundedState();
    }

    void UpdateTimers()
    {
        if (IsGrounded)
            coyoteTimer = config.coyoteTime;
        else
            coyoteTimer -= Time.deltaTime;

        if (input.JumpPressedThisFrame)
            jumpBufferTimer = config.jumpBufferTime;
        else
            jumpBufferTimer -= Time.deltaTime;

        if (dodgeCooldownTimer > 0f)
            dodgeCooldownTimer -= Time.deltaTime;

        if (input.DodgePressedThisFrame)
            dodgeBufferTimer = config.dodgeBufferTime;
        else
            dodgeBufferTimer -= Time.deltaTime;
    }

    Vector3 CalculateHorizontalVelocity()
    {
        Vector2 moveInput = input.MoveInput;
        bool isMoving = moveInput.sqrMagnitude > 0.01f;
        bool wantsToRun = input.IsRunning && isMoving && IsGrounded;

        bool canRun = wantsToRun && (stamina == null || stamina.TryDrain(config.sprintCostPerSecond));
        float speed = canRun ? config.runSpeed : config.walkSpeed;

        Vector3 moveDir = GetCameraRelativeInputDirection();

        if (moveDir.sqrMagnitude > 0.01f)
        {
            Quaternion targetRot = Quaternion.LookRotation(moveDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, config.rotationSpeed * Time.deltaTime);
        }

        NormalizedSpeed = isMoving ? (canRun ? 1f : 0.5f) : 0f;

        return moveDir * speed;
    }

    void HandleJumpAndGravity()
    {
        if (IsGrounded && verticalVelocity < 0f)
            verticalVelocity = config.groundedGravity;

        if (!IsDodging && jumpBufferTimer > 0f && coyoteTimer > 0f)
        {
            verticalVelocity = Mathf.Sqrt(config.jumpHeight * -2f * config.gravity);
            coyoteTimer = 0f;
            jumpBufferTimer = 0f;
            IsGrounded = false; // Ngắt ngay lập tức để Animator không nhận nhầm grounded
            OnJumped?.Invoke();
        }

        verticalVelocity += config.gravity * Time.deltaTime;
    }

    void UpdateGroundedState()
    {
        IsGrounded = controller.isGrounded;

        // Vừa chạm đất từ trên không
        if (!wasGrounded && IsGrounded && verticalVelocity <= 0f)
        {
            OnLanded?.Invoke();
        }

        wasGrounded = IsGrounded;
    }

    void TryStartDodge()
    {
        
        if (IsDodging || !IsGrounded || dodgeCooldownTimer > 0f || dodgeBufferTimer <= 0f)
            return;

        if (stamina != null && !stamina.TryConsume(config.dodgeCost))
            return;

        Vector3 inputDir = GetCameraRelativeInputDirection();
        dodgeDirection = inputDir.sqrMagnitude > 0.01f ? inputDir.normalized : transform.forward;
        transform.rotation = Quaternion.LookRotation(dodgeDirection);

        IsDodging = true;
        dodgeTimer = 0f;
        dodgeBufferTimer = 0f;
        OnDodged?.Invoke();
    }

    Vector3 CalculateDodgeVelocity()
    {
        dodgeTimer += Time.deltaTime;
        float progress = Mathf.Clamp01(dodgeTimer / config.dodgeDuration);

        // Bật/tắt bất tử theo khoảng I-Frame
        IsInvincible = progress >= config.iFrameStart && progress <= config.iFrameEnd;

        if (dodgeTimer >= config.dodgeDuration)
        {
            IsDodging = false;
            IsInvincible = false;
            dodgeCooldownTimer = config.dodgeCooldown;
            OnDodgeEnded?.Invoke();
            return Vector3.zero;
        }

        float curveValue = config.dodgeSpeedCurve.Evaluate(progress);
        return dodgeDirection * (config.dodgeSpeed * curveValue);
    }

    Vector3 GetCameraRelativeInputDirection()
    {
        Vector2 moveInput = input.MoveInput;
        float cameraYaw = cameraController != null ? cameraController.Yaw : transform.eulerAngles.y;
        Quaternion yawRotation = Quaternion.Euler(0f, cameraYaw, 0f);
        return yawRotation * new Vector3(moveInput.x, 0f, moveInput.y);
    }
}