using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Collider2D))]


public abstract class DynamicStructure : MonoBehaviour, IInteractable
{

    [Header("Configuration")]
    [SerializeField] private DynamicStructuresData structureData; 

    [Header("Interaction")]
    [Tooltip("Se TRUE, o jogador precisa apertar a tecla de interação (Ex.: E). Se FALSE, coleta ao encostar.")]
    [SerializeField] private bool requiresExplicitInteraction = false;
    public bool RequiresExplicitInteraction => requiresExplicitInteraction;

    private SpriteRenderer spriteRenderer;
    private Collider2D interactionCollider;
    protected bool isActive = false;
    protected virtual void Start()
    {
        if (DynamicStructureManager.Instance != null)
        {
            DynamicStructureManager.Instance.RegisterStructure(this);
        }
    }

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        interactionCollider = GetComponent<Collider2D>();
        ConfigureStructure();
        ValidateCollider();
    }

    private void ConfigureStructure()
    {
        if (structureData == null)
        {
            Debug.LogError($"Missing DynamicStructureData in {gameObject.name}!", this);
            return;
        }
        
        UpdateSprite();
        gameObject.name = $"Estrutura {structureData.StructureType} - {structureData.Name}";
    }
    
    private void ValidateCollider()
    {
        // Garante que o Collider seja trigger, para evitar problemas de colisão.
        if (!interactionCollider.isTrigger)
        {
            Debug.LogWarning($"Collider in {gameObject.name} should be set as trigger! Fixing...", this);
            interactionCollider.isTrigger = true;
        }
    }

    private void UpdateSprite()
    {
        spriteRenderer.sprite = isActive 
            ? structureData.OnStructureSprite
            : structureData.OffStructureSprite; 
    }
    public abstract void Interact(PlayerController player);

    public virtual void Activate()
    {
        if (isActive) return;
        
        isActive = true;

        var eventData = new Dictionary<string, object>()
        {
            { "structureType", structureData.StructureType },
            { "structureName", structureData.Name },
            { "structureDescription", structureData.Description }
        };

        EventManager.TriggerEvent("DynamicStructureActivated", eventData);
        Debug.Log($"{gameObject.name} foi ativado.");
        UpdateSprite();
    }
    public virtual void Deactivate()
    {
        if (!isActive) return;
        isActive = false;

        var eventData = new Dictionary<string, object>()
        {
            { "structureType", structureData.StructureType },
            { "structureName", structureData.Name },
            { "structureDescription", structureData.Description }
        };
        EventManager.TriggerEvent("DynamicStructureDeactivated", eventData);
        Debug.Log($"{gameObject.name} foi desativado.");
        UpdateSprite();
    }
    public bool IsActive()
    {
        return isActive;
    }
}
