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


    protected bool isActive = false;
    protected virtual void Start()
    {
        if (DynamicStructureManager.Instance != null)
        {
            DynamicStructureManager.Instance.RegisterStructure(this);
        }
        ConfigureStructure();
    }

    private void ConfigureStructure()
    {
        if (structureData == null)
        {
            Debug.LogError($"Missing DynamicStructureData in {gameObject.name}!", this);
            return;
        }
        
        // UpdateSprite();
        gameObject.name = $"Estrutura {structureData.StructureType} - {structureData.Name}";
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
