using System.Collections;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    private enum State { Patrol, Chase, Attack }

    public enum MovePattern { Horizontal, Vertical, CircularClockwise, CircularCounterClockwise, Stationary }

    [Header("State Machine")]
    [SerializeField] private State currentState = State.Patrol;

    [Header("AI Settings")]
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
    [SerializeField] private float attackAnimationDuration = 0.6f; // Duração da animação de ataque

    [Header("Wall Detection")]
    [SerializeField] private Transform wallCheck;
    [SerializeField] private float wallCheckDistance = 0.5f;
    [SerializeField] private LayerMask wallLayer;

    // Componentes e variáveis de controlo
    private Transform player;
    private SpriteRenderer spriteRenderer;
    private EnemyCombat combatController;
    private Animator animator;

    // Variáveis de movimento e combate
    private Vector3 patrolStartPosition;
    private int patrolDirection = 1;
    private Vector2 patrolMoveDirection;
    private float lastAttackTime = -Mathf.Infinity;

    void Start()
    {
        // --- Obtém componentes ---
        spriteRenderer = GetComponent<SpriteRenderer>();
        combatController = GetComponent<EnemyCombat>();
        animator = GetComponent<Animator>();
        player = GameObject.FindGameObjectWithTag("Player").transform;

        // --- Configuração inicial da patrulha ---
        patrolStartPosition = transform.position;
        InitializePatrolDirection();
    }

    void Update()
    {
        if (player == null) return;

        // A máquina de estados agora gere os 3 comportamentos.
        switch (currentState)
        {
            case State.Patrol:
                HandlePatrolState();
                break;
            case State.Chase:
                HandleChaseState();
                break;
            case State.Attack:
                // Enquanto ataca, o inimigo não faz nada aqui. A corrotina está no controlo.
                break;
        }
    }

    private void HandlePatrolState()
    {
        // Se detetar o jogador, começa a perseguir.
        if (Vector2.Distance(transform.position, player.position) <= detectionRadius)
        {
            currentState = State.Chase;
            return;
        }

        // Lógica de movimento da patrulha...
        if (movePattern == MovePattern.Stationary)
        {
            animator.SetFloat("speed", 0);
            return;
        }
        
        animator.SetFloat("speed", patrolSpeed);
        transform.Translate(patrolMoveDirection * patrolDirection * patrolSpeed * Time.deltaTime);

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
        // Se o jogador fugir, volta a patrulhar.
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);
        if (distanceToPlayer > chaseRadius)
        {
            currentState = State.Patrol;
            return;
        }

        // Verifica se pode atacar.
        bool isCooldownReady = Time.time >= lastAttackTime + attackCooldown;
        if (distanceToPlayer <= attackRange && isCooldownReady)
        {
            // Se pode atacar, muda para o estado de ataque e inicia a corrotina.
            currentState = State.Attack;
            StartCoroutine(AttackCoroutine());
        }
        else
        {
            // Se não, continua a perseguir.
            animator.SetFloat("speed", chaseSpeed);
            transform.position = Vector2.MoveTowards(transform.position, player.position, chaseSpeed * Time.deltaTime);
            FlipSprite(player.position.x - transform.position.x);
        }
    }

    // A corrotina gere todo o ciclo de ataque.
    private IEnumerator AttackCoroutine()
    {
        // 1. Para o movimento e atualiza o timer do cooldown.
        animator.SetFloat("speed", 0);
        lastAttackTime = Time.time;

        // 2. Manda o script de combate executar o ataque (animação e dano).
        combatController.ExecuteAttack(player);
        
        // 3. Espera a duração da animação. O inimigo fica "preso" no estado Attack.
        yield return new WaitForSeconds(attackAnimationDuration);

        // 4. Depois de esperar, reavalia a situação para decidir o próximo estado.
        if (Vector2.Distance(transform.position, player.position) > chaseRadius)
        {
            // Se o jogador fugiu, volta a patrulhar.
            currentState = State.Patrol;
        }
        else
        {
            // Se o jogador ainda está perto, volta a persegui-lo.
            currentState = State.Chase;
        }
    }
    
    // --- Funções Auxiliares (sem alterações) ---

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