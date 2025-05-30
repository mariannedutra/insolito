using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;
using System.Linq;

public class PlayerController : Singleton<PlayerController>
{
    [SerializeField] private float moveSpeed = 2f;

    private Rigidbody2D rigidBody;
    private Vector2 moveDirection;

    public Vector2 direction
    {
        get { return moveDirection; }
        set { moveDirection = value; }
    }

    protected override void Awake()
    {
        base.Awake();
    }

    private void Start()
    {
        rigidBody = GetComponent<Rigidbody2D>();
        PlayerInventory.Instance?.AddTestItems();
    }

    // private void OnEnable()
    // {
    //     // Debug.Log("PlayerController OnEnable called.", this);

    //     if (EventManager.Instance != null)
    //     {
    //         EventManager.StartListening("ItemColetado", OnItemColetado);
    //     }
    //     else
    //     {
    //         Debug.LogError("EventManager Instance is null in OnEnable.", this);
    //     }
    // }

    // private void OnDisable()
    // {
    //     EventManager.StopListening("ItemColetado", OnItemColetado);
    // }

    private void Update()
    {
        moveDirection.x = Input.GetAxisRaw("Horizontal");
        moveDirection.y = Input.GetAxisRaw("Vertical");
    }

    private void FixedUpdate()
    {
        rigidBody.MovePosition(rigidBody.position + moveDirection * moveSpeed * Time.fixedDeltaTime);
    }

    // private void OnItemColetado(Dictionary<string, object> eventData)
    // {
    //     if (!eventData.TryGetValue("itemData", out object itemDataObject) || !(itemDataObject is ItemData collectedItemData))
    //     {
    //         Debug.LogError("[PlayerController] OnItemColetado: 'itemData' ausente ou inválido nos dados do evento.", this);
    //         return;
    //     }

    //     string logMessage = $"[PlayerController] Evento 'ItemColetado' recebido para o item: '{collectedItemData.Name}'.";

    //     if (collectedItemData is TotemData && eventData.TryGetValue("totemState", out object totemStateObject) && totemStateObject is bool totemStateValue)
    //     {
    //         logMessage += $" (Totem, Estado: {totemStateValue})";
    //     }

    //     Debug.Log(logMessage + " O ItemController tratou a adição ao inventário.");

    // }
        
    public PlayerState GetCurrentPlayerState()
    {
        string currentLocation = SceneManager.GetActiveScene().name; 
        Position currentPosition = new Position(transform.position.x, transform.position.y);
        
        string[] currentInventory = new string[0]; // Default to empty
        {
            IReadOnlyList<InventoryEntry> entries = PlayerInventory.Instance.GetAllEntries();
            if (entries != null && entries.Count > 0) // Verifica se entries não é nulo e tem itens
            {
                currentInventory = entries.Select(entry =>
                {
                    string itemName = entry.itemDefinition.Name;
                    if (entry.itemDefinition.Type == ItemType.Totem && entry.totem_IsTrue.HasValue)
                    {
                        // Adiciona o status (Verdadeiro/Falso) ao nome do item se for um Totem
                        itemName += $" ({(entry.totem_IsTrue.Value ? "Verdadeiro" : "Falso")})";
                    }
                    return itemName;
                }).ToArray();
            }
        }

        return new PlayerState(currentLocation, currentPosition, currentInventory);
    }
}