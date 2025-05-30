// GameStateLogExporter.cs
using UnityEngine;
using System.Collections.Generic;
using System.IO; // Para operações de arquivo
using System;    // Para DateTime

// Wrapper para a lista de GameStates ser a raiz do JSON
[System.Serializable]
public class GameStateLogFileContainer // Renomeado para evitar conflito com EventLogFile se estiver no mesmo projeto/namespace global
{
    public string gameVersion;
    public string logCreationTime;
    public List<GameState> gameStates; // Usaremos diretamente a lista de GameState

    public GameStateLogFileContainer(List<GameState> states)
    {
        this.gameVersion = Application.version;
        this.logCreationTime = DateTime.Now.ToString("o"); // Formato ISO 8601
        this.gameStates = states;
    }
}

public class GameStateLogExporter : MonoBehaviour
{
    [Header("Configurações de Exportação de GameState")]
    [Tooltip("Tecla para salvar o histórico de GameStates em um arquivo JSON.")]
    public KeyCode saveKey = KeyCode.F11; // Usar uma tecla diferente do EventLogExporter (F10)
    [Tooltip("Prefixo para o nome do arquivo de log de GameState.")]
    public string fileNamePrefix = "GameStateLog_";

    void Update()
    {
        if (Input.GetKeyDown(saveKey))
        {
            SaveGameStateHistoryToFile();
        }
    }

    public void SaveGameStateHistoryToFile()
    {
        if (GameStateManager.Instance == null)
        {
            Debug.LogWarning("GameStateLogExporter: GameStateManager não encontrado na cena. Nada para salvar.");
            return;
        }

        List<GameState> history = GameStateManager.GetGameStateHistory();

        if (history == null || history.Count == 0)
        {
            Debug.Log("GameStateLogExporter: Histórico de GameState está vazio. Nada para salvar.");
            return;
        }

        // Cria o container com a lista de GameStates
        GameStateLogFileContainer logFileContents = new GameStateLogFileContainer(history);

        // Serializa para JSON
        // 'true' para "pretty print" (formatação legível com indentação)
        string json = JsonUtility.ToJson(logFileContents, true);

        // Define o nome e o caminho do arquivo
        string timestampForFileName = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        string fileName = $"{fileNamePrefix}{timestampForFileName}.json";
        
        // Application.persistentDataPath é um diretório seguro para salvar dados persistentes
        string directoryPath = Application.persistentDataPath;
        string filePath = Path.Combine(directoryPath, fileName);

        try
        {
            // Garante que o diretório exista
            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
            }

            File.WriteAllText(filePath, json);
            Debug.Log($"GameStateLogExporter: Histórico de GameStates salvo em: <color=green>{filePath}</color>");
            
            #if UNITY_EDITOR
            // Opcional: Revelar o arquivo no Finder/Explorer (somente no Editor)
            UnityEditor.EditorUtility.RevealInFinder(filePath);
            #endif
        }
        catch (Exception ex)
        {
            Debug.LogError($"GameStateLogExporter: Falha ao salvar histórico de GameStates em '{filePath}'. Erro: {ex.Message}\n{ex.StackTrace}");
        }
    }
}