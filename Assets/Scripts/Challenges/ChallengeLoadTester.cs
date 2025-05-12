// ChallengeLoadTester.cs
using UnityEngine;
using System.Collections.Generic; // Para Dictionary

public class ChallengeLoadTester : MonoBehaviour
{
    [Tooltip("Arraste o ScriptableObject LogicalChallengeData de teste aqui.")]
    public LogicalChallengeData challengeToTest;

    [Tooltip("Arraste o GameObject que tem o ActiveChallengeHandler aqui.")]

    // Em ChallengeLoadTester.cs (modificação no Awake e remoção do campo challengeHandler)
    // [Tooltip("Arraste o GameObject que tem o ActiveChallengeHandler aqui.")]
    // public ActiveChallengeHandler challengeHandler; // REMOVA ESTE CAMPO

    private ActiveChallengeHandler challengeHandlerInstance; // Para armazenar a referência

    private void Awake()
    {
        challengeHandlerInstance = ActiveChallengeHandler.Instance; // ACESSA O SINGLETON

        if (challengeHandlerInstance == null)
        {
            Debug.LogError("ChallengeLoadTester: ActiveChallengeHandler.Instance é nulo! Verifique se há um objeto com ActiveChallengeHandler na cena.", this);
            enabled = false;
        }
        if (challengeToTest == null)
        {
            Debug.LogWarning("ChallengeLoadTester: Nenhum LogicalChallengeData atribuído para teste.", this);
        }
    }

    // No Update, use challengeHandlerInstance em vez de challengeHandler
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.L))
        {
            if (challengeHandlerInstance != null && challengeToTest != null)
            {
                // ...
                challengeHandlerInstance.LoadChallenge(challengeToTest);
            }
            // ...
        }
        if (Input.GetKeyDown(KeyCode.C))
        {
            if (challengeHandlerInstance != null)
            {
                // ...
                challengeHandlerInstance.ClearCurrentChallenge();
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
            EventManager.StartListening(ActiveChallengeHandler.ChallengeCompletedEvent, OnChallengeCompleted);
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
                Debug.Log($"ChallengeLoadTester: Estado inicial dos slots (deve estar vazio/nulo): {filledSlots.Count} slots.", this);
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
    // Novo método handler:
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
        InventoryEntry itemEntry = (InventoryEntry)payload["itemEntry"];
        Debug.Log($"ChallengeLoadTester: Evento ChallengeSlotUpdated - Slot {slotIndex} atualizado com item '{itemEntry.itemDefinition.Name}'.", this);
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

    private void OnChallengeCompleted(Dictionary<string, object> payload)
    {
        LogicalChallengeData challenge = payload["challengeData"] as LogicalChallengeData;
        Debug.Log($"ChallengeLoadTester: Evento ChallengeCompleted - Desafio '{challenge.challengeName}' FOI CONCLUÍDO COM SUCESSO!", this);
    }
}