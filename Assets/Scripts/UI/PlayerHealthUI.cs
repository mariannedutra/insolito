using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthUI : MonoBehaviour
{
    [SerializeField] private Image healthFill;
    [SerializeField] private PlayerHealth playerHealth;

    void Update()
    {
        float fillAmount = (float)playerHealth.GetCurrentHealth() / playerHealth.GetMaxHealth();
        healthFill.fillAmount = fillAmount;
    }
}