using UnityEngine;

// OBJETIVO: Este script é o "cérebro" do inimigo.
// Controla os estados (Patrulha, Perseguição), a movimentação e as animações de movimento.
// Também decide QUANDO o inimigo deve atacar.
public class EnemyMovement : MonoBehaviour
{
    public enum MovePattern { Horizontal, Vertical, CircularClockwise, CircularCounterClockwise, Stationary }
    private enum State { Patrol, Chase }

    [Header("AI Settings")]
    [SerializeField] private State currentState = State.Patrol;
    [SerializeField] private float detectionRadius = 5f;
    [SerializeField] private float chaseRadius = 8f; 

    [Header("Patrol Settings")]
    [SerializeField] private MovePattern movePattern = MovePattern.Horizontal;
    [SerializeField] private float patrolSpeed = 1.5f;
    [SerializeField] public float patrolDistance = 3f;

    [Header("Chase Settings")]
    [SerializeField] private float chaseSpeed = 3f;

    [Header("Combat Settings")]
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private float attackCooldown = 2f;

    [Header("Wall Detection")]
    [SerializeField] private Transform wallCheck;
    [SerializeField] private float wallCheckDistance = 0.5f;
    [SerializeField] private LayerMask wallLayer;

    // Componentes e variáveis de controlo
    private Transform player;
    private SpriteRenderer spriteRenderer;
    private EnemyCombat combatController; // Referência para o script de combate
    private Animator animator;            // Referência para o Animator

    // Variáveis de movimento e combate
    private Vector3 patrolStartPosition;
    private int patrolDirection = 1;
    private Vector2 patrolMoveDirection;
    private float lastAttackTime = -Mathf.Infinity; // Inicia o cooldown como "pronto"

    void Start()
    {
        // --- Obtém componentes ---
        spriteRenderer = GetComponent<SpriteRenderer>();
        combatController = GetComponent<EnemyCombat>();
        animator = GetComponent<Animator>(); // Obtém o Animator diretamente
        player = GameObject.FindGameObjectWithTag("Player").transform;

        // --- Configuração inicial da patrulha ---
        patrolStartPosition = transform.position;
        InitializePatrolDirection();
    }

    void Update()
    {
        if (player == null) return;

        switch (currentState)
        {
            case State.Patrol:
                HandlePatrolState();
                break;
            case State.Chase:
                HandleChaseState();
                break;
        }
    }

    private void HandlePatrolState()
    {
        // Verifica se o jogador está perto para iniciar a perseguição
        if (Vector2.Distance(transform.position, player.position) <= detectionRadius)
        {
            currentState = State.Chase;
            return;
        }

        if (movePattern == MovePattern.Stationary)
        {
            animator.SetFloat("speed", 0); // Animação de Idle
            return;
        }
        
        // --- Lógica de Movimento da Patrulha ---
        animator.SetFloat("speed", patrolSpeed); // Ativa a animação de caminhada
        transform.Translate(patrolMoveDirection * patrolDirection * patrolSpeed * Time.deltaTime);
        
        // Inverte a direção se necessário (lógica de patrulha original)
        RaycastHit2D wallHit = Physics2D.Raycast(wallCheck.position, patrolMoveDirection * patrolDirection, wallCheckDistance, wallLayer);
        if (wallHit.collider != null || Vector3.Distance(transform.position, patrolStartPosition) >= patrolDistance)
        {
            InvertPatrolDirection();
            patrolStartPosition = transform.position;
        }

        FlipSprite(patrolMoveDirection.x * patrolDirection);
    }

    private void HandleChaseState()
    {
        // Se o jogador fugir, volta a patrulhar
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);
        if (distanceToPlayer > chaseRadius)
        {
            currentState = State.Patrol;
            patrolStartPosition = transform.position;
            return;
        }

        FlipSprite(player.position.x - transform.position.x);

        // Se estiver no alcance de ataque, ATACA
        if (distanceToPlayer <= attackRange)
        {
            animator.SetFloat("speed", 0); // Para de andar para atacar
            
            // Verifica se o cooldown do ataque já passou
            if (Time.time >= lastAttackTime + attackCooldown)
            {
                lastAttackTime = Time.time; // Reinicia o timer do cooldown
                combatController.ExecuteAttack(); // MANDA o EnemyCombat atacar
            }
        }
        // Se não, PERSEGUE o jogador
        else
        {
            animator.SetFloat("speed", chaseSpeed); // Ativa a animação de perseguição
            transform.position = Vector2.MoveTowards(transform.position, player.position, chaseSpeed * Time.deltaTime);
        }
    }

    private void InvertPatrolDirection()
    {
        switch (movePattern)
        {
            case MovePattern.Horizontal:
            case MovePattern.Vertical:
                patrolDirection *= -1;
                break;
            case MovePattern.CircularClockwise:
                patrolMoveDirection = new Vector2(patrolMoveDirection.y, -patrolMoveDirection.x);
                break;
            case MovePattern.CircularCounterClockwise:
                patrolMoveDirection = new Vector2(-patrolMoveDirection.y, patrolMoveDirection.x);
                break;
        }
    }

    private void InitializePatrolDirection()
    {
        if (movePattern == MovePattern.Vertical) patrolMoveDirection = Vector2.up;
        else patrolMoveDirection = Vector2.right;
    }

    private void FlipSprite(float direction)
    {
        if (direction > 0.01f) spriteRenderer.flipX = false;
        else if (direction < -0.01f) spriteRenderer.flipX = true;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, chaseRadius);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}