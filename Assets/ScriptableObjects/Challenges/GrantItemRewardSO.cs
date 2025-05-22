// GrantItemRewardSO.cs
using UnityEngine;

[CreateAssetMenu(fileName = "NewGrantItemReward", menuName = "Challenges/Rewards/Grant Item")]
public class GrantItemRewardSO : ChallengeReward
{
    [Header("Configuração da Recompensa de Item")]
    [Tooltip("O ScriptableObject do item a ser concedido.")]
    public ItemData itemToGrant;

    [Tooltip("Se o item for um Totem, este será seu estado lógico (Verdadeiro/Falso). Ignorado para outros tipos de item.")]
    public bool totemStateIsTruly = true; // Só relevante se itemToGrant for TotemData

    [Tooltip("Se o item a ser concedido for um totem, este estado (Verdadeiro/Falso) deve ser considerado?")]
    public bool specifyTotemState = true; // Por padrão, o estado do totem é especificado

    public override void GrantReward(PlayerController player)
    {
        if (itemToGrant == null)
        {
            Debug.LogError($"GrantItemRewardSO: Tentativa de conceder recompensa, mas 'itemToGrant' é nulo em '{this.name}'.", this);
            return;
        }

        if (PlayerInventory.Instance == null)
        {
            Debug.LogError($"GrantItemRewardSO: PlayerInventory.Instance é nulo. Não é possível conceder item '{itemToGrant.Name}'.", this);
            return;
        }

        bool added;
        if (itemToGrant is TotemData totemData && specifyTotemState)
        {
            added = PlayerInventory.Instance.AddTotemEntry(totemData, totemStateIsTruly);
        }
        else
        {
            added = PlayerInventory.Instance.AddItemEntry(itemToGrant);
        }

        if (added)
        {
            Debug.Log($"GrantItemRewardSO: Item '{itemToGrant.Name}' concedido ao jogador.");
            // Opcional: Disparar um evento de UI para notificar o jogador sobre o item recebido.
        }
        else
        {
            Debug.LogWarning($"GrantItemRewardSO: Falha ao conceder item '{itemToGrant.Name}' ao jogador (provavelmente inventário cheio ou duplicata não permitida).", this);
            // Considerar uma forma de lidar com isso (ex: dropar o item no chão)
        }
    }
}