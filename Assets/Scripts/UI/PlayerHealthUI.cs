using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthUI : MonoBehaviour
{
    [SerializeField] private Image healthFill;
    [SerializeField] private PlayerHealth playerHealth;

    private void Awake()
    {
        // Fallback bindings so we don't hit null in Update.
        if (playerHealth == null)
        {
            playerHealth = FindFirstObjectByType<PlayerHealth>();
        }

        if (healthFill == null)
        {
            // Try to find the first Image under this UI element.
            healthFill = GetComponentInChildren<Image>();
        }
    }

    void Update()
    {
        if (playerHealth == null || healthFill == null) return;

        float fillAmount = (float)playerHealth.GetCurrentHealth() / playerHealth.GetMaxHealth();
        healthFill.fillAmount = fillAmount;
    }
}
