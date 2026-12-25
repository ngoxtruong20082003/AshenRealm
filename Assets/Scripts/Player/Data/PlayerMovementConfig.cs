using UnityEngine;

[CreateAssetMenu(fileName = "PlayerMovementConfig", menuName = "AshenRealm/Player Movement Config")]
public class PlayerMovementConfig : ScriptableObject
{
    [Header("Locomotion")]
    public float walkSpeed = 3f;
    public float runSpeed = 6f;
    public float rotationSpeed = 12f;

    [Header("Jump & Gravity")]
    public float jumpHeight = 1.5f;
    public float gravity = -20f;
    public float groundedGravity = -2f;
    public float coyoteTime = 0.12f;      // Vẫn nhảy được 0.12s sau khi rời gờ
    public float jumpBufferTime = 0.12f;  // Bấm Space sớm 0.12s trước khi chạm đất vẫn nhảy

    [Header("Animation")]
    public float speedSmoothTime = 0.1f;
    public float minLandDuration = 0.2f;  // Thời gian chơi Jump_Land khi đứng yên

    [Header("Dodge")]
    public float dodgeSpeed = 10f;
    public float dodgeDuration = 0.45f;
    public float dodgeCooldown = 0.35f;
    public float dodgeBufferTime = 0.12f;
    public AnimationCurve dodgeSpeedCurve = new AnimationCurve(
        new Keyframe(0f, 1f),
        new Keyframe(0.7f, 0.7f),
        new Keyframe(1f, 0f)
    );

    [Header("Dodge I-Frames (0 -> 1 theo % dodgeDuration)")]
    [Range(0f, 1f)] public float iFrameStart = 0.1f;
    [Range(0f, 1f)] public float iFrameEnd = 0.75f;

    [Header("Stamina")]
    public float maxStamina = 100f;
    public float staminaRegenRate = 25f;
    public float staminaRegenDelay = 1.0f;      // Chờ 1s sau lần dùng cuối mới hồi
    public float sprintCostPerSecond = 20f;
    public float dodgeCost = 25f;
    [Range(0f, 1f)] public float exhaustedRecoverRatio = 0.2f; // Hồi lên 20% mới chạy lại được
}