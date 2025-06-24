using UnityEngine;
using TMPro;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.Networking;
using System.Text;
using System;

public class CallGhost : Singleton<CallGhost>
{
    [Header("Configurações da UI")]
    [Tooltip("O painel que contém o texto do Ghost. Será ativado/desativado.")]
    [SerializeField] private GameObject ghostPanelUI;
    [Tooltip("O componente de Texto para exibir as mensagens do Ghost.")]
    [SerializeField] private TextMeshProUGUI ghostTextUI;

    [Header("Configurações de Rede")]
    [Tooltip("URL do endpoint /run/start do backend. Exemplo: http://localhost:8001/run/start")]
    [SerializeField] private string endpointRunStart = "http://localhost:8001/run/start";

    [Header("Configurações de Carência")]
    [Tooltip("Tempo de carência em segundos para eventos do tipo 'análise'")]
    [SerializeField] private float analysisGracePeriod = 1.0f;

    private Coroutine activeRequestCoroutine = null;
    private string currentRunId = null;
    private string currentThreadId = null; // Armazena o thread_id da sessão atual

    private Queue<System.Action> requestQueue = new Queue<System.Action>();
    private bool isProcessingRequest = false;

    // Sistema de carência para análise
    private Coroutine analysisGraceCoroutine = null;
    private bool isInAnalysisGracePeriod = false;

    protected override void Awake()
    {
        base.Awake();

        if (ghostPanelUI == null)
            Debug.LogError("[CallGhost] ghostPanelUI não atribuído no Inspector.", this);
        else
            ghostPanelUI.SetActive(false);

        if (ghostTextUI == null)
            Debug.LogError("[CallGhost] ghostTextUI não atribuído no Inspector.", this);
    }

    public void ProcessAndSendGameStates()
    {
        // Verifica se o último evento é do tipo "análise"
        if (ShouldApplyGracePeriod())
        {
            HandleAnalysisGracePeriod();
        }
        else
        {
            // Para outros tipos de eventos, processa imediatamente
            requestQueue.Enqueue(() => StartGhostRequest());
            TryProcessQueue();
        }
    }

    /// <summary>
    /// Verifica se deve aplicar período de carência baseado no último evento
    /// </summary>
    private bool ShouldApplyGracePeriod()
    {
        if (GameStateManager.Instance == null) return false;

        List<GameState> history = GameStateManager.GetGameStateHistory();
        if (history == null || history.Count == 0) return false;

        GameState currentState = history[0];
        string invocationReason = DetermineInvocationReason(currentState);

        return invocationReason == "análise" || invocationReason == "analise";
    }

    /// <summary>
    /// Gerencia o período de carência para eventos de análise
    /// </summary>
    private void HandleAnalysisGracePeriod()
    {
        // Se já está em período de carência, apenas reseta o timer
        if (isInAnalysisGracePeriod)
        {
            Debug.Log("[CallGhost] Evento de análise recebido durante período de carência. Resetando timer.");

            if (analysisGraceCoroutine != null)
            {
                StopCoroutine(analysisGraceCoroutine);
            }
        }
        else
        {
            Debug.Log($"[CallGhost] Iniciando período de carência de {analysisGracePeriod}s para análise.");
            isInAnalysisGracePeriod = true;

            // Mostra feedback visual imediato
            if (ghostPanelUI != null && ghostTextUI != null)
            {
                ghostPanelUI.SetActive(true);
                ghostTextUI.text = $"Aguardando análise completa... ({analysisGracePeriod}s)\n";
            }
        }

        // Inicia/reinicia o timer de carência
        analysisGraceCoroutine = StartCoroutine(AnalysisGraceCoroutine());
    }

    /// <summary>
    /// Corrotina que gerencia o tempo de carência para análise
    /// </summary>
    private IEnumerator AnalysisGraceCoroutine()
    {
        yield return new WaitForSeconds(analysisGracePeriod);

        Debug.Log("[CallGhost] Período de carência finalizado. Processando análise.");
        isInAnalysisGracePeriod = false;
        analysisGraceCoroutine = null;

        // Agora processa a requisição
        requestQueue.Enqueue(() => StartGhostRequest());
        TryProcessQueue();
    }

    /// <summary>
    /// Limpa a sessão atual, forçando uma nova thread na próxima interação
    /// </summary>
    public void ResetSession()
    {
        currentThreadId = null;

        // Cancela período de carência se estiver ativo
        if (analysisGraceCoroutine != null)
        {
            StopCoroutine(analysisGraceCoroutine);
            analysisGraceCoroutine = null;
            isInAnalysisGracePeriod = false;
        }

        Debug.Log("[CallGhost] Sessão resetada. Nova thread será criada na próxima interação.");
    }

    private void TryProcessQueue()
    {
        if (isProcessingRequest)
        {
            Debug.Log($"[CallGhost] Requisição adicionada à fila. Total na fila: {requestQueue.Count}");
            return;
        }

        if (requestQueue.Count == 0)
        {
            return;
        }

        if (ghostPanelUI != null && ghostTextUI != null)
        {
            ghostPanelUI.SetActive(true);
            ghostTextUI.text = "Consultando o Ghost...\n";
        }

        isProcessingRequest = true;
        System.Action nextRequest = requestQueue.Dequeue();
        nextRequest.Invoke();
    }

    private void StartGhostRequest()
    {
        if (GameStateManager.Instance == null)
        {
            Debug.LogError("[CallGhost] GameStateManager.Instance é nulo.", this);
            UpdateGhostUI("Erro: GameStateManager não encontrado.", true);
            FinishProcessing();
            return;
        }

        List<GameState> history = GameStateManager.GetGameStateHistory();
        if (history == null || history.Count == 0)
        {
            Debug.Log("[CallGhost] Histórico de GameState vazio. Nada para enviar.");
            FinishProcessing();
            return;
        }

        GameState currentState = history[0];

        // Determina o invocation_reason baseado nos eventos
        string invocationReason = DetermineInvocationReason(currentState);

        string jsonGameState = JsonUtility.ToJson(currentState, true);

        // Usa o thread_id atual se disponível, senão envia null para criar uma nova thread
        string threadIdValue = string.IsNullOrEmpty(currentThreadId) ? "null" : $"\"{currentThreadId}\"";

        string bodyJson = "{"
                        + "\"game_state\": " + jsonGameState + ","
                        + "\"invocation_reason\": \"" + invocationReason + "\","
                        + "\"thread_id\": " + threadIdValue
                        + "}";

        Debug.Log($"[CallGhost] Processando requisição da fila. Thread ID atual: {currentThreadId ?? "nova thread"}");
        Debug.Log($"[CallGhost] Invocation reason determinado: {invocationReason}");
        Debug.Log($"[CallGhost] Payload para /run/start (JSON):\n{bodyJson}");

        if (activeRequestCoroutine != null)
        {
            StopCoroutine(activeRequestCoroutine);
            Debug.LogWarning("[CallGhost] Requisição anterior foi abortada para iniciar nova.");
        }
        activeRequestCoroutine = StartCoroutine(SendRunStartRequest(bodyJson));
    }

    /// <summary>
    /// Determina o invocation_reason baseado nos eventos da fila
    /// Se o último evento for "action", pega o reason do penúltimo
    /// Caso contrário, pega o tipo do último evento
    /// </summary>
    private string DetermineInvocationReason(GameState currentState)
    {
        // Verifica se existe uma fila de eventos no GameState
        if (currentState.eventStack == null || currentState.eventStack.Length == 0)
        {
            Debug.LogWarning("[CallGhost] Fila de eventos vazia, usando 'tentativa' como reason padrão.");
            return "tentativa";
        }

        // Pega o último evento
        var lastEvent = currentState.eventStack[currentState.eventStack.Length - 1];

        // Se o último evento for uma "action", pega o penúltimo
        if (lastEvent.type == "action" && currentState.eventStack.Length > 1)
        {
            var secondLastEvent = currentState.eventStack[currentState.eventStack.Length - 2];
            Debug.Log($"[CallGhost] Último evento é 'action', usando tipo do penúltimo: {secondLastEvent.type}");
            return secondLastEvent.type;
        }

        // Caso contrário, usa o tipo do último evento
        Debug.Log($"[CallGhost] Usando tipo do último evento: {lastEvent.type}");
        return lastEvent.type;
    }

    private void FinishProcessing()
    {
        isProcessingRequest = false;
        activeRequestCoroutine = null;

        Debug.Log($"[CallGhost] Requisição finalizada. Verificando fila... ({requestQueue.Count} pendentes)");

        TryProcessQueue();
    }

    private IEnumerator SendRunStartRequest(string bodyJson)
    {

        using (UnityWebRequest request = new UnityWebRequest(endpointRunStart, "POST"))
        {
            byte[] bodyRaw = Encoding.UTF8.GetBytes(bodyJson);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            request.timeout = 30;

            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.ConnectionError ||
                request.result == UnityWebRequest.Result.ProtocolError ||
                request.result == UnityWebRequest.Result.DataProcessingError)
            {
                Debug.LogError($"[CallGhost] Erro ao chamar /run/start: {request.error}", this);
                ghostTextUI.text = $"Erro de conexão: {request.error}";
                FinishProcessing();
                yield break;
            }

            string jsonResp = request.downloadHandler.text;
            RunStartResponse rsp = JsonUtility.FromJson<RunStartResponse>(jsonResp);
            currentRunId = rsp.run_id;

            // Armazena o thread_id para uso nas próximas interações
            if (!string.IsNullOrEmpty(rsp.thread_id))
            {
                if (string.IsNullOrEmpty(currentThreadId))
                {
                    currentThreadId = rsp.thread_id;
                    Debug.Log($"[CallGhost] Nova thread criada: {currentThreadId}");
                }
                else if (currentThreadId != rsp.thread_id)
                {
                    Debug.LogWarning($"[CallGhost] Thread ID mudou de {currentThreadId} para {rsp.thread_id}");
                    currentThreadId = rsp.thread_id;
                }
            }

            Debug.Log($"[CallGhost] Run iniciado. run_id={currentRunId}, thread_id={currentThreadId}");
            ghostTextUI.text = "";

            yield return StartCoroutine(ListenToStream(currentRunId));
        }

        FinishProcessing();
    }

    private IEnumerator ListenToStream(string runId)
    {
        string url = endpointRunStart.Substring(0, endpointRunStart.LastIndexOf("/")) + $"/{runId}/stream";
        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Accept", "text/event-stream");
            request.timeout = 0;
            var asyncOp = request.SendWebRequest();

            int lastDataLength = 0;
            StringBuilder sseBuffer = new StringBuilder();

            while (!asyncOp.isDone)
            {
                int totalBytes = (int)request.downloadedBytes;
                if (totalBytes > lastDataLength)
                {
                    byte[] fullData = request.downloadHandler.data;
                    int chunkSize = totalBytes - lastDataLength;
                    byte[] segment = new byte[chunkSize];
                    Array.Copy(fullData, lastDataLength, segment, 0, chunkSize);

                    string chunkText = Encoding.UTF8.GetString(segment);
                    sseBuffer.Append(chunkText);

                    string all = sseBuffer.ToString();
                    string[] parts = all.Split(new string[] { "\n\n" }, StringSplitOptions.None);

                    for (int i = 0; i < parts.Length - 1; i++)
                    {
                        string line = parts[i].Trim();
                        if (line.StartsWith("data:"))
                        {
                            string jsonPortion = line.Substring("data:".Length).Trim();
                            try
                            {
                                SseMessage msg = JsonUtility.FromJson<SseMessage>(jsonPortion);
                                HandleSseMessage(msg);
                            }
                            catch (Exception e)
                            {
                                Debug.LogError($"[CallGhost] Falha ao desserializar SSE JSON:\n{jsonPortion}\n{e}");
                            }
                        }
                    }

                    sseBuffer.Clear();
                    sseBuffer.Append(parts[parts.Length - 1]);

                    lastDataLength = totalBytes;
                }

                yield return null;
            }

            int finalBytes = (int)request.downloadedBytes;
            if (finalBytes > lastDataLength)
            {
                byte[] fullData = request.downloadHandler.data;
                int chunkSize = finalBytes - lastDataLength;
                byte[] segment = new byte[chunkSize];
                Array.Copy(fullData, lastDataLength, segment, 0, chunkSize);

                string chunkText = Encoding.UTF8.GetString(segment);
                sseBuffer.Append(chunkText);

                string all = sseBuffer.ToString();
                string[] parts = all.Split(new string[] { "\n\n" }, StringSplitOptions.None);
                for (int i = 0; i < parts.Length - 1; i++)
                {
                    string line = parts[i].Trim();
                    if (line.StartsWith("data:"))
                    {
                        string jsonPortion = line.Substring("data:".Length).Trim();
                        try
                        {
                            SseMessage msg = JsonUtility.FromJson<SseMessage>(jsonPortion);
                            HandleSseMessage(msg);
                        }
                        catch (Exception e)
                        {
                            Debug.LogError($"[CallGhost] Falha ao desserializar SSE JSON:\n{jsonPortion}\n{e}");
                        }
                    }
                }
            }
        }
    }

    private void HandleSseMessage(SseMessage msg)
    {
        switch (msg.type)
        {
            case "token":
                ghostTextUI.text += msg.content;
                break;

            case "complete":
                if (msg.result != null)
                {
                    ghostTextUI.text += "\n\n" + msg.result.rawJson;
                }
                Debug.Log("[CallGhost] Resposta do Ghost concluída.");
                break;

            case "error":
                ghostTextUI.text += "\n\n**Erro**: " + msg.error;
                break;
        }
    }

    private void UpdateGhostUI(string message, bool showPanel)
    {
        if (ghostTextUI != null)
            ghostTextUI.text = message;
        if (ghostPanelUI != null)
            ghostPanelUI.SetActive(showPanel);
    }

    private void OnDestroy()
    {
        // Cancela período de carência se estiver ativo
        if (analysisGraceCoroutine != null)
        {
            StopCoroutine(analysisGraceCoroutine);
        }

        if (!string.IsNullOrEmpty(currentRunId))
        {
            StartCoroutine(DeleteRunRequest(currentRunId));
        }
    }

    private IEnumerator DeleteRunRequest(string runId)
    {
        string deleteUrl = endpointRunStart.Substring(0, endpointRunStart.LastIndexOf("/")) + $"/{runId}";
        using (UnityWebRequest request = UnityWebRequest.Delete(deleteUrl))
        {
            yield return request.SendWebRequest();
            if (request.result != UnityWebRequest.Result.Success)
                Debug.LogWarning($"[CallGhost] Falha ao remover run {runId}: {request.error}");
            else
                Debug.Log($"[CallGhost] Run {runId} removido.");
        }
    }

    public int GetQueueSize() => requestQueue.Count;
    public bool IsProcessing() => isProcessingRequest;
    public string GetCurrentThreadId() => currentThreadId;
    public bool IsInAnalysisGracePeriod() => isInAnalysisGracePeriod;

    [Serializable]
    private class RunStartResponse
    {
        public string run_id;
        public string thread_id;
        public string status;
    }

    [Serializable]
    private class SseMessage
    {
        public string type;
        public string content;
        public string error;
        public RunResult result;
    }

    [Serializable]
    private class RunResult
    {
        public string rawJson;
    }
}
