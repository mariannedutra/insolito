// ItemController.cs
using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Collider2D))]
public class ItemController : MonoBehaviour, IInteractable
{
    [Header("Configuração do Item")]
    [Tooltip("O ScriptableObject que define as propriedades deste item (nome, ícone, tipo, usos, etc.).")]
    [SerializeField] protected ItemData itemData;

    public ItemData ItemData => itemData;

    [Header("Interação")]
    [Tooltip("Se TRUE, o jogador precisa apertar uma tecla de interação (Ex.: E). Se FALSE, coleta ao encostar.")]
    [SerializeField] private bool requiresExplicitInteraction = false;

    protected SpriteRenderer spriteRenderer;
    protected Collider2D interactionCollider;
    private bool isCollected = false;

    public bool RequiresExplicitInteraction => requiresExplicitInteraction;

    protected virtual void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        interactionCollider = GetComponent<Collider2D>();
        ValidateCollider();
    }

    protected virtual void Start()
    {
        ConfigureItemAppearance();
    }

    protected virtual void ValidateCollider()
    {
        if (interactionCollider != null && !interactionCollider.isTrigger)
        {
            Debug.LogWarning($"ItemController: Collider em '{gameObject.name}' deveria ser um Trigger. Ajustando automaticamente.", this);
            interactionCollider.isTrigger = true;
        }
    }

    protected virtual void ConfigureItemAppearance()
    {
        if (itemData == null)
        {
            Debug.LogError($"ItemController: ItemData não atribuído em '{gameObject.name}'! O item não será configurado.", this);
            gameObject.name = "Item_Sem_Data";
            if (spriteRenderer != null) spriteRenderer.enabled = false;
            return;
        }

        if (spriteRenderer != null && itemData.Icon != null)
        {
            spriteRenderer.sprite = itemData.Icon;
        }
        else if (spriteRenderer != null)
        {
            Debug.LogWarning($"ItemController: SpriteRenderer presente em '{gameObject.name}', mas ItemData.Icon é nulo.", this);
        }
        gameObject.name = $"Item_{itemData.Type}_{itemData.Name}";
    }

    protected virtual void OnTriggerEnter2D(Collider2D other)
    {
        if (isCollected || !other.CompareTag("Player") || RequiresExplicitInteraction)
        {
            return;
        }
        PlayerController player = other.GetComponent<PlayerController>();
        if (player != null)
        {
            Interact(player);
        }
    }

    public virtual void Interact(PlayerController player)
    {
        if (isCollected && PlayerInventory.Instance.HasItemEntry(itemData)) 
        {
             if(itemData is TotemData td) {
                if (PlayerInventory.Instance.HasTotemEntry(td, GetTotemStateFromWorld())) return;
             } else {
                if (PlayerInventory.Instance.HasItemEntry(itemData)) return;
             }
        }

        isCollected = true; // Tentativa de coleta em progresso

        if (itemData == null)
        {
            Debug.LogError($"ItemController: Tentativa de interagir com '{gameObject.name}' sem ItemData atribuído!", this);
            isCollected = false; // Reverte, permite nova tentativa
            return;
        }
        CollectItem(player);
    }

    protected virtual void CollectItem(PlayerController player)
    {
        if (PlayerInventory.Instance == null)
        {
            Debug.LogError("ItemController: PlayerInventory.Instance é nulo. Não é possível adicionar item.", this);
            isCollected = false; // Permite nova tentativa de interação
            return;
        }

        bool addedToInventory = false;

        // Lógica para adicionar ao inventário com base no tipo de item
        if (itemData is TotemData totemDataInstance)
        {
            bool totemStateInWorld = GetTotemStateFromWorld();
            addedToInventory = PlayerInventory.Instance.AddTotemEntry(totemDataInstance, totemStateInWorld);
        }
        else // Para outros tipos de ItemData (KeyData, etc.)
        {
            addedToInventory = PlayerInventory.Instance.AddItemEntry(itemData);
        }

        if (addedToInventory)
        {
            Debug.Log($"ItemController: '{itemData.Name}' coletado e ADICIONADO ao inventário pelo ItemController.");

            if (interactionCollider != null) interactionCollider.enabled = false; // Desabilita permanentemente após sucesso
            if (spriteRenderer != null) spriteRenderer.enabled = false;

            // Disparar um evento genérico "ItemColetado" para notificar outros sistemas (ex: UI, quests, IA)
            var eventData = new Dictionary<string, object>()
            {
                { "itemData", itemData },
                { "collectedBy", player.gameObject }
            };
            if (itemData is TotemData)
            {
                eventData.Add("totemState", GetTotemStateFromWorld());
            }

            if (EventManager.Instance != null)
            {
                EventManager.TriggerEvent("ItemColetado", eventData);
            }
            else
            {
                Debug.LogWarning("ItemController: EventManager.Instance é nulo. Evento 'ItemColetado' não foi disparado.", this);
            }

            Destroy(gameObject, 0.1f); // Destrói o GameObject do item no mundo
        }
        else
        {
            Debug.LogWarning($"ItemController: Falha ao adicionar '{itemData.Name}' ao inventário. O item permanece no mundo.");
            isCollected = false;
        }
    }

    protected virtual bool GetTotemStateFromWorld()
    {
        if (itemData is TotemData)
        {
            Debug.LogWarning($"ItemController: GetTotemStateFromWorld() chamado para '{itemData.Name}', mas não foi sobrescrito por uma classe filha de Totem. Retornando 'false' por padrão.", this);
        }
        return false;
    }
}