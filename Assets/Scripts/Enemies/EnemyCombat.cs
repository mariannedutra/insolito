using UnityEngine;
using System.Collections;

public class EnemyCombat : MonoBehaviour
{
    [Header("Damage Settings")]
    [SerializeField] private int collisionDamageAmount = 10;
    [SerializeField] private int hitDamageAmount = 20;
    [SerializeField] private float attackCooldown = 3f;

    private float lastAttackTime = -Mathf.Infinity;
    private bool isAttacking = false;
    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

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
                    StartCoroutine(PerformAttack(player));
                }
            }
        }
    }

    private IEnumerator PerformAttack(PlayerHealth player)
    {
        isAttacking = true;
        lastAttackTime = Time.time;

        animator.SetTrigger("Attack");

        // Apply damage
        player.TakeDamage(hitDamageAmount);

        // Wait for the attack animation to finish
        yield return new WaitForSeconds(animator.GetCurrentAnimatorStateInfo(0).length);

        animator.ResetTrigger("Attack");

        isAttacking = false;
    }
}
