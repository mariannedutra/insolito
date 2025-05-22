// ChallengeLoadTester.cs
using UnityEngine;
using System.Collections.Generic; // Para List e Dictionary

public class MultiChallengeLoadTester : MonoBehaviour
{
    [Tooltip("Arraste os ScriptableObjects LogicalChallengeData de teste aqui, na ordem desejada.")]
    public List<LogicalChallengeData> challengesToTest; // Modificado para uma lista

    private ActiveChallengeHandler challengeHandlerInstance;
    private int currentChallengeIndex = 0; // Para rastrear o desafio atual na lista

    private void Awake()
    {
        challengeHandlerInstance = ActiveChallengeHandler.Instance;

        if (challengeHandlerInstance == null)
        {
            Debug.LogError("ChallengeLoadTester: ActiveChallengeHandler.Instance é nulo! Verifique se há um objeto com ActiveChallengeHandler na cena.", this);
            enabled = false;
            return; // Impede a execução adicional se o handler não estiver presente
        }

        if (challengesToTest == null || challengesToTest.Count == 0)
        {
            Debug.LogWarning("ChallengeLoadTester: Nenhuma lista de LogicalChallengeData atribuída para teste ou a lista está vazia.", this);
            // Considerar desabilitar ou não carregar nada se não houver desafios.
        }
        else
        {
            // Opcional: verificar se algum elemento da lista é nulo
            for (int i = 0; i < challengesToTest.Count; i++)
            {
                if (challengesToTest[i] == null)
                {
                    Debug.LogWarning($"ChallengeLoadTester: O desafio no índice {i} da lista é nulo.", this);
                }
            }
        }
    }

    void Update()
    {
        // Pressionar 'L' inicia a sequência de desafios (ou o primeiro desafio, se ainda não iniciado)
        if (Input.GetKeyDown(KeyCode.L))
        {
            if (challengeHandlerInstance != null && challengesToTest != null && challengesToTest.Count > 0)
            {
                // Se um desafio já estiver carregado e o jogador pressionar L,
                // pode ser interpretado como reiniciar a sequência ou carregar o desafio atual da sequência.
                // Para este exemplo, vamos focar em iniciar o primeiro desafio da sequência se nenhum estiver ativo
                // ou se quisermos explicitamente (re)iniciar.
                // Se o currentChallengeIndex já avançou, e L for pressionado, ele reiniciaria do currentChallengeIndex.
                // Para forçar o início do zero, resetaríamos currentChallengeIndex = 0 aqui.
                // Por ora, vamos carregar o desafio no currentChallengeIndex.

                if (currentChallengeIndex < challengesToTest.Count && challengesToTest[currentChallengeIndex] != null)
                {
                    Debug.Log($"ChallengeLoadTester: Iniciando desafio '{challengesToTest[currentChallengeIndex].challengeName}' (índice {currentChallengeIndex}) via tecla L.", this);
                    challengeHandlerInstance.LoadChallenge(challengesToTest[currentChallengeIndex]);
                }
                else if (currentChallengeIndex >= challengesToTest.Count)
                {
                    Debug.Log("ChallengeLoadTester: Todos os desafios da sequência já foram concluídos. Pressione C para limpar ou reconfigure o tester.", this);
                }
                else
                {
                    Debug.LogWarning($"ChallengeLoadTester: O desafio no índice {currentChallengeIndex} é nulo ou a lista terminou.", this);
                }
            }
            else
            {
                Debug.LogWarning("ChallengeLoadTester: Não é possível iniciar desafio. Verifique o ActiveChallengeHandler e a lista de desafios.", this);
            }
        }

        if (Input.GetKeyDown(KeyCode.C))
        {
            if (challengeHandlerInstance != null)
            {
                Debug.Log("ChallengeLoadTester: Tecla C pressionada. Limpando desafio atual.", this);
                challengeHandlerInstance.ClearCurrentChallenge();
                // Nota: Limpar o desafio aqui não avança a sequência automaticamente.
                // A sequência avança apenas com OnChallengeCompleted.
                // Se desejar que C também reinicie a contagem do desafio atual para o próximo 'L',
                // você pode resetar o desafio atual para estar pronto para ser carregado novamente,
                // ou avançar o índice se essa for a lógica desejada.
                // No entanto, o comportamento atual é que 'C' apenas limpa.
            }
        }
    }

    private void OnEnable()
    {
        if (EventManager.Instance != null)
        {
            EventManager.StartListening(ActiveChallengeHandler.ChallengeUIDataReadyEvent, OnChallengeUIDataReady);
            EventManager.StartListening(ActiveChallengeHandler.PlayerAttemptPlaceItemEvent, OnPlayerAttemptPlaceItem);
            EventManager.StartListening(ActiveChallengeHandler.ChallengeSlotUpdatedEvent, OnChallengeSlotUpdated);
            EventManager.StartListening(ActiveChallengeHandler.ChallengeAttemptResultEvent, OnChallengeAttemptResult);
            EventManager.StartListening(ActiveChallengeHandler.ChallengeCompletedEvent, OnChallengeCompleted); // Escutar este evento é crucial
        }
    }

    private void OnDisable()
    {
        if (EventManager.Instance != null)
        {
            EventManager.StopListening(ActiveChallengeHandler.ChallengeUIDataReadyEvent, OnChallengeUIDataReady);
            EventManager.StopListening(ActiveChallengeHandler.PlayerAttemptPlaceItemEvent, OnPlayerAttemptPlaceItem);
            EventManager.StopListening(ActiveChallengeHandler.ChallengeSlotUpdatedEvent, OnChallengeSlotUpdated);
            EventManager.StopListening(ActiveChallengeHandler.ChallengeAttemptResultEvent, OnChallengeAttemptResult);
            EventManager.StopListening(ActiveChallengeHandler.ChallengeCompletedEvent, OnChallengeCompleted);
        }
    }

    private void OnChallengeUIDataReady(Dictionary<string, object> eventPayload)
    {
        Debug.Log("ChallengeLoadTester: Evento 'ChallengeUIDataReadyEvent' recebido!", this);

        if (eventPayload.TryGetValue("challengeData", out object challengeObj) && challengeObj is LogicalChallengeData loadedChallenge)
        {
            Debug.Log($"ChallengeLoadTester: Desafio carregado no handler: {loadedChallenge.challengeName} (ID: {loadedChallenge.challengeID}) com {loadedChallenge.playerSlots.Count} slots.", this);

            if (eventPayload.TryGetValue("filledSlotsData", out object slotsObj) && slotsObj is List<InventoryEntry?> filledSlots)
            {
                Debug.Log($"ChallengeLoadTester: Estado inicial dos slots: {filledSlots.Count} slots.", this);
                for (int i = 0; i < filledSlots.Count; i++)
                {
                    Debug.Log($"Slot {i}: {(filledSlots[i].HasValue ? filledSlots[i].Value.itemDefinition.Name : "VAZIO")}");
                }
            }
        }
        else if (challengeObj == null)
        {
            Debug.Log("ChallengeLoadTester: Desafio foi limpo (challengeData é null no evento).", this);
        }
        else
        {
            Debug.LogError("ChallengeLoadTester: Payload do evento 'ChallengeUIDataReadyEvent' não continha 'challengeData' válido ou 'filledSlotsData'.", this);
        }
    }

    private void OnPlayerAttemptPlaceItem(Dictionary<string, object> payload)
    {
        Debug.Log("ChallengeLoadTester: Evento 'PlayerAttemptPlaceItemEvent' RECEBIDO!", this);
        if (payload.TryGetValue("consumedItemEntry", out object entryObj) && entryObj is InventoryEntry consumedEntry)
        {
            Debug.Log($"ChallengeLoadTester: Item '{consumedEntry.itemDefinition.Name}' (Usos restantes: {consumedEntry.usesRemaining}) foi tentado no...");
        }
        if (payload.TryGetValue("targetSlotIndex", out object slotIdxObj) && slotIdxObj is int slotIndex)
        {
            Debug.Log($"ChallengeLoadTester: ...slot de índice {slotIndex}.");
        }
        if (payload.TryGetValue("challengeID", out object challengeIdObj) && challengeIdObj is string challengeId)
        {
            Debug.Log($"ChallengeLoadTester: ...para o desafio ID '{challengeId}'.");
        }
    }

    private void OnChallengeSlotUpdated(Dictionary<string, object> payload)
    {
        int slotIndex = (int)payload["slotIndex"];
        // Corrigido para tratar caso o itemEntry não seja diretamente um InventoryEntry, mas um InventoryEntry?
        InventoryEntry? itemEntryNullable = payload["itemEntry"] as InventoryEntry?;
        if (itemEntryNullable.HasValue)
        {
            Debug.Log($"ChallengeLoadTester: Evento ChallengeSlotUpdated - Slot {slotIndex} atualizado com item '{itemEntryNullable.Value.itemDefinition.Name}'.", this);
        }
        else
        {
            Debug.Log($"ChallengeLoadTester: Evento ChallengeSlotUpdated - Slot {slotIndex} atualizado com VAZIO.", this);
        }
    }

    private void OnChallengeAttemptResult(Dictionary<string, object> payload)
    {
        bool success = (bool)payload["wasSuccessful"];
        LogicalChallengeData challenge = payload["challengeData"] as LogicalChallengeData;
        Debug.Log($"ChallengeLoadTester: Evento ChallengeAttemptResult - Desafio '{challenge.challengeName}' Tentativa: {(success ? "SUCESSO" : "FALHA")}.", this);

        if (!success && payload.ContainsKey("submittedItems"))
        {
            List<InventoryEntry?> itemsToReturn = payload["submittedItems"] as List<InventoryEntry?>;
            Debug.Log($"ChallengeLoadTester: Itens a serem devolvidos (se configurado no portal): {itemsToReturn?.Count ?? 0} itens.", this);
        }
    }

    // Método crucial para a sequência de desafios
    private void OnChallengeCompleted(Dictionary<string, object> payload)
    {
        LogicalChallengeData completedChallenge = payload["challengeData"] as LogicalChallengeData;
        Debug.Log($"ChallengeLoadTester: Evento ChallengeCompleted - Desafio '{completedChallenge.challengeName}' FOI CONCLUÍDO COM SUCESSO!", this);

        // Avança para o próximo desafio
        currentChallengeIndex++;

        if (currentChallengeIndex < challengesToTest.Count)
        {
            LogicalChallengeData nextChallenge = challengesToTest[currentChallengeIndex];
            if (nextChallenge != null)
            {
                Debug.Log($"ChallengeLoadTester: Carregando próximo desafio: '{nextChallenge.challengeName}' (índice {currentChallengeIndex}).", this);
                challengeHandlerInstance.LoadChallenge(nextChallenge);
            }
            else
            {
                Debug.LogError($"ChallengeLoadTester: Próximo desafio na lista (índice {currentChallengeIndex}) é nulo. Interrompendo sequência.", this);
                // Você pode querer lidar com isso de outra forma, como pular para o próximo não nulo.
            }
        }
        else
        {
            Debug.Log("ChallengeLoadTester: Todos os desafios da sequência foram concluídos!", this);
            // Aqui você pode adicionar qualquer lógica para quando toda a sequência terminar
            // (ex: mostrar uma mensagem final, desbloquear algo, etc.)
        }
    }
}