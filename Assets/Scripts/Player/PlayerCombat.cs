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
    private bool hasLoggedMissingAttackPoint = false;

    private void Awake()
    {
        if (attackPoint == null)
        {
            Transform found = transform.Find("AttackPoint");
            if (found != null)
            {
                attackPoint = found;
            }
            else
            {
                GameObject fallback = new GameObject("AttackPoint");
                fallback.transform.SetParent(transform);
                fallback.transform.localPosition = Vector3.zero;
                attackPoint = fallback.transform;
            }
        }
    }

    private void Update()
    {
        cooldownTimer -= Time.deltaTime;

        if (Input.GetKeyDown(KeyCode.K) && !isAttacking && cooldownTimer <= 0f)
        {
            if (!HasValidAttackPoint())
            {
                return;
            }

            StartCoroutine(Attack());
            cooldownTimer = attackCooldown;
        }
    }

    private IEnumerator Attack()
    {
        if (!HasValidAttackPoint())
        {
            yield break;
        }

        isAttacking = true;
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayer);

        foreach (Collider2D enemy in hitEnemies)
        {
            EnemyHealth enemyHealth = enemy.GetComponent<EnemyHealth>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(attackDamage);
            }
        }

        yield return new WaitForSeconds(attackAnimationDuration);
        isAttacking = false;
    }

    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }

    private bool HasValidAttackPoint()
    {
        if (attackPoint != null)
        {
            return true;
        }

        if (!hasLoggedMissingAttackPoint)
        {
            hasLoggedMissingAttackPoint = true;
            Debug.LogError("PlayerCombat: attackPoint não está atribuído. Ajuste o inspector ou mantenha o filho 'AttackPoint' criado automaticamente.", this);
        }

        return false;
    }
}
