using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Collider2D))]
public class TotemController : MonoBehaviour
{
    private enum TotemType { True, False }

    [SerializeField] private TotemType totemType;
    [SerializeField] private TotemData totemData;
    private SpriteRenderer spriteRenderer;
    private bool isCollected;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        ConfigureTotem();
        AddPickupComponent();
    }

    private void ConfigureTotem()
    {
        if (totemData == null)
        {
            Debug.LogError("TotemData não foi atribuído no Inspector!", this);
            return;
        }
        UpdateSprite();
    }

    private void AddPickupComponent()
    {
        var pickup = gameObject.AddComponent<TotemPickup>();
        pickup.Initialize(this);
    }

    private void UpdateSprite()
    {
        spriteRenderer.sprite = totemType == TotemType.False 
            ? totemData.falseTotemSprite 
            : totemData.trueTotemSprite;
    }

    public void OnPickup()
    {
        if (isCollected) return;

        isCollected = true;
        // InventoryManager.Instance.AddItem(totemData);
        Debug.Log($"Totem {totemData.totemName} {totemType} coletado!");
        Destroy(gameObject);
    }
}