using UnityEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.SceneManagement;

public class GameStateManager : Singleton<GameStateManager>
{
    private List<GameEventData> allEventsList = new List<GameEventData>();

    private HashSet<string> observedObjects = new HashSet<string>();
    private HashSet<string> analyzedObjects = new HashSet<string>();

    private HashSet<string> registeredEventKeys = new HashSet<string>();

    // Define a specific event name that GameStateManager will listen for.
    // Game systems should trigger this event via EventManager with appropriate data.
    public const string STRUCTURED_GAME_EVENT = "StructuredGameEvent";

    protected override void Awake()
    {
        base.Awake();
        Debug.Log("GameStateManager: Initialized for single GameState tracking.");
    }

    private void OnEnable()
    {
        EventManager.StartListening(STRUCTURED_GAME_EVENT, HandleStructuredGameEvent);
    }

    private void OnDisable()
    {
        EventManager.StopListening(STRUCTURED_GAME_EVENT, HandleStructuredGameEvent);
    }

    private void HandleStructuredGameEvent(Dictionary<string, object> message)
    {
        // --- 1. Construct GameEventData from the message ---
        if (!message.TryGetValue("game_event_type", out object typeObj) || !(typeObj is string eventType))
        {
            Debug.LogWarning($"[GameStateManager] Received {STRUCTURED_GAME_EVENT} without 'game_event_type' string.", this);
            return;
        }

        string description = message.TryGetValue("game_event_description", out object descObj) ? descObj.ToString() : "N/A";
        string eventLocation = message.TryGetValue("game_event_location", out object locObj) ? locObj.ToString() : SceneManager.GetActiveScene().name;

        Position eventPosition;
        if (message.TryGetValue("game_event_position", out object posObj) && posObj is Position castedPosition)
        {
            eventPosition = castedPosition;
        }
        else
        {
            eventPosition = (PlayerController.Instance != null) ?
                            new Position(PlayerController.Instance.transform.position.x, PlayerController.Instance.transform.position.y) :
                            new Position(0, 0);
            Debug.LogWarning($"[GameStateManager] 'game_event_position' not found or invalid in event '{eventType}'. Using fallback.", this);
        }

        string eventKey = GenerateEventKey(description, eventPosition);
        if (registeredEventKeys.Contains(eventKey))
        {
            Debug.Log($"[GameStateManager] Evento duplicado ignorado: '{description}' na posição ({eventPosition.x:F2}, {eventPosition.y:F2})");
            return;
        }

        string lowerEventType = eventType.ToLower();
        if (lowerEventType == "observacao" || lowerEventType == "analise")
        {
            if (message.TryGetValue("isTotemTrue", out object isTotemTrueObj) && isTotemTrueObj is bool isTotemTrue)
            {
                if (lowerEventType == "observacao")
                {
                    description += isTotemTrue ? " preto" : " branco";
                }
                else if (lowerEventType == "analise")
                {
                    description += isTotemTrue ? " preto" : " branco";
                }
            }

            string objectIdentifier = ExtractObjectIdentifier(description);
            string objectKey = GenerateEventKey(objectIdentifier, eventPosition);

            if (lowerEventType == "observacao")
            {
                if (observedObjects.Contains(objectKey))
                {
                    Debug.Log($"[GameStateManager] Observação duplicada ignorada: '{objectIdentifier}' na posição ({eventPosition.x:F2}, {eventPosition.y:F2})");
                    return;
                }
                observedObjects.Add(objectKey);
            }
            else if (lowerEventType == "analise")
            {
                if (analyzedObjects.Contains(objectKey))
                {
                    Debug.Log($"[GameStateManager] Análise duplicada ignorada: '{objectIdentifier}' na posição ({eventPosition.x:F2}, {eventPosition.y:F2})");
                    return;
                }
                analyzedObjects.Add(objectKey);
            }
        }

        bool eventSuccess = true;
        if (message.TryGetValue("game_event_success", out object successObj) && successObj is bool successValue)
        {
            eventSuccess = successValue;
        }
        else if (lowerEventType == "tentativa")
        {
            Debug.LogWarning($"[GameStateManager] 'game_event_success' not found in event '{eventType}'. Assuming success.", this);
        }

        registeredEventKeys.Add(eventKey);

        GameEventData eventData = new GameEventData
        {
            type = eventType,           
            description = description,
            location = eventLocation,
            position = eventPosition,
            success = eventSuccess
        };

        allEventsList.Add(eventData);
        Debug.Log($"[GameStateManager] Evento registrado: {eventType} - '{description}' na posição ({eventPosition.x:F2}, {eventPosition.y:F2}) - Sucesso: {eventSuccess}");

        if (lowerEventType == "tentativa" || lowerEventType == "analise")
        {
            if (CallGhost.Instance != null)
            {
                CallGhost.Instance.ProcessAndSendGameStates();
                Debug.Log($"[GameStateManager] CallGhost disparado para evento: {eventType}");
            }
            else
            {
                Debug.LogError("[GameStateManager] CallGhost.Instance é nulo. Não foi possível enviar GameState.", this);
            }
        }

        if (lowerEventType == "action")
        {
            Debug.Log($"[GameStateManager] Evento de ação registrado: {description}");
        }
    }

    private string GenerateEventKey(string eventName, Position position)
    {
        return $"{eventName}@({position.x:F2},{position.y:F2})";
    }

    private string ExtractObjectIdentifier(string description)
    {
        string[] words = description.Split(' ');
        if (words.Length >= 2)
        {
            List<string> objectWords = new List<string>();
            for (int i = 1; i < words.Length; i++)
            {
                string word = words[i].ToLower();
                if (word != "preto" && word != "branco")
                {
                    objectWords.Add(words[i]);
                }
            }
            return string.Join(" ", objectWords);
        }
        return description;
    }

    public static List<GameState> GetGameStateHistory()
    {
        if (Instance == null)
        {
            Debug.LogError("[GameStateManager] Instance is null. Cannot retrieve history.", null);
            return new List<GameState>();
        }

        PlayerState currentPlayer;
        if (PlayerController.Instance == null)
        {
            Debug.LogError("[GameStateManager] PlayerController.Instance is null. Using default PlayerState.", Instance);
            currentPlayer = new PlayerState("Unknown", new Position(0, 0), new string[0]);
        }
        else
        {
            currentPlayer = PlayerController.Instance.GetCurrentPlayerState();
        }

        GameState singleState = new GameState
        {
            player = currentPlayer,
            eventStack = Instance.allEventsList.ToArray(),
            idleness_score = null
        };

        return new List<GameState> { singleState };
    }

    // --- Optional: Method to clear history ---
    public static void ClearGameStateHistory()
    {
        if (Instance == null) return;
        Instance.allEventsList.Clear();
        Instance.observedObjects.Clear();
        Instance.analyzedObjects.Clear();
        Instance.registeredEventKeys.Clear();
        Debug.Log("[GameStateManager] GameState history cleared.", Instance);
    }
}
