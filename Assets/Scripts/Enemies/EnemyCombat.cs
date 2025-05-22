using UnityEngine;

public class EnemyCombat : MonoBehaviour
{
    [Header("Damage Settings")]
    [SerializeField] private int collisionDamageAmount = 10;
    [SerializeField] private int hitDamageAmount = 20;
    [SerializeField] private float attackCooldown = 3f;

    private float lastAttackTime = -Mathf.Infinity;

    // Dano ao encostar
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerHealth player = collision.GetComponent<PlayerHealth>();

            if (player != null)
            {
                player.TakeDamage(collisionDamageAmount);
            }
        }
    }

    // Ataque do inimigo (chamado manualmente ou por animação)
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (Time.time - lastAttackTime >= attackCooldown)
            {
                PlayerHealth player = collision.GetComponent<PlayerHealth>();

                if (player != null)
                {
                    player.TakeDamage(hitDamageAmount);
                    lastAttackTime = Time.time;
                }
            }
        }
    }
}
