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
    [SerializeField] private bool enableGhostRequests = false;

    private Coroutine activeRequestCoroutine = null;
    private string currentRunId = null;

    private Queue<System.Action> requestQueue = new Queue<System.Action>();
    private bool isProcessingRequest = false;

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
        if (!enableGhostRequests)
        {
            Debug.Log("[CallGhost] Integra��ǜo com o Ghost est�� desativada. Ignorando requisi��ǜo.");
            return;
        }

        if (string.IsNullOrWhiteSpace(endpointRunStart))
        {
            Debug.LogWarning("[CallGhost] endpointRunStart nǜo configurado. Ignorando requisi��ǜo.");
            return;
        }

        requestQueue.Enqueue(() => StartGhostRequest());

        TryProcessQueue();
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

        string jsonGameState = JsonUtility.ToJson(currentState, true);

        string bodyJson = "{"
                        + "\"game_state\": " + jsonGameState + ","
                        + "\"invocation_reason\": \"tentativa\","
                        + "\"thread_id\": null"
                        + "}";

        Debug.Log($"[CallGhost] Processando requisição da fila. Payload para /run/start (JSON):\n{bodyJson}");

        if (activeRequestCoroutine != null)
        {
            StopCoroutine(activeRequestCoroutine);
            Debug.LogWarning("[CallGhost] Requisição anterior foi abortada para iniciar nova.");
        }
        activeRequestCoroutine = StartCoroutine(SendRunStartRequest(bodyJson));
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
            Debug.Log($"[CallGhost] Run iniciado. run_id={currentRunId}");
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
