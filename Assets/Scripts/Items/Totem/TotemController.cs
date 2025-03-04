using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Collider2D))]
public class TotemController : MonoBehaviour
{
    [SerializeField] private TotemData totemData;
    [SerializeField] private Sprite trueTotemSprite;
    [SerializeField] private Sprite falseTotemSprite;

    private SpriteRenderer _sr;
    private bool _isCollected;

    private void Awake()
    {
        _sr = GetComponent<SpriteRenderer>();
        ConfigureTotem();
        AddPickupComponent();
    }

    private void ConfigureTotem()
    {
        _sr.sprite = totemData.type == TotemType.False 
            ? falseTotemSprite 
            : trueTotemSprite;
    }

    private void AddPickupComponent()
    {
        var pickup = gameObject.AddComponent<TotemPickup>();
        pickup.Initialize(this);
    }

    // Chamado quando o jogador coleta o totem
    public void OnPickup()
    {
        if (_isCollected) return;
        
        _isCollected = true;
        // InventoryManager.Instance.AddItem(totemData);
        Debug.Log($"Totem {totemData.totemName} {totemData.type} coletado!");
        Destroy(gameObject);
    }
}