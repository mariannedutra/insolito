using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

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

    private void Update()
    {
        Vector2 keyboardDirection = new Vector2(
            Input.GetAxisRaw("Horizontal"),
            Input.GetAxisRaw("Vertical"));

        moveDirection = Vector2.ClampMagnitude(keyboardDirection + TouchGameplayInput.Movement, 1f);
    }

    private void FixedUpdate()
    {
        rigidBody.MovePosition(rigidBody.position + moveDirection * moveSpeed * Time.fixedDeltaTime);
    }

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
    
    public bool isMoving
    {
        get
        {
            // Example logic: Check if the player's velocity is greater than a small threshold
            Rigidbody2D rb = GetComponent<Rigidbody2D>();
            return rb != null && rb.linearVelocity.magnitude > 0.1f;
        }
    }
}
