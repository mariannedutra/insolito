using UnityEngine;
using System.Collections.Generic; // Para List<>
using System.Linq; // Para Enumerable.Repeat e ToList
public class ActiveChallengeHandler : Singleton<ActiveChallengeHandler>
{
    [Header("Estado Atual do Desafio")]
    [SerializeField] // Apenas para debug no Inspector, o desafio é carregado via LoadChallenge
    private LogicalChallengeData currentChallengeData;

    // Lista dos itens atualmente colocados nos slots do desafio.
    private List<InventoryEntry?> currentFilledSlots;

    // Propriedades públicas para acesso (somente leitura para o estado externo)
    public LogicalChallengeData CurrentChallenge => currentChallengeData;
    public IReadOnlyList<InventoryEntry?> CurrentFilledSlots => currentFilledSlots?.AsReadOnly();

    // --- Eventos que este Handler vai disparar ---
    public const string ChallengeUIDataReadyEvent = "ChallengeUIDataReady";
    public const string ChallengeSlotUpdatedEvent = "ChallengeSlotUpdated";
    public const string ChallengeAttemptResultEvent = "ChallengeAttemptResult";
    public const string ChallengeCompletedEvent = "ChallengeCompleted";
    public const string PlayerAttemptPlaceItemEvent = "PlayerAttemptPlaceItemInChallengeSlot";

    protected override void Awake()
    {
        base.Awake(); // ESSENCIAL: Chama o Awake da classe Singleton<T> primeiro
        if (Instance == this)
        {
            currentFilledSlots = new List<InventoryEntry?>();
            // Qualquer outra inicialização que você faria em um Awake normal para ActiveChallengeHandler
            Debug.Log("ActiveChallengeHandler (Singleton Instance) inicializado.");
        }
    }

    /// <summary>
    /// Carrega um novo desafio lógico para se tornar o desafio ativo.
    /// </summary>
    public void LoadChallenge(LogicalChallengeData challengeToLoad)
    {
        if (challengeToLoad == null)
        {
            Debug.LogError("ActiveChallengeHandler: Tentativa de carregar um LogicalChallengeData nulo.", this);
            return;
        }

        currentChallengeData = challengeToLoad;
        InitializeChallengeSlots(); // Garante que currentFilledSlots seja (re)inicializado

        Debug.Log($"ActiveChallengeHandler: Desafio '{currentChallengeData.challengeName}' (ID: {currentChallengeData.challengeID}) carregado com {currentChallengeData.slots.Count} slots.", this);

        var eventData = new Dictionary<string, object>
        {
            { "challengeData", currentChallengeData },
            { "filledSlotsData", new List<InventoryEntry?>(currentFilledSlots) }
        };

        if (EventManager.Instance != null)
        {
            EventManager.TriggerEvent(ChallengeUIDataReadyEvent, eventData);
        }
        else
        {
            Debug.LogWarning("ActiveChallengeHandler: EventManager.Instance é nulo. Evento 'ChallengeUIDataReadyEvent' não foi disparado.", this);
        }
    }

    private void InitializeChallengeSlots()
    {
        if (currentChallengeData == null || currentChallengeData.slots == null)
        {
            // Se não há desafio ou slots, inicializa como uma lista vazia.
            // Garante que currentFilledSlots nunca seja nulo após Awake.
            currentFilledSlots = new List<InventoryEntry?>();
            return;
        }
        currentFilledSlots = Enumerable.Repeat<InventoryEntry?>(null, currentChallengeData.slots.Count).ToList();
    }

    public void ClearCurrentChallenge()
    {
        if (currentChallengeData != null) // Só loga e dispara evento se realmente havia um desafio
        {
            Debug.Log($"ActiveChallengeHandler: Limpando desafio atual '{currentChallengeData.challengeName}'.");
        }
        currentChallengeData = null;
        InitializeChallengeSlots(); // Reseta os slots para uma lista vazia (ou de nulos se um novo desafio fosse carregado imediatamente)

        var eventData = new Dictionary<string, object>
        {
            { "challengeData", null },
            { "filledSlotsData", new List<InventoryEntry?>(currentFilledSlots) } // Envia a lista agora vazia
        };

        if (EventManager.Instance != null)
        {
            EventManager.TriggerEvent(ChallengeUIDataReadyEvent, eventData);
        }
    }
    // Outros métodos (AttemptToPlaceTotem, EvaluateChallenge, etc.) virão depois.
}