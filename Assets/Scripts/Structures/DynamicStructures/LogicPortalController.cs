// LogicalPortalController.cs
using UnityEngine;
using System.Collections.Generic; // Para Dictionary

public class LogicalPortalController : MonoBehaviour, IInteractable
{
    [Header("Configuração de Interação")]
    [Tooltip("O jogador precisa pressionar uma tecla para interagir explicitamente com este portal?")]
    [SerializeField] private bool requiresExplicitInteraction = true;

    // Opcional: Se este portal estiver ligado a um ChallengeActivationManager ou
    // a um desafio específico, você pode adicionar referências aqui.
    // Por enquanto, ele vai interagir com o desafio ativo no ActiveChallengeHandler.

    // Implementação da interface IInteractable
    public bool RequiresExplicitInteraction => requiresExplicitInteraction;

    public void Interact(PlayerController player)
    {
        // 1. Verificar se há um desafio ativo
        if (ActiveChallengeHandler.Instance == null || ActiveChallengeHandler.Instance.CurrentChallenge == null)
        {
            Debug.Log("LogicalPortalController: Nenhum desafio ativo para interagir.", this);
            // Opcional: Feedback ao jogador (ex: som de "bloqueado" ou mensagem)
            return;
        }

        LogicalChallengeData currentChallenge = ActiveChallengeHandler.Instance.CurrentChallenge;
        IReadOnlyList<InventoryEntry?> filledSlots = ActiveChallengeHandler.Instance.CurrentFilledSlots;

        // 2. Verificar se o jogador tem um item selecionado no inventário
        if (PlayerInventory.Instance == null)
        {
            Debug.LogError("LogicalPortalController: PlayerInventory.Instance é nulo!", this);
            return;
        }
        InventoryEntry? selectedItemOpt = PlayerInventory.Instance.GetSelectedItem();

        if (!selectedItemOpt.HasValue)
        {
            Debug.Log("LogicalPortalController: Nenhum item selecionado no inventário do jogador.", this);
            // Opcional: Feedback ao jogador (ex: "Selecione um item primeiro")
            return;
        }
        InventoryEntry itemToPlace = selectedItemOpt.Value;

        // 3. Determinar o próximo slot vazio para colocar o item
        // (Lógica simples: encontra o primeiro slot nulo/vazio)
        int targetSlotIndex = -1;
        if (filledSlots != null)
        {
            for (int i = 0; i < filledSlots.Count; i++)
            {
                if (!filledSlots[i].HasValue) // O slot está vazio
                {
                    // Validação adicional (opcional aqui, mas o ActiveChallengeHandler fará a validação final):
                    // Verificar se o itemToPlace.itemDefinition.Type corresponde ao currentChallenge.slots[i].expectedItemType
                    if (itemToPlace.itemDefinition.Type == currentChallenge.slots[i].expectedItemType)
                    {
                         targetSlotIndex = i;
                         break;
                    }
                    // Se o tipo não corresponder, continua procurando um slot compatível ou o próximo vazio.
                    // Uma lógica mais avançada poderia permitir ao jogador escolher o slot na UI.
                }
            }
             // Se não encontrou um slot vazio compatível por tipo, tenta o primeiro realmente vazio
            if(targetSlotIndex == -1){
                for (int i = 0; i < filledSlots.Count; i++) {
                    if (!filledSlots[i].HasValue) {
                        targetSlotIndex = i;
                        break;
                    }
                }
            }
        }


        if (targetSlotIndex == -1)
        {
            Debug.Log("LogicalPortalController: Todos os slots do desafio parecem estar preenchidos ou nenhum slot compatível encontrado.", this);
            // Opcional: Feedback ao jogador
            return;
        }

        // 4. Tentar consumir o item do inventário do jogador
        InventoryEntry consumedEntry; // Para receber os detalhes do item após o consumo
        if (PlayerInventory.Instance.ConsumeSelectedItem(out consumedEntry))
        {
            Debug.Log($"LogicalPortalController: Item '{consumedEntry.itemDefinition.Name}' consumido do inventário. Tentando colocar no slot {targetSlotIndex}.", this);

            // 5. Disparar evento para o ActiveChallengeHandler processar a colocação do item
            var eventPayload = new Dictionary<string, object>
            {
                { "consumedItemEntry", consumedEntry }, // A InventoryEntry como estava APÓS o consumo (com usesRemaining atualizado)
                { "targetSlotIndex", targetSlotIndex },
                { "challengeID", currentChallenge.challengeID } // ID do desafio atual para contexto
            };

            if (EventManager.Instance != null)
            {
                EventManager.TriggerEvent(ActiveChallengeHandler.PlayerAttemptPlaceItemEvent, eventPayload);
            }
            else
            {
                Debug.LogError("LogicalPortalController: EventManager.Instance é nulo! Não é possível disparar PlayerAttemptPlaceItemEvent.", this);
                // Se o evento não puder ser disparado, PRECISAMOS devolver o item ao inventário,
                // pois ele já foi consumido. Isso é uma situação de erro crítico.
                // Para simplificar agora, vamos apenas logar. Uma implementação robusta precisaria
                // de uma forma de reverter o consumo ou garantir que o evento seja sempre enviado.
            }
        }
        else
        {
            Debug.LogWarning($"LogicalPortalController: Falha ao consumir o item '{itemToPlace.itemDefinition.Name}' do inventário (talvez sem usos restantes, ou outro problema).", this);
            // Feedback ao jogador
        }
    }

    // Métodos para ouvir resultados do desafio (ChallengeAttemptFailed, ChallengeCompleted) virão depois
    // Ex: private void OnEnable() { EventManager.StartListening(ActiveChallengeHandler.ChallengeAttemptFailedEvent, HandleChallengeAttemptFailed); }
    // Ex: private void HandleChallengeAttemptFailed(Dictionary<string, object> payload) { /* Lógica para devolver itens */ }
}