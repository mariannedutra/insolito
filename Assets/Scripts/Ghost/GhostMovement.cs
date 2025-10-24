using UnityEngine;
using System.Collections;

// Define os possíveis estados de comportamento do nosso personagem.
public enum GhostState
{
    Following, // Estado para seguir o jogador
    Idle,      // Estado para quando está parado
    Wandering  // Estado para quando está se movendo aleatoriamente
}

public class GhostMovement : MonoBehaviour
{
    [Header("Referências")]
    [Tooltip("O GameObject do jogador que este personagem seguirá.")]
    public PlayerController player;
    private Transform playerTransform;

    [Header("Parâmetros de Movimento")]
    [Tooltip("A velocidade de movimento do personagem.")]
    public float moveSpeed = 3f;
    
    [Tooltip("A que distância o fantasma começa a seguir o jogador.")]
    public float followDistance = 5f;
    
    [Tooltip("A que distância o fantasma para de seguir o jogador.")]
    public float stopDistance = 2f;

    [Header("Parâmetros de Vagueação (Wandering)")]
    [Tooltip("O raio em que o personagem irá vaguear ao redor do jogador.")]
    public float wanderRadius = 3f;
    
    [Tooltip("Tempo que o jogador precisa ficar parado para o fantasma começar a vaguear.")]
    public float timeToStartWandering = 2f;
    
    [Tooltip("Tempo entre cada movimento de vagueação.")]
    public float wanderInterval = 3f;

    // Variáveis internas do script
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Vector2 targetPosition;
    private GhostState currentState;
    private float timePlayerIsIdle = 0f;
    private Coroutine wanderCoroutine;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        if (player == null)
        {
            if (PlayerController.Instance != null)
            {
                player = PlayerController.Instance;
            }
            else
            {
#if UNITY_2023_1_OR_NEWER
                player = FindFirstObjectByType<PlayerController>();
#else
                player = FindObjectOfType<PlayerController>();
#endif
            }

            if (player == null)
            {
                Debug.LogError("Referência do Player não foi definida no script GhostMovement!");
                enabled = false;
                return;
            }
        }
        
        playerTransform = player.transform;
        currentState = GhostState.Idle;
        targetPosition = transform.position; // Começa com o alvo na própria posição
    }

    void Update()
    {
        bool playerIsMoving = player != null && player.direction.sqrMagnitude > 0.01f;

        if (playerIsMoving)
        {
            timePlayerIsIdle = 0f;
            StopWandering(); // Se o jogador se move, o fantasma para de vaguear
            currentState = GhostState.Following;
        }
        else // Se o jogador está parado
        {
            // Se o fantasma estava seguindo, ele agora deve ficar parado até decidir vaguear.
            if (currentState == GhostState.Following)
            {
                currentState = GhostState.Idle;
            }

            timePlayerIsIdle += Time.deltaTime;

            if (timePlayerIsIdle >= timeToStartWandering && currentState != GhostState.Wandering)
            {
                currentState = GhostState.Wandering;
                wanderCoroutine = StartCoroutine(WanderRoutine());
            }
        }
        
        // A lógica principal de definir o alvo fica aqui
        if (currentState == GhostState.Following)
        {
            targetPosition = playerTransform.position;
        }
        // Quando está Idle, o targetPosition não muda.
        // Quando está Wandering, o targetPosition é definido pela corrotina.
    }
    
    void FixedUpdate()
    {
        if (currentState == GhostState.Idle)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        float currentStopDistance = (currentState == GhostState.Following) ? stopDistance : 0.1f;
        
        float distanceToTarget = Vector2.Distance(transform.position, targetPosition);

        if (distanceToTarget > currentStopDistance)
        {
            Vector2 direction = (targetPosition - (Vector2)transform.position).normalized;
            rb.MovePosition(rb.position + direction * moveSpeed * Time.fixedDeltaTime);

            if (direction.x > 0.01f)
            {
                spriteRenderer.flipX = false;
            }
            else if (direction.x < -0.01f)
            {
                spriteRenderer.flipX = true;
            }
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }
    }
    
    private IEnumerator WanderRoutine()
    {
        while (currentState == GhostState.Wandering)
        {
            Vector2 randomPoint = (Vector2)playerTransform.position + Random.insideUnitCircle * wanderRadius;
            targetPosition = randomPoint;
            
            yield return new WaitForSeconds(wanderInterval);
        }
    }
    
    private void StopWandering()
    {
        if (wanderCoroutine != null)
        {
            StopCoroutine(wanderCoroutine);
            wanderCoroutine = null;
        }
        // Se ele estava vagueando, ao parar, seu estado volta para Idle.
        if(currentState == GhostState.Wandering)
        {
            currentState = GhostState.Idle;
        }
    }
}
