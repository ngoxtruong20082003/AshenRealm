using UnityEngine;
using UnityEngine.UI;

public class StaminaBarUI : MonoBehaviour
{
    [SerializeField] private PlayerStamina playerStamina;
    [SerializeField] private Image fillImage;

    void OnEnable()
    {
        if (playerStamina != null)
            playerStamina.OnStaminaChanged += UpdateBar;
    }

    void OnDisable()
    {
        if (playerStamina != null)
            playerStamina.OnStaminaChanged -= UpdateBar;
    }

    void Start()
    {
        if (playerStamina != null)
            UpdateBar(playerStamina.CurrentStamina, playerStamina.MaxStamina);
    }

    void UpdateBar(float current, float max)
    {
        if (fillImage == null || max <= 0f) return;
        fillImage.fillAmount = current / max;
    }
}