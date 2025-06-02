using UnityEngine;
using TMPro;
using System.Collections.Generic;
using System.Collections; // Necessário para Coroutines (IEnumerator)
using UnityEngine.Networking; // Necessário para UnityWebRequest
using System.Text; // Necessário para Encoding

public class CallGhost : Singleton<CallGhost>
{
    [Header("Configurações da UI")]
    [Tooltip("O painel que contém o texto do Ghost. Será ativado/desativado.")]
    [SerializeField] private GameObject ghostPanelUI;
    [Tooltip("O componente de Texto para exibir as mensagens do Ghost.")]
    [SerializeField] private TextMeshProUGUI ghostTextUI;

    [Header("Configurações de Rede")]
    [Tooltip("URL do endpoint para enviar os GameStates.")]
    [SerializeField] private string endpointSendData = "http://localhost:3000/gamestate";

    private Coroutine activeRequestCoroutine = null;

    // O método Awake da classe base Singleton<T> será chamado automaticamente.
    protected override void Awake()
    {
        base.Awake();

        // Inicialização específica do CallGhost
        if (ghostPanelUI == null)
        {
            Debug.LogError("[CallGhost] O GameObject 'GhostPanel' não foi atribuído no Inspector.", this);
        }
        else
        {
            ghostPanelUI.SetActive(false); // Começa desativado
        }

        if (ghostTextUI == null)
        {
            Debug.LogError("[CallGhost] O componente Text 'GhostText' não foi atribuído no Inspector.", this);
        }
    }

    /// <summary>
    /// Método público chamado pelo GameStateManager para iniciar o processo.
    /// </summary>
    public void ProcessAndSendGameStates()
    {
        if (GameStateManager.Instance == null)
        {
            Debug.LogError("[CallGhost] GameStateManager.Instance é nulo. Não é possível processar os GameStates.", this);
            UpdateGhostUI("Erro: GameStateManager não encontrado.", true);
            return;
        }

        List<GameState> history = GameStateManager.GetGameStateHistory();

        if (history == null || history.Count == 0)
        {
            Debug.Log("[CallGhost] Histórico de GameState está vazio. Nada para enviar.");
            return;
        }

        GameStateLogFileContainer payloadContainer = new GameStateLogFileContainer(history);
        string jsonPayload = JsonUtility.ToJson(payloadContainer, true);

        Debug.Log($"[CallGhost] Preparando para enviar {history.Count} GameState(s). JSON: \n{jsonPayload}");

        if (activeRequestCoroutine != null)
        {
            StopCoroutine(activeRequestCoroutine);
            Debug.LogWarning("[CallGhost] Requisição anterior cancelada para iniciar uma nova.");
        }
        activeRequestCoroutine = StartCoroutine(SendGameStatesRequest(jsonPayload));
    }

    private IEnumerator SendGameStatesRequest(string jsonPayload)
    {
        UpdateGhostUI("A contactar o Ghost...", true);

        using (UnityWebRequest request = new UnityWebRequest(endpointSendData, "POST"))
        {
            byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonPayload);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            request.timeout = 30;

            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.ConnectionError ||
                request.result == UnityWebRequest.Result.ProtocolError ||
                request.result == UnityWebRequest.Result.DataProcessingError)
            {
                Debug.LogError($"[CallGhost] Erro ao enviar GameStates para {endpointSendData}: {request.error}", this);
                UpdateGhostUI($"Erro de ligação com o Ghost: {request.error}", true);
            }
            else
            {
                string serverResponse = request.downloadHandler.text;
                Debug.Log($"[CallGhost] GameStates enviados. Resposta do servidor: {serverResponse}", this);

                if (string.IsNullOrWhiteSpace(serverResponse))
                {
                    UpdateGhostUI("Dados enviados ao Ghost. Nenhuma mensagem específica recebida.", true);
                }
                else
                {
                    UpdateGhostUI(serverResponse, true);
                }
            }
        }
        activeRequestCoroutine = null;
    }

    private void UpdateGhostUI(string message, bool showPanel)
    {
        if (ghostTextUI != null)
        {
            ghostTextUI.text = message;
        }

        if (ghostPanelUI != null)
        {
            ghostPanelUI.SetActive(showPanel);
        }
    }

    public void HideGhostPanel()
    {
        if (ghostPanelUI != null)
        {
            ghostPanelUI.SetActive(false);
        }
    }
}