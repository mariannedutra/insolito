using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Collider2D))]
public class TotemController : MonoBehaviour
{
    public enum TotemType { True, False }

    [Header("Configuration")]
    [SerializeField] private TotemType totemType;
    [SerializeField] private TotemData totemData;

    private SpriteRenderer spriteRenderer;
    private Collider2D interactionCollider;
    private bool isCollected;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        interactionCollider = GetComponent<Collider2D>();
        ValidateCollider();
        ConfigureTotem();
    }

    private void ValidateCollider()
    {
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
        gameObject.name = $"{totemType} Totem - {totemData.TotemName}";
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        CollectTotem();
    }

    private void CollectTotem()
    {
        if (isCollected) return;

        isCollected = true;
        interactionCollider.enabled = false;

        // Dispara o evento através do EventManager
        Dictionary<string, object> eventData = new Dictionary<string, object>()
        {
            {"nomeTotem", totemData.TotemName},
            {"valorVerdade", totemType == TotemType.True}
        };

        EventManager.TriggerEvent("TotemCapturado", eventData);

        Debug.Log($"Collected {totemType} Totem: {totemData.TotemName}");

        Destroy(gameObject);
    }

    private void UpdateSprite()
    {
        spriteRenderer.sprite = totemType == TotemType.False 
            ? totemData.FalseSprite 
            : totemData.TrueSprite;
    }
}