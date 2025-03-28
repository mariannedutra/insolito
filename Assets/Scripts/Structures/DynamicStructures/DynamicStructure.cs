using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Collider2D))]


public abstract class DynamicStructure : MonoBehaviour, IInteractable
{

    [Header("Configuration")]
    [SerializeField] private DynamicStructureData StructureData; 

    [Header("Interaction")]
    [Tooltip("Se TRUE, o jogador precisa apertar a tecla de interação (Ex.: E). Se FALSE, coleta ao encostar.")]
    [SerializeField] private bool requiresExplicitInteraction = false;
    public bool RequiresExplicitInteraction => requiresExplicitInteraction;


    protected bool isActive = false;
    protected virtual void Start()
    {
        if (DynamicStructureManager.Instance != null)
        {
            DynamicStructureManager.Instance.RegisterStructure(this);
        }
    }

    public abstract void Interact(PlayerController player);

    public virtual void Activate()
    {
        if (!isActive)
        {
            isActive = true;
            Debug.Log($"{gameObject.name} foi ativado.");
        }
    }
    public virtual void Deactivate()
    {
        if (isActive)
        {
            isActive = false;
            Debug.Log($"{gameObject.name} foi desativado.");
        }
    }
    public bool IsActive()
    {
        return isActive;
    }
}
