using UnityEngine;
using System.Collections; // Para IEnumerator
using System.Collections.Generic; // Para List<>
using System.Linq; // Para Enumerable.Repeat e ToList
using UnityEngine.SceneManagement; // NECESSÁRIO para SceneManager.GetActiveScene().name

public class ActiveChallengeHandler : Singleton<ActiveChallengeHandler>
{
    [Header("Estado Atual do Desafio")]
    [SerializeField]
    private LogicalChallengeData currentChallengeData;

    // Lista dos itens atualmente colocados nos slots do desafio.
    private List<InventoryEntry?> currentFilledSlots;

    // Propriedades públicas para acesso (somente leitura para o estado externo)
    public LogicalChallengeData CurrentChallenge => currentChallengeData;
    public IReadOnlyList<InventoryEntry?> CurrentFilledSlots => currentFilledSlots?.AsReadOnly();

    // --- Eventos que este Handler vai disparar ---
    public const string ChallengeFailedEvent = "ChallengeFailedEvent";
    public const string ChallengeUIDataReadyEvent = "ChallengeUIDataReady";
    public const string ChallengeSlotUpdatedEvent = "ChallengeSlotUpdated";
    public const string ChallengeAttemptResultEvent = "ChallengeAttemptResult";
    public const string ChallengeCompletedEvent = "ChallengeCompleted";
    public const string PlayerAttemptPlaceItemEvent = "PlayerAttemptPlaceItemInChallengeSlot"; // Evento que este handler OUVE

    protected override void Awake()
    {
        base.Awake(); // ESSENCIAL: Chama o Awake da classe Singleton<T> primeiro
        if (Instance == this)
        {
            currentFilledSlots = new List<InventoryEntry?>();
            Debug.Log("ActiveChallengeHandler (Singleton Instance) inicializado.");
        }
    }

    private bool isListeningForEvents;
    private Coroutine waitForEventManagerCoroutine;

    private void OnEnable()
    {
        EnsureEventSubscription();
    }
    private void OnDisable()
    {
        if (isListeningForEvents && EventManager.Instance != null)
        {
            EventManager.StopListening(PlayerAttemptPlaceItemEvent, HandlePlayerAttemptPlaceItem);
            isListeningForEvents = false;
        }

        if (waitForEventManagerCoroutine != null)
        {
            StopCoroutine(waitForEventManagerCoroutine);
            waitForEventManagerCoroutine = null;
        }
    }

    private void EnsureEventSubscription()
    {
        if (EventManager.Instance != null)
        {
            if (!isListeningForEvents)
            {
                EventManager.StartListening(PlayerAttemptPlaceItemEvent, HandlePlayerAttemptPlaceItem);
                isListeningForEvents = true;
            }

            if (waitForEventManagerCoroutine != null)
            {
                StopCoroutine(waitForEventManagerCoroutine);
                waitForEventManagerCoroutine = null;
            }
        }
        else if (waitForEventManagerCoroutine == null)
        {
            waitForEventManagerCoroutine = StartCoroutine(WaitForEventManagerAndSubscribe());
        }
    }

    private IEnumerator WaitForEventManagerAndSubscribe()
    {
        float timeout = 5f;
        float elapsed = 0f;

        while (EventManager.Instance == null && elapsed < timeout)
        {
            yield return null;
            elapsed += Time.unscaledDeltaTime;
        }

        waitForEventManagerCoroutine = null;

        if (EventManager.Instance != null)
        {
            EnsureEventSubscription();
        }
        else
        {
            Debug.LogWarning("ActiveChallengeHandler: EventManager.Instance n�o foi encontrado ap�s aguardar, eventos n�o ser�o recebidos.", this);
        }
    }
    public void LoadChallenge(LogicalChallengeData challengeToLoad)
    {
        if (challengeToLoad == null)
        {
            Debug.LogError("ActiveChallengeHandler: Tentativa de carregar um LogicalChallengeData nulo.", this);
            // Não dispara evento para GameStateManager, conforme solicitado
            return;
        }
        currentChallengeData = challengeToLoad;
        InitializeChallengeSlots();
        Debug.Log($"ActiveChallengeHandler: Desafio '{currentChallengeData.challengeName}' (ID: {currentChallengeData.challengeID}) carregado com {currentChallengeData.playerSlots.Count} slots.", this);

        // Dispara evento de "observacao" para GameStateManager
        var gameStateEventPayload = new Dictionary<string, object>
        {
            { "game_event_type", "observacao" },
            { "game_event_description", $"O portal lógico da sala está atualmente com o desafio: {currentChallengeData.challengeName}" },
            { "game_event_location", SceneManager.GetActiveScene().name },
            { "game_event_position", new Position(PlayerController.Instance.transform.position.x, PlayerController.Instance.transform.position.y) }
            // game_event_success não é aplicável para "observacao"
        };
        TriggerEventIfPossible(GameStateManager.STRUCTURED_GAME_EVENT, gameStateEventPayload);

        // Evento original para UI
        var uiEventData = new Dictionary<string, object>
        {
            { "challengeData", currentChallengeData },
            { "filledSlotsData", new List<InventoryEntry?>(currentFilledSlots) }
        };
        TriggerEventIfPossible(ChallengeUIDataReadyEvent, uiEventData);
    }

    private void InitializeChallengeSlots()
    {
        if (currentChallengeData == null || currentChallengeData.playerSlots == null)
        {
            currentFilledSlots = new List<InventoryEntry?>();
            return;
        }
        currentFilledSlots = Enumerable.Repeat<InventoryEntry?>(null, currentChallengeData.playerSlots.Count).ToList();
    }

    public void ClearCurrentChallenge()
    {
        if (currentChallengeData != null)
        {
            Debug.Log($"ActiveChallengeHandler: Limpando desafio atual '{currentChallengeData.challengeName}'.");
            // Não dispara evento para GameStateManager, conforme solicitado
        }
        currentChallengeData = null;
        InitializeChallengeSlots();

        var eventData = new Dictionary<string, object>
        {
            { "challengeData", null },
            { "filledSlotsData", new List<InventoryEntry?>(currentFilledSlots) }
        };
        TriggerEventIfPossible(ChallengeUIDataReadyEvent, eventData);
    }

    private void HandlePlayerAttemptPlaceItem(Dictionary<string, object> eventPayloadFromController)
    {
        bool placementSuccess = false;
        string placementDescription = "";
        InventoryEntry? placedItemEntry = null; // Usar Nullable para InventoryEntry
        Position eventPosition = new Position(0, 0);

        if (PlayerController.Instance != null) // Garante que PlayerController exista para pegar a posição
        {
            eventPosition = new Position(PlayerController.Instance.transform.position.x, PlayerController.Instance.transform.position.y);
        }
        else
        {
            Debug.LogWarning("ActiveChallengeHandler: PlayerController.Instance não encontrado para definir a posição do evento de colocação de item.");
        }


        if (currentChallengeData == null)
        {
            Debug.LogWarning("ActiveChallengeHandler: Recebido PlayerAttemptPlaceItemEvent, mas nenhum desafio está ativo.", this);
            placementDescription = "O jogador tentou inserir um item, mas nenhum desafio estava ativo.";
            // Tenta obter o nome do item se possível do payload, mesmo em falha
            if (eventPayloadFromController.TryGetValue("consumedItemEntry", out object itemEntryObjForDesc) && itemEntryObjForDesc is InventoryEntry castedItemEntryForDesc)
            {
                placementDescription = $"O jogador tentou inserir o {castedItemEntryForDesc.itemDefinition.Name}, mas nenhum desafio estava ativo.";
            }
        }
        else if (!eventPayloadFromController.TryGetValue("consumedItemEntry", out object itemEntryObj) || !(itemEntryObj is InventoryEntry castedItemEntry) ||
                 !eventPayloadFromController.TryGetValue("targetSlotIndex", out object slotIndexObj) || !(slotIndexObj is int targetSlotIndex) ||
                 !eventPayloadFromController.TryGetValue("challengeID", out object challengeIdObj) || !(challengeIdObj is string eventChallengeID))
        {
            Debug.LogError("ActiveChallengeHandler: Payload inválido para PlayerAttemptPlaceItemEvent.", this);
            placementDescription = "O jogador tentou inserir um item, mas os dados da tentativa são inválidos.";
        }
        else
        {
            placedItemEntry = castedItemEntry; // Armazena para uso posterior na descrição e lógica

            if (eventChallengeID != currentChallengeData.challengeID)
            {
                Debug.LogWarning($"ActiveChallengeHandler: PlayerAttemptPlaceItemEvent recebido para um desafio diferente (Esperado: {currentChallengeData.challengeID}, Recebido: {eventChallengeID}). Ignorando.", this);
                placementDescription = $"O jogador tentou inserir o {placedItemEntry.Value.itemDefinition.Name} no desafio errado.";
                // Considerar devolver o item aqui também, se a lógica de "ForceAddItem" for robusta
            }
            else if (targetSlotIndex < 0 || targetSlotIndex >= currentFilledSlots.Count)
            {
                Debug.LogError($"ActiveChallengeHandler: targetSlotIndex ({targetSlotIndex}) inválido para o desafio atual.", this);
                placementDescription = $"O jogador tentou inserir o {placedItemEntry.Value.itemDefinition.Name} no Portal Lógico, mas o slot era inválido.";
                if (PlayerInventory.Instance != null && placedItemEntry.HasValue)
                {
                    PlayerInventory.Instance.ForceAddItem(placedItemEntry.Value);
                }
            }
            else
            {
                // Lógica de colocação bem-sucedida
                currentFilledSlots[targetSlotIndex] = placedItemEntry;
                Debug.Log($"ActiveChallengeHandler: Item '{placedItemEntry.Value.itemDefinition.Name}' colocado no slot {targetSlotIndex} do desafio '{currentChallengeData.challengeName}'.");
                placementDescription = $"O jogador tentou inserir o {placedItemEntry.Value.itemDefinition.Name} no Portal Lógico.";
                placementSuccess = true;

                // Notifica a UI que o slot foi atualizado (evento original)
                var slotUpdatePayload = new Dictionary<string, object>
                {
                    { "slotIndex", targetSlotIndex },
                    { "itemEntry", placedItemEntry.Value }
                };
                TriggerEventIfPossible(ChallengeSlotUpdatedEvent, slotUpdatePayload);
            }
        }

        // Continua para avaliar o desafio SE a colocação foi bem-sucedida e todos os slots estão preenchidos
        if (placementSuccess && currentChallengeData != null && currentFilledSlots.All(slot => slot.HasValue))
        {
            Debug.Log("ActiveChallengeHandler: Todos os slots preenchidos. Avaliando desafio...");
            EvaluateChallenge();
        }
    }

    private void EvaluateChallenge()
    {
        if (currentChallengeData == null || currentChallengeData.solutionRule == null)
        {
            Debug.LogError("ActiveChallengeHandler: Não é possível avaliar. Desafio atual ou regra de solução é nulo.", this);
            // Não dispara evento para GameStateManager se não puder avaliar
            return;
        }

        bool evaluationSuccess = currentChallengeData.solutionRule.Evaluate(
            new List<InventoryEntry?>(currentFilledSlots),
            currentChallengeData.playerSlots
        );

        string gameStateDescription;
        if (evaluationSuccess)
        {
            gameStateDescription = $"O desafio '{currentChallengeData.challengeName}' foi resolvido.";
            Debug.Log($"ActiveChallengeHandler: Desafio '{currentChallengeData.challengeName}' completado COM SUCESSO!");
        }
        else
        {
            gameStateDescription = $"O desafio '{currentChallengeData.challengeName}' não foi resolvido.";
            Debug.Log($"ActiveChallengeHandler: Desafio '{currentChallengeData.challengeName}' FALHOU.");

            var failurePayload = new Dictionary<string, object>
            {
                { "penalty", currentChallengeData.timePenaltyOnFail }
            };
            TriggerEventIfPossible(ChallengeFailedEvent, failurePayload);
        }

        // Dispara evento de "tentativa" para GameStateManager sobre o resultado da avaliação
        Position eventPosition = new Position(0, 0);
        if (PlayerController.Instance != null)
        {
            eventPosition = new Position(PlayerController.Instance.transform.position.x, PlayerController.Instance.transform.position.y);
        }
        else
        {
            Debug.LogWarning("ActiveChallengeHandler: PlayerController.Instance não encontrado para definir a posição do evento de avaliação.");
        }

        var gameStateEventPayload = new Dictionary<string, object>
        {
            { "game_event_type", "tentativa" },
            { "game_event_description", gameStateDescription },
            { "game_event_location", SceneManager.GetActiveScene().name },
            { "game_event_position", eventPosition },
            { "game_event_success", evaluationSuccess }
        };
        TriggerEventIfPossible(GameStateManager.STRUCTURED_GAME_EVENT, gameStateEventPayload);

        // Lógica original de resultado e recompensas/falhas
        var resultPayloadForUI = new Dictionary<string, object>
        {
            { "challengeData", currentChallengeData },
            { "wasSuccessful", evaluationSuccess }
        };

        if (evaluationSuccess)
        {
            TriggerEventIfPossible(ChallengeAttemptResultEvent, resultPayloadForUI);

            if (currentChallengeData.rewardsOnSuccess != null)
            {
                foreach (var reward in currentChallengeData.rewardsOnSuccess)
                {
                    if (reward != null && PlayerController.Instance != null) reward.GrantReward(PlayerController.Instance);
                }
            }
            // Guarda o nome do desafio antes de limpar
            var completedChallengeDataForEvent = currentChallengeData;
            ClearCurrentChallenge(); // Limpa o desafio atual APÓS todas as operações que dependem dele.
            TriggerEventIfPossible(ChallengeCompletedEvent, new Dictionary<string, object> { { "challengeData", completedChallengeDataForEvent } }); // Usa o nome guardado
        }
        else
        {
            if (currentChallengeData.returnItemsOnFail)
            {
                resultPayloadForUI.Add("submittedItems", new List<InventoryEntry?>(currentFilledSlots));
            }
            TriggerEventIfPossible(ChallengeAttemptResultEvent, resultPayloadForUI);

            InitializeChallengeSlots();
            var uiRefreshPayload = new Dictionary<string, object>
            {
                { "challengeData", currentChallengeData }, // currentChallengeData ainda existe aqui
                { "filledSlotsData", new List<InventoryEntry?>(currentFilledSlots) }
            };
            TriggerEventIfPossible(ChallengeUIDataReadyEvent, uiRefreshPayload);
        }
    }

    private void TriggerEventIfPossible(string eventName, Dictionary<string, object> payload)
    {
        if (EventManager.Instance != null)
        {
            EventManager.TriggerEvent(eventName, payload);
        }
        else
        {
            Debug.LogWarning($"ActiveChallengeHandler: EventManager.Instance é nulo. Evento '{eventName}' não foi disparado.", this);
        }
    }
}

