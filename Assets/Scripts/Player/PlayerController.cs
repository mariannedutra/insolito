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
    }

    private void OnEnable()
    {
        // Debug.Log("PlayerController OnEnable called.", this);
        
        if (EventManager.Instance != null)
        {
            EventManager.StartListening("TotemCapturado", OnTotemCapturado);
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
        EventManager.StopListening("TotemCapturado", OnTotemCapturado);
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

    private void OnTotemCapturado(Dictionary<string, object> eventData)
    {
        var totemData  = eventData["totemData"] as TotemData;
        bool isTrueValue = (bool)eventData["valorTotem"];
        string nome    = eventData["nomeTotem"].ToString();

        // Delegamos ao PlayerInventory
        bool added = PlayerInventory.Instance.AddTotemEntry(totemData, isTrueValue);
        if (added)
            Debug.Log($"[PlayerController] Totem {nome} coletado e adicionado ao inventário.");
        else
            Debug.Log($"[PlayerController] Totem {nome} não foi adicionado (inventário cheio ou duplicado).");
    }

    private void OnItemCapturado(Dictionary<string, object> eventData)
    {
        var itemData  = eventData["itemData"] as ItemData;
        string nome    = eventData["nomeItem"].ToString();

        // Delegamos ao PlayerInventory
        bool added = PlayerInventory.Instance.AddItemEntry(itemData);
        if (added)
            Debug.Log($"[PlayerController] Item {nome} coletado e adicionado ao inventário.");
        else
            Debug.Log($"[PlayerController] Item {nome} não foi adicionado (inventário cheio ou duplicado).");
    }

    private void OnObjectEnteredFOV(Dictionary<string, object> data)
    {
        GameObject observedObj = data["observedObject"] as GameObject;
        Vector3 objectPosition = observedObj.transform.position;
        Debug.Log($"LOG: objeto {observedObj.name} entrou na visão do Player na posição {objectPosition}!");
    }

    private void OnObjectExitedFOV(Dictionary<string, object> data)
    {
        GameObject observedObj = data["observedObject"] as GameObject;
        Debug.Log($"LOG: objeto {observedObj.name} saiu da visão!");
    }
}