using System.Collections;
using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    [Header("Combat Settings")]
    [SerializeField] private float attackRange = 3f;
    [SerializeField] private int attackDamage = 20;
    [SerializeField] private float attackCooldown = 2f;
    [SerializeField] private float knockbackForce = 8f;
    [SerializeField] private float knockbackDuration = 0.3f;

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

            // Aplica knockback simples e eficaz
            ApplyKnockback(enemy);
        }

        yield return new WaitForSeconds(attackAnimationDuration);
        isAttacking = false;
    }

    private void ApplyKnockback(Collider2D enemy)
    {
        // Calcula direção do knockback
        Vector2 knockbackDirection = (enemy.transform.position - attackPoint.position).normalized;

        // Desabilita movimento do inimigo temporariamente
        EnemyMovement enemyMovement = enemy.GetComponent<EnemyMovement>();
        if (enemyMovement != null)
        {
            enemyMovement.enabled = false;
        }

        // Aplica knockback via Rigidbody2D se disponível
        Rigidbody2D enemyRb = enemy.GetComponent<Rigidbody2D>();
        if (enemyRb != null)
        {
            // Para o inimigo e aplica força
            enemyRb.linearVelocity = Vector2.zero;
            enemyRb.AddForce(knockbackDirection * knockbackForce, ForceMode2D.Impulse);

            // Reabilita movimento após o knockback
            StartCoroutine(ReenableMovement(enemyMovement, knockbackDuration));
        }
        else
        {
            // Fallback para inimigos sem Rigidbody2D
            StartCoroutine(SimpleKnockback(enemy.transform, knockbackDirection, enemyMovement));
        }
    }

    private IEnumerator SimpleKnockback(Transform enemyTransform, Vector2 direction, EnemyMovement movement)
    {
        Vector2 startPos = enemyTransform.position;
        Vector2 targetPos = startPos + direction * (knockbackForce * 0.5f);

        float elapsed = 0f;

        while (elapsed < knockbackDuration)
        {
            if (enemyTransform == null) yield break;

            elapsed += Time.deltaTime;
            float t = elapsed / knockbackDuration;

            // CORREÇÃO: Curva correta para desaceleração
            float curve = t * t; // Era: 1f - (t * t)
            enemyTransform.position = Vector2.Lerp(startPos, targetPos, curve);

            yield return null;
        }

        // Garante que chegue na posição final
        if (enemyTransform != null)
        {
            enemyTransform.position = targetPos;
        }

        // Reabilita movimento
        if (movement != null)
        {
            movement.enabled = true;
        }
    }

    private IEnumerator ReenableMovement(EnemyMovement movement, float delay)
    {
        yield return new WaitForSeconds(delay);

        if (movement != null)
        {
            movement.enabled = true;
        }
    }

    void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}
