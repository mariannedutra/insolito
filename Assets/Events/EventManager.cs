using UnityEngine;
using System;
using System.Collections.Generic;

public class EventManager : MonoBehaviour
{
    public static EventManager Instance { get; private set; }

    private Dictionary<string, Action<Dictionary<string, object>>> eventDictionary;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            eventDictionary = new Dictionary<string, Action<Dictionary<string, object>>>();
            DontDestroyOnLoad(gameObject);
            Debug.Log("EventManager Awake called, Instance set.", this);
        }
        else
        {
            Destroy(gameObject);
            Debug.Log("Duplicate EventManager destroyed.", this);
        }
    }

    public static void StartListening(string eventName, Action<Dictionary<string, object>> listener)
    {
        if (Instance == null)
        {
            Debug.LogError("EventManager Instance is null. Ensure an active EventManager exists in the scene.");
            return;
        }

        Action<Dictionary<string, object>> thisEvent;
        if (Instance.eventDictionary.TryGetValue(eventName, out thisEvent))
        {
            thisEvent += listener;
            Instance.eventDictionary[eventName] = thisEvent;
        }
        else
        {
            thisEvent = listener;
            Instance.eventDictionary.Add(eventName, thisEvent);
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
