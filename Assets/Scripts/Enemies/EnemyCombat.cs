using System.Collections;
using UnityEngine;

public class EnemyCombat : MonoBehaviour
{
    [Header("Damage Settings")]
    [SerializeField] private int collisionDamageAmount = 10; // Dano ao encostar
    [SerializeField] private int hitDamageAmount = 20;     // Dano do ataque animado

    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    // Causa dano contínuo se o jogador ficar em contato com o inimigo.
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerHealth player = collision.gameObject.GetComponent<PlayerHealth>();
            if (player != null)
            {
                player.TakeDamage(collisionDamageAmount);
            }
        }
    }

    // Esta é a função pública que o EnemyMovement irá chamar.
    // Função pública que o EnemyMovement irá chamar, agora passando o alvo.
    public void ExecuteAttack(Transform playerTarget)
    {
        // 1. Toca a animação de ataque
        animator.SetTrigger("attacking");

        // 2. Tenta encontrar o componente de vida no alvo
        if (playerTarget != null)
        {
            PlayerHealth playerHealth = playerTarget.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                // 3. Aplica o dano do ataque animado
                playerHealth.TakeDamage(hitDamageAmount);
                Debug.Log("Inimigo atacou e causou " + hitDamageAmount + " de dano!");
            }
        }
    }
}