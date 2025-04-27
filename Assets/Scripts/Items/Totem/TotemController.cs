using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Collider2D))]
public class TotemController : MonoBehaviour, IInteractable
{
    public enum TotemType { True, False }

    [Header("Configuration")]
    [SerializeField] private TotemType totemType;
    [SerializeField] private TotemData totemData;

    [Header("Interaction")]
    [Tooltip("Se TRUE, o jogador precisa apertar a tecla de interação (Ex.: E). Se FALSE, coleta ao encostar.")]
    [SerializeField] private bool requiresExplicitInteraction = false;

    private SpriteRenderer spriteRenderer;
    private Collider2D interactionCollider;
    private bool isCollected;

    // Implementação da interface IInteractable
    public bool RequiresExplicitInteraction => requiresExplicitInteraction;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        interactionCollider = GetComponent<Collider2D>();
        ValidateCollider();
        ConfigureTotem();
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

    private void ConfigureTotem()
    {
        if (totemData == null)
        {
            Debug.LogError($"Missing TotemData in {gameObject.name}!", this);
            return;
        }
        
        UpdateSprite();
        gameObject.name = $"{totemType} Totem - {totemData.Name}";
    }

    // Se NÃO for necessária interação explícita, podemos manter o OnTriggerEnter2D
    // para auto-coletar quando o Player encostar.
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (!RequiresExplicitInteraction)
        {
            var playerController = other.GetComponent<PlayerController>();
            Interact(playerController); 
        }
    }

    // Método da interface IInteractable, chamado tanto automaticamente (OnTriggerEnter2D)
    // quanto explicitamente (pela PlayerInteraction) caso RequiresExplicitInteraction = true
    public void Interact(PlayerController player)
    {
        CollectTotem();
    }

    private void CollectTotem()
    {
        if (isCollected) return;

        isCollected = true;
        interactionCollider.enabled = false;

        // Dispara o evento quando coletado
        var eventData = new Dictionary<string, object>()
        {
            {"nomeTotem", totemData.Name},
            {"valorVerdade", totemType == TotemType.True},
            {"totemData", totemData}    // ScriptableObject completo
        };

        EventManager.TriggerEvent("TotemCapturado", eventData);
        Destroy(gameObject);
    }

    private void UpdateSprite()
    {
        spriteRenderer.sprite = (totemType == TotemType.False) 
            ? totemData.FalseSprite 
            : totemData.TrueSprite;
    }
}
