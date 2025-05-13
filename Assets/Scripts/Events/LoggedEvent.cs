using System;
using System.Collections.Generic;
using System.Text; // Para o ToString

public class LoggedEvent
{
    public DateTime Timestamp { get; private set; }
    public string EventName { get; private set; }
    public Dictionary<string, object> MessageData { get; private set; }

    public LoggedEvent(DateTime timestamp, string eventName, Dictionary<string, object> messageData)
    {
        Timestamp = timestamp;
        EventName = eventName;
        // Criamos uma nova cópia do dicionário para garantir que o log não seja alterado
        // se o dicionário original for modificado após o disparo do evento.
        MessageData = new Dictionary<string, object>(messageData); 
    }

    public override string ToString()
    {
        var messageDetails = new StringBuilder();
        if (MessageData != null)
        {
            foreach (var kvp in MessageData)
            {
                messageDetails.Append($"\n    - {kvp.Key}: {(kvp.Value != null ? kvp.Value.ToString() : "null")}");
            }
        }
        else
        {
            messageDetails.Append("\n    - (No data)");
        }
        return $"[{Timestamp:yyyy-MM-dd HH:mm:ss.fff}] Event: '{EventName}'{messageDetails.ToString()}";
    }
}