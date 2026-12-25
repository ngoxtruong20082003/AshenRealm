using UnityEngine;

[RequireComponent(typeof(PlayerController))]
public class PlayerAnimator : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private PlayerMovementConfig config;

    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int LocomotionHash = Animator.StringToHash("Locomotion");
    private static readonly int JumpStartHash = Animator.StringToHash("Jump_Start");
    private static readonly int JumpIdleHash = Animator.StringToHash("Jump_Idle");
    private static readonly int JumpLandHash = Animator.StringToHash("Jump_Land");
    private static readonly int DodgeForwardHash = Animator.StringToHash("Dodge_Forward");

    private PlayerController controller;
    private int currentState;
    private float smoothedSpeed;
    private float landTimer;
    private float jumpStartTimer;

    void Awake()
    {
        controller = GetComponent<PlayerController>();
        currentState = LocomotionHash;
    }

    void OnEnable()
    {
        controller.OnJumped += HandleJump;
        controller.OnLanded += HandleLand;
        controller.OnDodged += HandleDodge;
        controller.OnDodgeEnded += HandleDodgeEnd;
    }

    void OnDisable()
    {
        controller.OnJumped -= HandleJump;
        controller.OnLanded -= HandleLand;
        controller.OnDodged -= HandleDodge;
        controller.OnDodgeEnded -= HandleDodgeEnd;
    }

    void Update()
    {
        if (animator == null) return;

        // Cập nhật tham số Speed mượt cho Blend Tree
        smoothedSpeed = Mathf.Lerp(
            smoothedSpeed,
            controller.NormalizedSpeed,
            1f - Mathf.Exp(-Time.deltaTime / config.speedSmoothTime)
        );
        animator.SetFloat(SpeedHash, smoothedSpeed);

        if (controller.IsDodging)
            return;

        // Điều phối state
        if (!controller.IsGrounded)
        {
            if (currentState == JumpStartHash)
            {
                jumpStartTimer -= Time.deltaTime;
                if (jumpStartTimer <= 0f || controller.VerticalVelocity <= 0f)
                    PlayState(JumpIdleHash, 0.12f);
            }
            else if (currentState != JumpIdleHash)
            {
                PlayState(JumpIdleHash, 0.12f); // Bước khỏi vách đá không cần nhảy
            }
            return;
        }

        if (currentState == JumpLandHash)
        {
            landTimer -= Time.deltaTime;
            // Đang bấm di chuyển hoặc hết thời gian đáp đất -> về Locomotion ngay
            if (controller.HasMoveInput || landTimer <= 0f)
                PlayState(LocomotionHash, 0.12f);
            return;
        }

        if (currentState != LocomotionHash)
            PlayState(LocomotionHash, 0.12f);
    }

    void HandleJump()
    {
        jumpStartTimer = 0.25f;
        PlayState(JumpStartHash, 0.08f);
    }

    void HandleLand()
    {
        if (controller.HasMoveInput)
        {
            PlayState(LocomotionHash, 0.12f);
        }
        else
        {
            landTimer = config.minLandDuration;
            PlayState(JumpLandHash, 0.08f);
        }
    }

    void PlayState(int stateHash, float transitionDuration)
    {
        if (currentState == stateHash) return;
        currentState = stateHash;
        animator.CrossFadeInFixedTime(stateHash, transitionDuration);
    }

     void HandleDodge()
    {
        PlayState(DodgeForwardHash, 0.08f);
    }

    void HandleDodgeEnd()
    {
        PlayState(controller.IsGrounded ? LocomotionHash : JumpIdleHash, 0.12f);
    }
}