using System;
using UnityEngine;

public class PlayerStamina : MonoBehaviour
{
    [SerializeField] private PlayerMovementConfig config;

    public float CurrentStamina { get; private set; }
    public float MaxStamina => config != null ? config.maxStamina : 100f;
    public float Normalized => MaxStamina > 0f ? CurrentStamina / MaxStamina : 0f;
    public bool IsExhausted { get; private set; }

    // (current, max)
    public event Action<float, float> OnStaminaChanged;

    private float regenDelayTimer;

    void Awake()
    {
        CurrentStamina = MaxStamina;
    }

    void Start()
    {
        NotifyChanged();
    }

    void Update()
    {
        if (config == null) return;

        if (regenDelayTimer > 0f)
        {
            regenDelayTimer -= Time.deltaTime;
            return;
        }

        if (CurrentStamina < MaxStamina)
        {
            CurrentStamina = Mathf.Min(MaxStamina, CurrentStamina + config.staminaRegenRate * Time.deltaTime);

            if (IsExhausted && Normalized >= config.exhaustedRecoverRatio)
                IsExhausted = false;

            NotifyChanged();
        }
    }

    // Dùng cho hành động tức thời (Dodge, sau này thêm Attack)
    public bool TryConsume(float amount)
    {
        if (amount <= 0f) return true;
        if (CurrentStamina < amount) return false;

        CurrentStamina = Mathf.Max(0f, CurrentStamina - amount);
        regenDelayTimer = config.staminaRegenDelay;

        if (CurrentStamina <= 0f)
            IsExhausted = true;

        NotifyChanged();
        return true;
    }

    // Dùng cho hành động giữ nút (Sprint)
    public bool TryDrain(float costPerSecond)
    {
        if (IsExhausted || CurrentStamina <= 0f)
            return false;

        float cost = costPerSecond * Time.deltaTime;
        CurrentStamina = Mathf.Max(0f, CurrentStamina - cost);
        regenDelayTimer = config.staminaRegenDelay;

        if (CurrentStamina <= 0f)
            IsExhausted = true;

        NotifyChanged();
        return true;
    }

    void NotifyChanged()
    {
        OnStaminaChanged?.Invoke(CurrentStamina, MaxStamina);
    }
}