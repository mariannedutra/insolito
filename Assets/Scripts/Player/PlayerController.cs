using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UIElements;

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

    protected override void Awake() {
        base.Awake();
    }

    private void Start()
    {
        rigidBody = GetComponent<Rigidbody2D>();
        PlayerInventory.Instance?.AddTestItems();
    }

    private void OnEnable()
    {
        // Debug.Log("PlayerController OnEnable called.", this);
        
        if (EventManager.Instance != null)
        {
            EventManager.StartListening("ItemColetado", OnItemColetado);
        }
        else
        {
            Debug.LogError("EventManager Instance is null in OnEnable.", this);
        }
    }

    private void OnDisable()
    {
        EventManager.StopListening("ItemColetado", OnItemColetado);
    }

    private void Update()
    {
        moveDirection.x = Input.GetAxisRaw("Horizontal");
        moveDirection.y = Input.GetAxisRaw("Vertical");
    }

    private void FixedUpdate()
    {
        rigidBody.MovePosition(rigidBody.position + moveDirection * moveSpeed * Time.fixedDeltaTime);
    }

    private void OnItemColetado(Dictionary<string, object> eventData)
    {
        if (!eventData.TryGetValue("itemData", out object itemDataObject) || !(itemDataObject is ItemData collectedItemData))
        {
            Debug.LogError("[PlayerController] OnItemColetado: 'itemData' ausente ou inválido nos dados do evento.", this);
            return;
        }

        string logMessage = $"[PlayerController] Evento 'ItemColetado' recebido para o item: '{collectedItemData.Name}'.";
        
        if (collectedItemData is TotemData && eventData.TryGetValue("totemState", out object totemStateObject) && totemStateObject is bool totemStateValue)
        {
            logMessage += $" (Totem, Estado: {totemStateValue})";
        }
        
        Debug.Log(logMessage + " O ItemController tratou a adição ao inventário.");

    }
}