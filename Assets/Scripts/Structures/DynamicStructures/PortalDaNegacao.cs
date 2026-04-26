using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement; 

public class PortalDaNegacao : MonoBehaviour, IInteractable
{
    [Header("Configurações do Portal")]
    [Tooltip("O jogador precisa pressionar uma tecla para interagir?")]
    [SerializeField] private bool requiresExplicitInteraction = true;
    [Tooltip("Tambem interage uma vez quando o jogador entra na area do portal.")]
    [SerializeField] private bool interactOnProximity = true;

    public bool RequiresExplicitInteraction => requiresExplicitInteraction;
    private readonly HashSet<int> proximityPlayers = new HashSet<int>();

    private void OnDisable()
    {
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
        if (PlayerInventory.Instance == null)
        {
            Debug.LogError("PortalDaNegacao: PlayerInventory.Instance é nulo. Interação falhou.", this);
            return;
        }

        string playerName = player != null ? player.name : "desconhecido";
        Debug.Log($"PortalDaNegacao: Jogador '{playerName}' interagiu com '{gameObject.name}'.");

        InventoryEntry? selectedEntryOpt = PlayerInventory.Instance.GetSelectedItem();

        if (selectedEntryOpt.HasValue)
        {
            InventoryEntry selectedEntry = selectedEntryOpt.Value;

            if (selectedEntry.itemDefinition is TotemData totemData && selectedEntry.totem_IsTrue.HasValue)
            {
                bool originalValue = selectedEntry.totem_IsTrue.Value;
                string totemName = totemData.Name; 

                Debug.Log($"PortalDaNegacao: Tentando inverter o totem selecionado: '{totemName}', Estado Atual: {originalValue}.");

                bool inversionSuccess = PlayerInventory.Instance.InvertSelectedTotemValue();
                string gameStateDescription;

                if (inversionSuccess)
                {
                    bool newValue = !originalValue; // The new value after successful inversion
                    gameStateDescription = $"O totem {totemName} (valor: {originalValue}) foi invertido para {newValue}.";
                    Debug.Log($"PortalDaNegacao: Inversão do totem '{totemName}' solicitada com sucesso ao PlayerInventory. Novo valor: {newValue}");

                    // --- Dispatch GameState Event ---
                    var gameStateEventPayload = new Dictionary<string, object>
                    {
                        { "game_event_type", "tentativa" },
                        { "game_event_description", gameStateDescription },
                        { "game_event_location", SceneManager.GetActiveScene().name },
                        { "game_event_position", new Position(transform.position.x, transform.position.y) }, // Position of this portal
                        { "game_event_success", true }
                    };
                    EventManager.TriggerEvent(GameStateManager.STRUCTURED_GAME_EVENT, gameStateEventPayload);

            
                    // Original event dispatch
                    // var portalSpecificEventData = new Dictionary<string, object>()
                    // {
                    //     {"portalGameObject", this.gameObject},
                    //     {"totemData", totemData},
                    //     // The new value is reflected in the inventory now
                    // };
                    // EventManager.TriggerEvent("PortalDaNegacao_TotemInvertido", portalSpecificEventData);
                }
                else
                {
                    gameStateDescription = $"Tentativa de inverter o totem {totemName} (valor: {originalValue}) falhou.";
                    Debug.LogWarning($"PortalDaNegacao: Falha ao inverter o totem '{totemName}' via PlayerInventory.");

                    // --- Dispatch GameState Event for failed attempt ---
                    var gameStateEventPayload = new Dictionary<string, object>
                    {
                        { "game_event_type", "tentativa" },
                        { "game_event_description", gameStateDescription },
                        { "game_event_location", SceneManager.GetActiveScene().name },
                        { "game_event_position", new Position(transform.position.x, transform.position.y) }, // Position of this portal
                        { "game_event_success", false }
                    };
                    EventManager.TriggerEvent(GameStateManager.STRUCTURED_GAME_EVENT, gameStateEventPayload);
                }
            }
            else
            {
                Debug.Log("PortalDaNegacao: O item selecionado no inventário não é um totem com estado lógico válido para inversão.");
            }
        }
        else
        {
            Debug.Log("PortalDaNegacao: Nenhum item selecionado no inventário para interagir.");
        }
    }
}
