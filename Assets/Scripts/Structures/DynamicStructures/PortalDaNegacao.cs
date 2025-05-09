// PortalDaNegacao.cs
using UnityEngine;
// using System.Collections.Generic; // Removido se EventManager não for usado aqui

public class PortalDaNegacao : MonoBehaviour, IInteractable
{
    [Header("Configurações do Portal")]
    [Tooltip("O jogador precisa pressionar uma tecla para interagir?")]
    [SerializeField] private bool requiresExplicitInteraction = true;

    // Opcional: Efeitos para a transformação
    // [SerializeField] private GameObject transformationEffectPrefab;
    // [SerializeField] private AudioClip transformationSound;
    // private AudioSource audioSource; // Descomente se for usar som

    // Propriedade da interface IInteractable
    public bool RequiresExplicitInteraction => requiresExplicitInteraction;

    private void Awake()
    {
        // Opcional: Obter AudioSource se for usar som
        // audioSource = GetComponent<AudioSource>();
        // if (audioSource == null && transformationSound != null)
        // {
        //     audioSource = gameObject.AddComponent<AudioSource>();
        // }
    }

    /// <summary>
    /// Método chamado quando o jogador interage com o portal.
    /// </summary>
    /// <param name="player">O PlayerController que iniciou a interação (pode ser usado para feedback específico do jogador ou outras lógicas).</param>
    public void Interact(PlayerController player)
    {
        if (PlayerInventory.Instance == null)
        {
            Debug.LogError("PortalDaNegacao: PlayerInventory.Instance é nulo. Interação falhou.", this);
            return;
        }

        Debug.Log($"PortalDaNegacao: Jogador '{player.name}' interagiu com '{gameObject.name}'.");

        InventoryEntry? selectedEntryOpt = PlayerInventory.Instance.GetSelectedItem();

        if (selectedEntryOpt.HasValue)
        {
            InventoryEntry selectedEntry = selectedEntryOpt.Value;

            // Verifica se o item selecionado é um totem e se tem um estado lógico definido
            if (selectedEntry.itemDefinition is TotemData totemData && selectedEntry.totem_IsTrue.HasValue)
            {
                Debug.Log($"PortalDaNegacao: Tentando inverter o totem selecionado: '{totemData.Name}', Estado Atual: {selectedEntry.totem_IsTrue.Value}.");

                bool inversionSuccess = PlayerInventory.Instance.InvertSelectedTotemValue();

                if (inversionSuccess)
                {
                    // O PlayerInventory.InvertSelectedTotemValue já loga o sucesso da inversão.
                    // O evento OnInventoryChanged no PlayerInventory notificará a UI para atualizar.
                    Debug.Log($"PortalDaNegacao: Inversão do totem '{totemData.Name}' solicitada com sucesso ao PlayerInventory.");

                    // Adicionar efeitos visuais ou sonoros para a transformação aqui
                    // Ex: if (transformationEffectPrefab != null) Instantiate(transformationEffectPrefab, transform.position, Quaternion.identity);
                    // Ex: if (audioSource != null && transformationSound != null) audioSource.PlayOneShot(transformationSound);

                    // Opcional: Disparar um evento específico do portal, se necessário para IA ou outros sistemas
                    // var eventData = new Dictionary<string, object>()
                    // {
                    //     {"portalGameObject", this.gameObject},
                    //     {"totemData", totemData},
                    //     // O novo valor já foi atualizado no inventário, pode ser obtido se necessário
                    // };
                    // EventManager.TriggerEvent("PortalDaNegacao_TotemInvertido", eventData);
                }
                else
                {
                    // PlayerInventory.InvertSelectedTotemValue() retorna false se não puder inverter
                    // (ex: item não é totem, ou regra de duplicatas impede).
                    // O PlayerInventory já deve ter logado o motivo.
                    Debug.LogWarning($"PortalDaNegacao: Falha ao inverter o totem '{totemData.Name}' via PlayerInventory. Verifique os logs do PlayerInventory.");
                    // Feedback para o jogador (ex: som de falha)
                }
            }
            else
            {
                Debug.Log("PortalDaNegacao: O item selecionado no inventário não é um totem com estado lógico válido para inversão.");
                // Feedback para o jogador: "Este item não pode ser usado aqui."
            }
        }
        else
        {
            Debug.Log("PortalDaNegacao: Nenhum item selecionado no inventário para interagir.");
            // Feedback para o jogador: "Selecione um totem em seu inventário primeiro."
        }
    }
}