// LogicalPortalController.cs
using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.SceneManagement;

public class LogicalPortalController : MonoBehaviour, IInteractable
{
    [Header("Configuração de Interação")]
    [Tooltip("O jogador precisa pressionar uma tecla para interagir explicitamente com este portal?")]
    [SerializeField] private bool requiresExplicitInteraction = true;
    [Tooltip("Tambem interage uma vez quando o jogador entra na area do portal.")]
    [SerializeField] private bool interactOnProximity = true;

    [Header("Operadores Lógicos")]
    [SerializeField] private bool usePhysicalTotemLifecycle = false;
    [SerializeField] private Transform failureDropOrigin;

    public bool RequiresExplicitInteraction => requiresExplicitInteraction;
    private readonly HashSet<int> proximityPlayers = new HashSet<int>();

    // NOVO: Adicionar listeners de evento
    private void OnEnable()
    {
        if (EventManager.Instance != null)
        {
            EventManager.StartListening(ActiveChallengeHandler.ChallengeAttemptResultEvent, HandleChallengeAttemptResult);
        }
    }

    private void OnDisable()
    {
        if (EventManager.Instance != null)
        {
            EventManager.StopListening(ActiveChallengeHandler.ChallengeAttemptResultEvent, HandleChallengeAttemptResult);
        }

        proximityPlayers.Clear();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!interactOnProximity || !other.CompareTag("Player"))
        {
            return;
        }

        PlayerController player = other.GetComponent<PlayerController>() ?? other.GetComponentInParent<PlayerController>();
        if (player == null || !proximityPlayers.Add(player.GetInstanceID()))
        {
            return;
        }

        Interact(player);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        PlayerController player = other.GetComponent<PlayerController>() ?? other.GetComponentInParent<PlayerController>();
        if (player != null)
        {
            proximityPlayers.Remove(player.GetInstanceID());
        }
    }

    public void Interact(PlayerController player)
    {
        if (ActiveChallengeHandler.Instance == null || ActiveChallengeHandler.Instance.CurrentChallenge == null)
        {
            Debug.Log("LogicalPortalController: Nenhum desafio ativo para interagir.", this);
            return;
        }

        LogicalChallengeData currentChallenge = ActiveChallengeHandler.Instance.CurrentChallenge;
        IReadOnlyList<InventoryEntry?> filledSlots = ActiveChallengeHandler.Instance.CurrentFilledSlots;

        if (PlayerInventory.Instance == null)
        {
            Debug.LogError("LogicalPortalController: PlayerInventory.Instance é nulo!", this);
            return;
        }
        InventoryEntry? selectedItemOpt = PlayerInventory.Instance.GetSelectedItem();

        if (!selectedItemOpt.HasValue)
        {
            Debug.Log("LogicalPortalController: Nenhum item selecionado no inventário do jogador.", this);
            return;
        }
        InventoryEntry itemToPlace = selectedItemOpt.Value;

        int targetSlotIndex = -1;
        if (filledSlots != null)
        {
            // Lógica para encontrar o primeiro slot vazio (simplificada, pode ser melhorada)
            for (int i = 0; i < filledSlots.Count; i++)
            {
                if (!filledSlots[i].HasValue)
                {
                    targetSlotIndex = i;
                    break;
                }
            }
        }

        if (targetSlotIndex == -1)
        {
            Debug.Log("LogicalPortalController: Todos os slots do desafio parecem estar preenchidos.", this);
            return;
        }

        InventoryEntry consumedEntry;
        if (PlayerInventory.Instance.ConsumeSelectedItem(out consumedEntry))
        {
            Debug.Log($"LogicalPortalController: Item '{consumedEntry.itemDefinition.Name}' consumido do inventário. Tentando colocar no slot {targetSlotIndex}.", this);

            EmitDepositActionEvent(consumedEntry);

            var eventPayload = new Dictionary<string, object>
            {
                { "consumedItemEntry", consumedEntry },
                { "targetSlotIndex", targetSlotIndex },
                { "challengeID", currentChallenge.challengeID }
            };

            if (EventManager.Instance != null)
            {
                EventManager.TriggerEvent(ActiveChallengeHandler.PlayerAttemptPlaceItemEvent, eventPayload);
            }
            else
            {
                Debug.LogError("LogicalPortalController: EventManager.Instance é nulo! Não é possível disparar PlayerAttemptPlaceItemEvent. DEVOLVENDO ITEM IMEDIATAMENTE.", this);
                // Devolução crítica se o evento não puder ser disparado e o item já foi consumido
                PlayerInventory.Instance.ForceAddItem(consumedEntry);
            }
        }
        else
        {
            Debug.LogWarning($"LogicalPortalController: Falha ao consumir o item '{itemToPlace.itemDefinition.Name}' do inventário.", this);
        }
    }

    private void EmitDepositActionEvent(InventoryEntry depositedItem)
    {
        string itemName = depositedItem.itemDefinition.Name;

        if (depositedItem.itemDefinition is TotemData && depositedItem.totem_IsTrue.HasValue)
        {
            bool totemState = depositedItem.totem_IsTrue.Value;
            itemName += totemState ? " preto" : " branco";
        }

        Dictionary<string, object> depositEventData = new Dictionary<string, object>
        {
            ["game_event_type"] = "action",
            ["game_event_description"] = "Depositou " + itemName,
            ["game_event_location"] = SceneManager.GetActiveScene().name,
            ["game_event_position"] = new Position(transform.position.x, transform.position.y),
            ["game_event_success"] = true
        };

        EventManager.TriggerEvent(GameStateManager.STRUCTURED_GAME_EVENT, depositEventData);
        Debug.Log($"[LogicalPortalController] Evento de depósito emitido: Depositou {itemName}");
    }

    // NOVO: Handler para o resultado da tentativa do desafio
    private void HandleChallengeAttemptResult(Dictionary<string, object> payload)
    {
        if (!payload.TryGetValue("wasSuccessful", out object successObj) || !(successObj is bool wasSuccessful))
        {
            Debug.LogError("LogicalPortalController: Payload inválido para ChallengeAttemptResultEvent (faltando 'wasSuccessful').", this);
            return;
        }

        EmitValidationAttemptEvent(wasSuccessful);

        if (wasSuccessful)
        {
            if (usePhysicalTotemLifecycle &&
                LogicalOperatorsTotemManager.Instance != null &&
                payload.TryGetValue("submittedItems", out object successItemsObj) &&
                successItemsObj is List<InventoryEntry?> successItems)
            {
                LogicalOperatorsTotemManager.Instance.RestoreSubmittedTotemsToOriginalPositions(successItems);
            }

            Debug.Log("LogicalPortalController: Notificado de tentativa de desafio BEM-SUCEDIDA.", this);
        }
        else // Tentativa falhou
        {
            Debug.Log("LogicalPortalController: Notificado de tentativa de desafio FALHOU.", this);
            if (usePhysicalTotemLifecycle &&
                LogicalOperatorsTotemManager.Instance != null &&
                payload.TryGetValue("submittedItems", out object droppedItemsObj) &&
                droppedItemsObj is List<InventoryEntry?> droppedItems)
            {
                Transform dropTarget = failureDropOrigin != null ? failureDropOrigin : transform;
                LogicalOperatorsTotemManager.Instance.DropSubmittedTotemsNear(dropTarget, droppedItems);
                return;
            }

            if (ActiveChallengeHandler.Instance?.CurrentChallenge?.returnItemsOnFail == true &&
                payload.TryGetValue("submittedItems", out object itemsObj) && itemsObj is List<InventoryEntry?> itemsToReturn)
            {
                Debug.Log($"LogicalPortalController: Tentando devolver {itemsToReturn.Count(i => i.HasValue)} itens ao inventário...", this);
                foreach (InventoryEntry? entryOpt in itemsToReturn)
                {
                    if (entryOpt.HasValue)
                    {
                        InventoryEntry entryToReturn = entryOpt.Value;
                        // Usamos ForceAddItem, que precisa ser robusto.
                        // A entryToReturn já tem o 'usesRemaining' após o consumo.
                        // Se o desejo é devolver com os usos *originais*, a lógica seria mais complexa.
                        bool returned = PlayerInventory.Instance.ForceAddItem(entryToReturn);
                        if (returned)
                        {
                            Debug.Log($"LogicalPortalController: Item '{entryToReturn.itemDefinition.Name}' devolvido ao inventário.", this);
                        }
                        else
                        {
                            Debug.LogWarning($"LogicalPortalController: Falha ao devolver item '{entryToReturn.itemDefinition.Name}' ao inventário (pode estar cheio). Item perdido?", this);
                            // Aqui você pode decidir o que fazer se a devolução falhar (dropar no chão, etc.)
                        }
                    }
                }
            }
            else
            {
                Debug.Log("LogicalPortalController: Falha no desafio, mas itens não serão devolvidos (configuração ou payload inválido).", this);
            }
        }
    }

    private void EmitValidationAttemptEvent(bool wasSuccessful)
    {
        string challengeName = "Logic Portal";

        if (ActiveChallengeHandler.Instance?.CurrentChallenge != null)
        {
            challengeName = ActiveChallengeHandler.Instance.CurrentChallenge.challengeID ?? "Logic Portal";
        }

        string gameStateDescription = wasSuccessful ?
            $"Validação da combinação no {challengeName} bem-sucedida" :
            $"Validação da combinação no {challengeName} falhou";

        Dictionary<string, object> tentativaEventData = new Dictionary<string, object>
        {
            ["game_event_type"] = "tentativa",
            ["game_event_description"] = gameStateDescription,
            ["game_event_location"] = SceneManager.GetActiveScene().name,
            ["game_event_position"] = new Position(transform.position.x, transform.position.y),
            ["game_event_success"] = wasSuccessful
        };

        EventManager.TriggerEvent(GameStateManager.STRUCTURED_GAME_EVENT, tentativaEventData);
        Debug.Log($"[LogicalPortalController] Evento de tentativa emitido: {gameStateDescription}");
    }
}
