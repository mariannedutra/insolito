// GameStateManager.cs
using UnityEngine;
using System;
using System.Collections.Generic;
using System.Linq; // Required for .ToArray() on List
using UnityEngine.SceneManagement; // Required for SceneManager

public class GameStateManager : Singleton<GameStateManager>
{
    private GameState currentGameStateInternal;
    private List<GameEventData> currentEventDataList = new List<GameEventData>();
    private List<GameState> recordedGameStates = new List<GameState>();

    // Define a specific event name that GameStateManager will listen for.
    // Game systems should trigger this event via EventManager with appropriate data.
    public const string STRUCTURED_GAME_EVENT = "StructuredGameEvent";

    protected override void Awake()
    {
        base.Awake();
        InitializeNewInternalGameState();
    }

    private void OnEnable()
    {
        EventManager.StartListening(STRUCTURED_GAME_EVENT, HandleStructuredGameEvent);
    }

    private void OnDisable()
    {
        EventManager.StopListening(STRUCTURED_GAME_EVENT, HandleStructuredGameEvent);
    }

    private void InitializeNewInternalGameState()
    {
        currentEventDataList.Clear();
        // Initialize with default/empty PlayerState. It will be filled upon recording.
        // idleness_score also needs a source/calculation.
        currentGameStateInternal = new GameState(new PlayerState(), new GameEventData[0], 0f); 
        Debug.Log("GameStateManager: New internal game state initialized.");
    }

    private void HandleStructuredGameEvent(Dictionary<string, object> message)
    {
        // --- 1. Construct GameEventData from the message ---
        // Expects specific keys in the 'message' dictionary.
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
            // Fallback if not provided or wrong type, perhaps player's current position or a default
            eventPosition = (PlayerController.Instance != null) ? 
                            new Position(PlayerController.Instance.transform.position.x, PlayerController.Instance.transform.position.y) : 
                            new Position(0, 0);
            Debug.LogWarning($"[GameStateManager] 'game_event_position' not found or invalid in event '{eventType}'. Using fallback.", this);
        }
        
        GameEventData gameEventData;
        if (message.TryGetValue("game_event_success", out object successObj) && successObj is bool successValue)
        {
            gameEventData = new GameEventData(eventType, description, eventLocation, eventPosition, successValue);
        }
        else
        {
            gameEventData = new GameEventData(eventType, description, eventLocation, eventPosition);
        }

        // --- 2. Add to current GameState's event list ---
        currentEventDataList.Add(gameEventData);
        Debug.Log($"[GameStateManager] Event '{eventType}' added to current GameState. Events in stack: {currentEventDataList.Count}", this);

        // --- 3. Check if GameState should be recorded ---
        string lowerEventType = eventType.ToLower();
        if (lowerEventType == "tentativa" || lowerEventType == "analise")
        {
            RecordCurrentGameState();
            InitializeNewInternalGameState(); // Prepare for the next GameState
        }
    }

    private void RecordCurrentGameState()
    {
        if (PlayerController.Instance == null)
        {
            Debug.LogError("[GameStateManager] PlayerController.Instance is null. Cannot get PlayerState.", this);
            // Assign a default/empty PlayerState or handle error as preferred
            currentGameStateInternal.player = new PlayerState("Unknown", new Position(0, 0), new string[0]);
        }
        else
        {
            currentGameStateInternal.player = PlayerController.Instance.GetCurrentPlayerState();
        }

        currentGameStateInternal.eventStack = currentEventDataList.ToArray();

        currentGameStateInternal.idleness_score = null;

        recordedGameStates.Add(currentGameStateInternal);
        Debug.Log($"[GameStateManager] GameState recorded with {currentGameStateInternal.eventStack.Length} events. Player location: {currentGameStateInternal.player.location}. Total recorded GameStates: {recordedGameStates.Count}", this);
        
        // --- INÍCIO DA MODIFICAÇÃO: CHAMAR CallGhost ---
        if (CallGhost.Instance != null)
        {
            CallGhost.Instance.ProcessAndSendGameStates();
        }
        else
        {
            Debug.LogWarning("[GameStateManager] CallGhost.Instance não encontrado. Não foi possível chamar o processamento do Ghost.");
        }
        // --- FIM DA MODIFICAÇÃO ---
    }

    // --- Public accessor for the history ---
    public static List<GameState> GetGameStateHistory()
    {
        if (Instance == null)
        {
            Debug.LogError("[GameStateManager] Instance is null. Cannot retrieve history.", null);
            return new List<GameState>();
        }
        return new List<GameState>(Instance.recordedGameStates); // Return a copy
    }

    // --- Optional: Method to clear history ---
    public static void ClearGameStateHistory()
    {
        if (Instance == null) return;
        Instance.recordedGameStates.Clear();
        Instance.InitializeNewInternalGameState(); // Reset current tracking
        Debug.Log("[GameStateManager] GameState history cleared.", Instance);
    }
}