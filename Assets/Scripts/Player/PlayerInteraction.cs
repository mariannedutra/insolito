using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Interaction Settings")]
    [SerializeField] private float interactionRadius = 1.5f;
    [SerializeField] private LayerMask interactableLayer;

    [Header("Mobile UI")]
    [SerializeField] private bool showFloatingInteractionButton = true;

    private PlayerController playerController;
    private IInteractable closestExplicitInteractable;
    private Transform closestExplicitInteractableTransform;

    public bool HasExplicitInteractableInRange => closestExplicitInteractable != null;
    public Transform CurrentExplicitInteractableTransform => closestExplicitInteractableTransform;
    public bool ShowFloatingInteractionButton => showFloatingInteractionButton;

    void Start()
    {
        playerController = GetComponent<PlayerController>();
        if (playerController == null)
        {
            Debug.LogWarning("PlayerController nao encontrado no mesmo GameObject. Verifique se ambos os scripts estao acoplados.");
        }
    }

    void Update()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, interactionRadius, interactableLayer);
        UpdateClosestExplicitInteractable(colliders);

        if (Input.GetKeyDown(KeyCode.E))
        {
            TryInteractWithClosestObject();
        }

        AutoInteract(colliders);
    }

    public void TryInteractWithClosestObject()
    {
        if (closestExplicitInteractable != null)
        {
            closestExplicitInteractable.Interact(playerController);
        }
    }

    private void AutoInteract(Collider2D[] colliders)
    {
        foreach (Collider2D col in colliders)
        {
            IInteractable interactable = GetInteractable(col);
            if (interactable != null && !interactable.RequiresExplicitInteraction)
            {
                interactable.Interact(playerController);
            }
        }
    }

    private void UpdateClosestExplicitInteractable(Collider2D[] colliders)
    {
        float closestDistance = Mathf.Infinity;
        closestExplicitInteractable = null;
        closestExplicitInteractableTransform = null;

        foreach (Collider2D col in colliders)
        {
            IInteractable interactable = GetInteractable(col);
            if (interactable == null || !interactable.RequiresExplicitInteraction)
            {
                continue;
            }

            float distance = Vector2.Distance(transform.position, col.transform.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestExplicitInteractable = interactable;
                closestExplicitInteractableTransform = col.transform;
            }
        }
    }

    private static IInteractable GetInteractable(Collider2D col)
    {
        if (col == null)
        {
            return null;
        }

        IInteractable interactable = col.GetComponent<IInteractable>();
        if (interactable != null)
        {
            return interactable;
        }

        return col.GetComponentInParent<IInteractable>();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(transform.position, interactionRadius);
    }
}
