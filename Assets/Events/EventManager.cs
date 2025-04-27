using UnityEngine;
using System;
using System.Collections.Generic;

public class EventManager : Singleton<EventManager>
{
    private Dictionary<string, Action<Dictionary<string, object>>> eventDictionary;

    // Override do Awake para inicializar o dicionário
    protected override void Awake()
    {
        base.Awake();

        // Se não somos a instância viva, aborta
        if (Instance != this) 
            return;

        eventDictionary = new Dictionary<string, Action<Dictionary<string, object>>>();
        Debug.Log("EventManager initialized.", this);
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
        if (Instance == null) return;
        if (Instance.eventDictionary.TryGetValue(eventName, out var thisEvent))
        {
            thisEvent?.Invoke(message);
        }
    }
}
