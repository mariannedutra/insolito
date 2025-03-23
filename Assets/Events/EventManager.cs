using UnityEngine;
using System;
using System.Collections.Generic;

public class EventManager : MonoBehaviour
{
    public static EventManager Instance { get; private set; }

    private Dictionary<string, Action<Dictionary<string, object>>> eventDictionary;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            eventDictionary = new Dictionary<string, Action<Dictionary<string, object>>>();
            DontDestroyOnLoad(gameObject);
            Debug.Log("EventManager Awake called, Instance set.");
        }
        else
        {
            Destroy(gameObject);
        }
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
        if (Instance.eventDictionary.TryGetValue(eventName, out var thisEvent))
        {
            thisEvent?.Invoke(message);
        }
    }
}
