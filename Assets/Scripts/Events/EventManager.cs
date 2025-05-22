using UnityEngine;
using System;
using System.Collections.Generic;

// Se LoggedEvent estiver em outro arquivo, certifique-se de que está acessível.
// Se estiver no mesmo arquivo, pode ficar acima da classe EventManager.

public class EventManager : Singleton<EventManager>
{
    private Dictionary<string, Action<Dictionary<string, object>>> eventDictionary;
    private List<LoggedEvent> eventHistory; // Novo: Lista para armazenar o histórico de eventos

    protected override void Awake()
    {
        base.Awake();

        if (Instance != this)
            return;

        eventDictionary = new Dictionary<string, Action<Dictionary<string, object>>>();
        eventHistory = new List<LoggedEvent>(); // Novo: Inicializa a lista de histórico
        Debug.Log("EventManager initialized with event logging.", this);
    }

    public static void StartListening(string eventName, Action<Dictionary<string, object>> listener)
    {
        if (Instance == null)
        {
            Debug.LogError("EventManager Instance is null. Ensure an active EventManager exists in the scene.");
            return;
        }

        if (Instance.eventDictionary.TryGetValue(eventName, out var thisEvent))
        {
            thisEvent += listener;
            Instance.eventDictionary[eventName] = thisEvent;
        }
        else
        {
            Instance.eventDictionary.Add(eventName, listener);
        }
    }

    public static void StopListening(string eventName, Action<Dictionary<string, object>> listener)
    {
        if (Instance == null) return;

        if (Instance.eventDictionary.TryGetValue(eventName, out var thisEvent))
        {
            thisEvent -= listener;

            if (thisEvent == null)
                Instance.eventDictionary.Remove(eventName);
            else
                Instance.eventDictionary[eventName] = thisEvent;
        }
    }

    public static void TriggerEvent(string eventName, Dictionary<string, object> message)
    {
        if (Instance == null) 
        {
            Debug.LogError($"EventManager Instance is null. Cannot trigger event '{eventName}'.");
            return;
        }

        // Novo: Registrar o evento no histórico
        Dictionary<string, object> messageForLog = message ?? new Dictionary<string, object>();
        LoggedEvent logEntry = new LoggedEvent(DateTime.Now, eventName, messageForLog);
        Instance.eventHistory.Add(logEntry);


        if (Instance.eventDictionary.TryGetValue(eventName, out var thisEvent))
        {
            thisEvent?.Invoke(message);
        }
        // Opcional: Adicionar um log se nenhum listener estiver registrado para um evento disparado
        // else
        // {
        //     Debug.LogWarning($"[EventManager] Event '{eventName}' triggered, but no listeners are registered.");
        // }
    }

    // Novo: Método para obter uma cópia do histórico de eventos
    public static List<LoggedEvent> GetEventHistory()
    {
        if (Instance == null)
        {
            Debug.LogError("EventManager Instance is null. Cannot retrieve event history.");
            return new List<LoggedEvent>(); // Retorna lista vazia para evitar null reference exceptions
        }
        // Retorna uma nova lista (cópia superficial) para evitar modificações externas diretas na lista original.
        return new List<LoggedEvent>(Instance.eventHistory);
    }

    // Novo: Método para limpar o histórico de eventos
    public static void ClearEventHistory()
    {
        if (Instance == null)
        {
            Debug.LogWarning("EventManager Instance is null. Cannot clear event history.");
            return;
        }
        Instance.eventHistory.Clear();
        Debug.Log("EventManager: Event history cleared.", Instance);
    }
}