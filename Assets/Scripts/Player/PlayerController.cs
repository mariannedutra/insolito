using UnityEngine;
using System.Collections.Generic;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 2f;

    private Rigidbody2D rigidBody;
    private Vector2 moveDirection;

    public Vector2 direction 
    {
        get { return moveDirection; }
        set { moveDirection = value; }
    }

    private void Start()
    {
        rigidBody = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        EventManager.StartListening("TotemCapturado", OnTotemCapturado);
    }

    private void OnDisable()
    {
        Debug.Log("PlayerController OnEnable, Instance: " + (EventManager.Instance != null ? "not null" : "null"));
        EventManager.StopListening("TotemCapturado", OnTotemCapturado);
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
        string nomeTotem = eventData["nomeTotem"].ToString();
        bool valorVerdade = (bool)eventData["valorVerdade"];
        string valorTexto = valorVerdade ? "verdadeiro (Preto)" : "falso (Branco)";

        Debug.Log($"A Guerreira capturou o Totem {nomeTotem} ({valorTexto}).");

    }
}