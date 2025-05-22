using UnityEngine;
using System.Collections.Generic;
using System.IO; // Necessário para operações de arquivo
using System;    // Necessário para DateTime

// --- Script Principal para Exportação ---
public class EventLogExporter : MonoBehaviour
{
    [Header("Configurações de Exportação")]
    [Tooltip("Tecla para salvar o histórico de eventos em um arquivo JSON.")]
    public KeyCode saveToFileKey = KeyCode.F10;
    [Tooltip("Prefixo para o nome do arquivo de log.")]
    public string fileNamePrefix = "GameEventLog_";

    // Referência para o EventManager, caso precise de algo mais (não usado diretamente aqui, mas poderia ser)
    // private EventManager eventManagerInstance;

    void Start()
    {
        // eventManagerInstance = EventManager.Instance; // Garante que o EventManager exista
        if (EventManager.Instance == null)
        {
            Debug.LogWarning("EventLogExporter: EventManager não encontrado na cena. A exportação pode não funcionar como esperado se eventos não forem logados.");
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(saveToFileKey))
        {
            SaveEventHistoryToFile();
        }
    }

    public void SaveEventHistoryToFile()
    {
        List<LoggedEvent> history = EventManager.GetEventHistory(); // Obtém os eventos logados

        if (history == null || history.Count == 0)
        {
            Debug.Log("EventLogExporter: Histórico de eventos está vazio. Nada para salvar.");
            return;
        }

        // Converte a lista de LoggedEvent para a lista de SerializableLoggedEvent dentro do wrapper
        EventLogFile logFileContents = new EventLogFile(history);

        // Serializa para JSON
        // 'true' para "pretty print" (formatação legível com identação)
        string json = JsonUtility.ToJson(logFileContents, true);

        // Define o nome e o caminho do arquivo
        string timestampForFileName = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        string fileName = $"{fileNamePrefix}{timestampForFileName}.json";
        
        // Application.persistentDataPath é um diretório seguro para salvar dados persistentes
        string directoryPath = Application.persistentDataPath;
        string filePath = Path.Combine(directoryPath, fileName);

        try
        {
            // Garante que o diretório exista (útil para algumas plataformas ou configurações)
            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
            }

            File.WriteAllText(filePath, json);
            Debug.Log($"EventLogExporter: Histórico de eventos salvo em: <color=yellow>{filePath}</color>");
            
            // Opcional: Se estiver no Editor Unity, pode revelar o arquivo no Finder/Explorer
            #if UNITY_EDITOR
            UnityEditor.EditorUtility.RevealInFinder(filePath);
            #endif
        }
        catch (Exception ex)
        {
            Debug.LogError($"EventLogExporter: Falha ao salvar histórico de eventos em '{filePath}'. Erro: {ex.Message}\n{ex.StackTrace}");
        }
    }
}

// --- Estruturas Auxiliares para Serialização JSON com JsonUtility ---
[Serializable]
public class SerializableLoggedEvent
{
    public string timestamp;
    public string eventName;
    public List<SerializableKVP> messageData;

    public SerializableLoggedEvent(LoggedEvent originalEvent)
    {
        this.timestamp = originalEvent.Timestamp.ToString("o");
        this.eventName = originalEvent.EventName;
        this.messageData = new List<SerializableKVP>();

        if (originalEvent.MessageData != null)
        {
            foreach (var kvp in originalEvent.MessageData)
            {
                string valueString;
                if (kvp.Value == null)
                {
                    valueString = "null";
                }
                // --- INÍCIO DAS MODIFICAÇÕES PARA CORRIGIR MissingReferenceException ---
                else if (kvp.Value is GameObject go)
                {
                    if (go) // Verifica se o GameObject não foi destruído
                    {
                        valueString = $"GameObject(Name: '{go.name}', InstanceID: {go.GetInstanceID()})";
                    }
                    else
                    {
                        valueString = "GameObject(Destroyed)";
                    }
                }
                else if (kvp.Value is Component comp)
                {
                    // kvp.Value.GetType() ainda deve funcionar para obter o tipo mesmo que destruído
                    string compTypeFullName = kvp.Value.GetType().FullName; 
                    if (comp && comp.gameObject) // Verifica se o Componente e seu GameObject não foram destruídos
                    {
                        valueString = $"Component(Type: '{compTypeFullName}', OnGameObject: '{comp.gameObject.name}')";
                    }
                    else
                    {
                        valueString = $"Component(Type: '{compTypeFullName}', Status: Destroyed)";
                    }
                }
                // --- FIM DAS MODIFICAÇÕES ---
                else if (kvp.Value is ItemData itemData)
                {
                    valueString = $"ItemData(Name: '{itemData.Name}', Type: '{itemData.Type}')";
                }
                else if (kvp.Value is Vector3 vec3)
                {
                    valueString = $"Vector3({vec3.x:F3}, {vec3.y:F3}, {vec3.z:F3})";
                }
                else if (kvp.Value is Quaternion quat)
                {
                    valueString = $"Quaternion({quat.x:F3}, {quat.y:F3}, {quat.z:F3}, {quat.w:F3})";
                }
                else if (kvp.Value is Color color)
                {
                    valueString = $"Color({color.r:F3}, {color.g:F3}, {color.b:F3}, {color.a:F3})";
                }
                else
                {
                    valueString = kvp.Value.ToString();
                    if (valueString == kvp.Value.GetType().FullName && !(kvp.Value is string) && !(kvp.Value is ValueType)) {
                         valueString = $"Object(Type: '{kvp.Value.GetType().FullName}') - Consider custom ToString() or specific handling.";
                    }
                }
                this.messageData.Add(new SerializableKVP(kvp.Key, valueString));
            }
        }
    }
}

[Serializable]
public struct SerializableKVP
{
    public string key;
    public string value; // Convertemos todos os valores para string para simplicidade com JsonUtility

    public SerializableKVP(string key, string value)
    {
        this.key = key;
        this.value = value;
    }
}

// Classe wrapper para que JsonUtility possa serializar a lista como o objeto raiz do JSON
[Serializable]
public class EventLogFile
{
    public string gameVersion; // Opcional: Adicionar versão do jogo
    public string logCreationTime; // Opcional: Adicionar quando o log foi criado
    public List<SerializableLoggedEvent> loggedEvents;

    public EventLogFile(List<LoggedEvent> originalEvents)
    {
        this.gameVersion = Application.version; // Exemplo de metadado adicional
        this.logCreationTime = DateTime.Now.ToString("o");

        loggedEvents = new List<SerializableLoggedEvent>();
        foreach (var evt in originalEvents)
        {
            loggedEvents.Add(new SerializableLoggedEvent(evt));
        }
    }
}
