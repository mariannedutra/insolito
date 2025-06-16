using System.Collections;
using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    [Header("Combat Settings")]
    [SerializeField] private float attackRange = 3f;
    [SerializeField] private int attackDamage = 20;
    [SerializeField] private float attackCooldown = 2f;

    [Header("References")]
    [SerializeField] private Transform attackPoint;
    [SerializeField] private LayerMask enemyLayer;

    private bool isAttacking = false;
    public float attackAnimationDuration = 0.5f;
    private float cooldownTimer = 0f;
    void Update()
    {
        cooldownTimer -= Time.deltaTime;

        if (Input.GetKeyDown(KeyCode.K) && !isAttacking && cooldownTimer <= 0f)
        {
            // Inicia o ataque
            StartCoroutine(Attack());
            cooldownTimer = attackCooldown;
        }
    }

    // public void Attack()
    // {
    //     isAttacking = true;
    //     // Detectar inimigos próximos
    //     Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayer);

    //     foreach (Collider2D enemy in hitEnemies)
    //     {
    //         EnemyHealth enemyHealth = enemy.GetComponent<EnemyHealth>();
    //         if (enemyHealth != null)
    //         {
    //             enemyHealth.TakeDamage(attackDamage);
    //             Debug.Log($"Dano causado: {attackDamage} ao inimigo: {enemy.name}");
    //         }
    //     }
    //     yield return new WaitForSeconds(attackAnimationDuration);

    //     // --- FIM DO ATAQUE ---

    //     // 5. Liberta o bloqueio para que se possa atacar novamente
    //     isAttacking = false;
    // }

    private IEnumerator Attack()
    {

        isAttacking = true;

        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayer);
        
        foreach (Collider2D enemy in hitEnemies)
        {
            Debug.Log("Acertamos em: " + enemy.name);

            EnemyHealth enemyHealth = enemy.GetComponent<EnemyHealth>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(attackDamage);
            }
        }
        yield return new WaitForSeconds(attackAnimationDuration);

        isAttacking = false;
    }

    void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}
