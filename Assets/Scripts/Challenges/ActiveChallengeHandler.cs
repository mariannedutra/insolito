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
            Debug.Log("ActiveChallengeHandler (Singleton Instance) inicializado.");
        }
    }

    private void OnEnable()
    {
        if (EventManager.Instance != null)
        {
            EventManager.StartListening(PlayerAttemptPlaceItemEvent, HandlePlayerAttemptPlaceItem);
        }
        else
        {
            Debug.LogWarning("ActiveChallengeHandler: EventManager.Instance é nulo. Não é possível ouvir eventos.", this);
        }
    }
    private void OnDisable()
    {
        if (EventManager.Instance != null)
        {
            EventManager.StopListening(PlayerAttemptPlaceItemEvent, HandlePlayerAttemptPlaceItem);
        }
    }
    
    public void LoadChallenge(LogicalChallengeData challengeToLoad)
    {
        if (challengeToLoad == null)
        {
            Debug.LogError("ActiveChallengeHandler: Tentativa de carregar um LogicalChallengeData nulo.", this);
            return;
        }
        currentChallengeData = challengeToLoad;
        InitializeChallengeSlots();
        Debug.Log($"ActiveChallengeHandler: Desafio '{currentChallengeData.challengeName}' (ID: {currentChallengeData.challengeID}) carregado com {currentChallengeData.playerSlots.Count} slots.", this);

        var eventData = new Dictionary<string, object>
        {
            { "challengeData", currentChallengeData },
            { "filledSlotsData", new List<InventoryEntry?>(currentFilledSlots) }
        };
        TriggerEventIfPossible(ChallengeUIDataReadyEvent, eventData);
    }

    /// <summary>
    /// Carrega um novo desafio lógico para se tornar o desafio ativo.
    /// </summary>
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
        TriggerEventIfPossible(ChallengeUIDataReadyEvent, eventData);       
    }
        // NOVO: Handler para quando o jogador tenta colocar um item
    private void HandlePlayerAttemptPlaceItem(Dictionary<string, object> payload)
    {
        if (currentChallengeData == null)
        {
            Debug.LogWarning("ActiveChallengeHandler: Recebido PlayerAttemptPlaceItemEvent, mas nenhum desafio está ativo.", this);
            // Considerar devolver o item se a lógica de consumo já ocorreu.
            // No fluxo atual, o LogicalPortalController já consumiu. Precisamos de um mecanismo para devolver.
            // Por ora, a falha na avaliação (se o desafio estivesse ativo) cuidaria disso.
            return;
        }

        if (!payload.TryGetValue("consumedItemEntry", out object itemEntryObj) || !(itemEntryObj is InventoryEntry placedItemEntry) ||
            !payload.TryGetValue("targetSlotIndex", out object slotIndexObj) || !(slotIndexObj is int targetSlotIndex) ||
            !payload.TryGetValue("challengeID", out object challengeIdObj) || !(challengeIdObj is string eventChallengeID))
        {
            Debug.LogError("ActiveChallengeHandler: Payload inválido para PlayerAttemptPlaceItemEvent.", this);
            return;
        }

        // Verifica se o evento é para o desafio atualmente ativo
        if (eventChallengeID != currentChallengeData.challengeID)
        {
            Debug.LogWarning($"ActiveChallengeHandler: PlayerAttemptPlaceItemEvent recebido para um desafio diferente (Esperado: {currentChallengeData.challengeID}, Recebido: {eventChallengeID}). Ignorando.", this);
            // Neste caso, o item já foi consumido. Isso indica um potencial descompasso ou necessidade de devolver o item.
            // O LogicalPortalController deveria verificar o desafio ativo antes de consumir e disparar.
            // Para devolver: PlayerInventory.Instance.AddItemEntry(placedItemEntry.itemDefinition, ...) ou similar.
            return;
        }

        if (targetSlotIndex < 0 || targetSlotIndex >= currentFilledSlots.Count)
        {
            Debug.LogError($"ActiveChallengeHandler: targetSlotIndex ({targetSlotIndex}) inválido para o desafio atual.", this);
            // Devolver item ao inventário
            PlayerInventory.Instance.ForceAddItem(placedItemEntry); // Necessário criar este método em PlayerInventory
            return;
        }

        // Coloca o item no slot
        currentFilledSlots[targetSlotIndex] = placedItemEntry;
        Debug.Log($"ActiveChallengeHandler: Item '{placedItemEntry.itemDefinition.Name}' colocado no slot {targetSlotIndex} do desafio '{currentChallengeData.challengeName}'.");

        // Notifica a UI que o slot foi atualizado
        var slotUpdatePayload = new Dictionary<string, object>
        {
            { "slotIndex", targetSlotIndex },
            { "itemEntry", placedItemEntry } // Envia a InventoryEntry completa
        };
        TriggerEventIfPossible(ChallengeSlotUpdatedEvent, slotUpdatePayload);

        // Verifica se todos os slots estão preenchidos para tentar avaliar
        if (currentFilledSlots.All(slot => slot.HasValue))
        {
            Debug.Log("ActiveChallengeHandler: Todos os slots preenchidos. Avaliando desafio...");
            EvaluateChallenge();
        }
    }

    // NOVO: Método para avaliar a solução do desafio
    private void EvaluateChallenge()
    {
        if (currentChallengeData == null || currentChallengeData.solutionRule == null)
        {
            Debug.LogError("ActiveChallengeHandler: Não é possível avaliar. Desafio atual ou regra de solução é nulo.", this);
            return;
        }

        bool success = currentChallengeData.solutionRule.Evaluate(
            new List<InventoryEntry?>(currentFilledSlots), // Passa uma cópia para o avaliador
            currentChallengeData.playerSlots
        );

        var resultPayload = new Dictionary<string, object>
        {
            { "challengeData", currentChallengeData },
            { "wasSuccessful", success }
        };

        if (success)
        {
            Debug.Log($"ActiveChallengeHandler: Desafio '{currentChallengeData.challengeName}' completado COM SUCESSO!");
            TriggerEventIfPossible(ChallengeAttemptResultEvent, resultPayload); // Notifica resultado geral

            // Conceder recompensas
            if (currentChallengeData.rewardsOnSuccess != null)
            {
                foreach (var reward in currentChallengeData.rewardsOnSuccess)
                {
                    if (reward != null) reward.GrantReward(PlayerController.Instance); // Supondo que PlayerController seja Singleton
                }
            }
            TriggerEventIfPossible(ChallengeCompletedEvent, new Dictionary<string, object> { { "challengeData", currentChallengeData } });
            ClearCurrentChallenge(); // Limpa para possivelmente carregar o próximo
        }
        else
        {
            Debug.Log($"ActiveChallengeHandler: Desafio '{currentChallengeData.challengeName}' FALHOU.");
            // Adiciona os itens submetidos ao payload para devolução, se necessário
            if (currentChallengeData.returnItemsOnFail)
            {
                resultPayload.Add("submittedItems", new List<InventoryEntry?>(currentFilledSlots));
            }
            TriggerEventIfPossible(ChallengeAttemptResultEvent, resultPayload);

            // Limpa os slots para nova tentativa se os itens são devolvidos (ou sempre, dependendo da regra do jogo)
            // O LogicalPortalController ouvirá ChallengeAttemptResultEvent e devolverá os itens se estiverem no payload.
            // Após a devolução (ou se não houver devolução), os slots aqui precisam ser resetados para permitir nova tentativa.
            InitializeChallengeSlots(); // Reseta os slots para vazios
                                        // E notifica a UI para refletir os slots vazios novamente
            var uiRefreshPayload = new Dictionary<string, object>
            {
                { "challengeData", currentChallengeData },
                { "filledSlotsData", new List<InventoryEntry?>(currentFilledSlots) }
            };
            TriggerEventIfPossible(ChallengeUIDataReadyEvent, uiRefreshPayload);
        }
    }

    // Método auxiliar para disparar eventos verificando se EventManager existe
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