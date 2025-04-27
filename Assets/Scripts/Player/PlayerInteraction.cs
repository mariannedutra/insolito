using UnityEngine;

// Opcional: se você quiser separar as interfaces/classes de totem em outro namespace
// using MyGame.Interactables;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Interaction Settings")]
    [SerializeField] private float interactionRadius = 1.5f;
    [SerializeField] private LayerMask interactableLayer;

    private PlayerController playerController;

    void Start()
    {
        // Pega referência ao PlayerController no mesmo GameObject.
        playerController = GetComponent<PlayerController>();
        if (playerController == null)
        {
            Debug.LogWarning("PlayerController não encontrado no mesmo GameObject. Verifique se ambos os scripts estão acoplados.");
        }
    }

    void Update()
    {
        // 1) Detecta input de interação explícita (Ex.: tecla “E”).
        if (Input.GetKeyDown(KeyCode.E))
        {
            TryInteractWithClosestObject();
        }

        // 2) Verifica se há algum objeto “auto-interagível” por perto.
        AutoInteract();
    }

    /// <summary>
    /// Tenta interagir com o objeto interagível mais próximo que requer interação explícita.
    /// </summary>
    private void TryInteractWithClosestObject()
    {
        // Pega todos os objetos no raio definido que estão na layer de “interactables”.
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, interactionRadius, interactableLayer);

        float closestDistance = Mathf.Infinity;
        IInteractable closestInteractable = null;

        // Percorre todos os colliders achados e filtra para aqueles que requerem interação explícita.
        foreach (Collider2D col in colliders)
        {
            IInteractable interactable = col.GetComponent<IInteractable>();
            if (interactable != null && interactable.RequiresExplicitInteraction)
            {
                float distance = Vector2.Distance(transform.position, col.transform.position);
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestInteractable = interactable;
                }
            }
        }

        // Se encontrou algo, chama o método Interact
        if (closestInteractable != null)
        {
            closestInteractable.Interact(playerController);
        }
    }

    /// <summary>
    /// Interage automaticamente com todos os objetos próximos que NÃO requerem interação explícita.
    /// </summary>
    private void AutoInteract()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, interactionRadius, interactableLayer);

        foreach (Collider2D col in colliders)
        {
            IInteractable interactable = col.GetComponent<IInteractable>();
            if (interactable != null && !interactable.RequiresExplicitInteraction)
            {
                // Objeto não requer interação explícita, então interage de forma automática.
                interactable.Interact(playerController);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        // Desenha um círculo no SceneView para visualizar o raio de interação.
        Gizmos.DrawWireSphere(transform.position, interactionRadius);
    }
}
