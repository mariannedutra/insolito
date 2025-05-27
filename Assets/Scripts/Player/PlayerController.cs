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
        // Debug.Log("PlayerController Start called on " + gameObject.name);
        PlayerInventory.Instance?.AddTestItems();
    }

    private void OnEnable()
    {
        // Debug.Log("PlayerController OnEnable called.", this);
        
        if (EventManager.Instance != null)
        {
            EventManager.StartListening("ItemColetado", OnItemColetado);
            EventManager.StartListening("ObjectEnteredFOV", OnObjectEnteredFOV);
            EventManager.StartListening("ObjectExitedFOV", OnObjectExitedFOV);
        }
        else
        {
            Debug.LogError("EventManager Instance is null in OnEnable.", this);
        }
    }

    private void OnDisable()
    {
        // Debug.Log("PlayerController OnEnable, Instance: " + (EventManager.Instance != null ? "not null" : "null"));
        EventManager.StopListening("ItemColetado", OnItemColetado);
        EventManager.StopListening("ObjectEnteredFOV", OnObjectEnteredFOV);
        EventManager.StopListening("ObjectExitedFOV", OnObjectExitedFOV);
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

    // Método CORRIGIDO
    private void OnObjectEnteredFOV(Dictionary<string, object> data)
    {
        // Tenta obter o nome do objeto
        if (data.TryGetValue("observedObjectName", out object nameObject) && nameObject is string objectName)
        {
            // Tenta obter as posições X e Y
            if (data.TryGetValue("objectPositionX", out object posXObject) && posXObject is float posX &&
                data.TryGetValue("objectPositionY", out object posYObject) && posYObject is float posY)
            {
                Debug.Log($"LOG: objeto {objectName} entrou na visão do Player na posição ({posX}, {posY})!");
            }
            else
            {
                Debug.Log($"LOG: objeto {objectName} entrou na visão do Player (posição não disponível nos dados do evento).");
            }
        }
        else
        {
            Debug.LogError("[PlayerController] OnObjectEnteredFOV: 'observedObjectName' ausente ou inválido nos dados do evento.", this);
        }
    }

    // Método CORRIGIDO
    private void OnObjectExitedFOV(Dictionary<string, object> data)
    {
        // Tenta obter o nome do objeto
        if (data.TryGetValue("observedObjectName", out object nameObject) && nameObject is string objectName)
        {
            Debug.Log($"LOG: objeto {objectName} saiu da visão!");
        }
        else
        {
            Debug.LogError("[PlayerController] OnObjectExitedFOV: 'observedObjectName' ausente ou inválido nos dados do evento.", this);
        }
    }
}