using UnityEngine;
using System.Collections;

public class EnemyHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 100;

    [SerializeField] private int currentHealth;

    [Header("Blink Settings")]
    [SerializeField] private float blinkDuration = 0.1f;
    [SerializeField] private int blinkCount = 5;
    [SerializeField] private float damageBlinkDuration = 0.05f;
    [SerializeField] private int damageBlinkCount = 3;
    private bool isBlinkingFromDamage = false;

    private bool isDying = false;
    private SpriteRenderer spriteRenderer;
    private EnemyMovement movement;

    void Start()
    {
        currentHealth = maxHealth;
        spriteRenderer = GetComponent<SpriteRenderer>();
        movement = GetComponent<EnemyMovement>();
    }

    void Update()
    {
        if (!isDying && currentHealth <= 0)
        {
            StartCoroutine(BlinkBeforeDeath());
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDying) return; // não recebe dano se já tá morrendo

        currentHealth -= damage;

        if (!isBlinkingFromDamage && currentHealth > 0)
        {
            StartCoroutine(BlinkOnDamage());
        }
    }

    private IEnumerator BlinkOnDamage()
    {
        isBlinkingFromDamage = true;

        for (int i = 0; i < damageBlinkCount; i++)
        {
            spriteRenderer.enabled = false;
            yield return new WaitForSeconds(damageBlinkDuration);
            spriteRenderer.enabled = true;
            yield return new WaitForSeconds(damageBlinkDuration);
        }

        isBlinkingFromDamage = false;
    }

    public void Heal(int amount)
    {
        currentHealth += amount;
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
    }

    private IEnumerator BlinkBeforeDeath()
    {
        isDying = true;

        // Parar movimento se tiver script
        // EnemyMovement movement = GetComponent<EnemyMovement>();
        if (movement != null) movement.enabled = false;

        for (int i = 0; i < blinkCount; i++)
        {
            spriteRenderer.enabled = false;
            yield return new WaitForSeconds(blinkDuration);
            spriteRenderer.enabled = true;
            yield return new WaitForSeconds(blinkDuration);
        }

        Die(); // Chama a função padrão após piscar
    }

    public void Die()
    {
        Destroy(gameObject);
    }

    public int GetCurrentHealth()
    {
        return currentHealth;
    }
}
