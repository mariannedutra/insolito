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

    // Propriedade pública para outros scripts consultarem
    public bool IsAttacking => isAttacking;

    void Update()
    {
        cooldownTimer -= Time.deltaTime;

        if (Input.GetKeyDown(KeyCode.K) && !isAttacking && cooldownTimer <= 0f)
        {
            StartCoroutine(Attack());
            cooldownTimer = attackCooldown;
        }
    }

    private IEnumerator Attack()
    {
        isAttacking = true;

        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayer);

        foreach (Collider2D enemy in hitEnemies)
        {
            Debug.Log("Acertamos em: " + enemy.name);

            // Aplica dano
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
