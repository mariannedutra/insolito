using UnityEngine;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Regra de solução para um desafio de Modus Ponens (P → Q, P ⊢ ?).
/// A regra é satisfeita se o jogador submeter o item que representa a conclusão correta (Q)
/// no único slot disponível. As propriedades do item esperado (qual totem e seu estado)
/// são definidas diretamente no ChallengeSlotData no editor da Unity.
/// </summary>
[CreateAssetMenu(fileName = "ModusPonensSolution", menuName = "Challenges/Solution Rules/ModusPonens")]
public class ModusPonensSolutionRule : LogicalSolutionRule
{
    /// <summary>
    /// Avalia a solução do jogador para a regra Modus Ponens.
    /// </summary>
    /// <param name="submittedItems">A lista de itens que o jogador colocou (deve conter apenas 1 item).</param>
    /// <param name="playerSlots">A configuração dos slots do desafio (deve ter exatamente 1 slot).</param>
    /// <returns>True se a conclusão estiver correta, False caso contrário.</returns>
    public override bool Evaluate(List<InventoryEntry?> submittedItems, List<ChallengeSlotData> playerSlots)
    {
        if (submittedItems == null || playerSlots == null)
        {
            Debug.LogError("ModusPonensSolutionRule: As listas de itens submetidos ou slots do jogador são nulas.");
            return false;
        }

        // Esta regra exige exatamente 1 slot configurado.
        if (playerSlots.Count != 1)
        {
            Debug.LogError($"ModusPonensSolutionRule: Configuração inválida. São necessários exatamente 1 slot, mas {playerSlots.Count} foram encontrados.");
            return false;
        }
        
        // Verifica se o jogador preencheu exatamente 1 slot.
        if (submittedItems.Count(entry => entry.HasValue) != 1 || !submittedItems[0].HasValue)
        {
            Debug.Log("ModusPonensSolutionRule: Falha - É necessário submeter exatamente um item.");
            return false;
        }

        ChallengeSlotData requiredSlot = playerSlots[0];
        InventoryEntry submittedItem = submittedItems[0].Value;

        // 1. Verifica se o item específico (Totem Q) é requisitado e se corresponde.
        // Configure o "Expected Specific Item" no ChallengeSlotData para ser o Totem Q.
        if (requiredSlot.expectedSpecificItem != null && submittedItem.itemDefinition != requiredSlot.expectedSpecificItem)
        {
            Debug.Log($"ModusPonensSolutionRule: Falha - Item incorreto. Esperado: '{requiredSlot.expectedSpecificItem.Name}', Recebido: '{submittedItem.itemDefinition.Name}'.");
            return false;
        }
        // Se nenhum item específico for definido, podemos validar pelo tipo.
        else if (submittedItem.itemDefinition.Type != requiredSlot.expectedItemType)
        {
            Debug.Log($"ModusPonensSolutionRule: Falha - Tipo de item incorreto. Esperado: {requiredSlot.expectedItemType}, Recebido: {submittedItem.itemDefinition.Type}.");
            return false;
        }
        
        // 2. Se for um totem e um estado específico for requisitado, verifica o estado.
        // Para "Totem Q preto", marque "Require Specific Totem State" e deixe "Expected Totem State Is Truly" desmarcado (false).
        if (requiredSlot.expectedItemType == ItemType.Totem && requiredSlot.requireSpecificTotemState)
        {
            if (!submittedItem.totem_IsTrue.HasValue)
            {
                Debug.Log("ModusPonensSolutionRule: Falha - O totem submetido não possui um estado lógico (verdadeiro/falso) definido.");
                return false;
            }

            if (submittedItem.totem_IsTrue.Value != requiredSlot.expectedTotemStateIsTruly)
            {
                Debug.Log($"ModusPonensSolutionRule: Falha - Estado do totem incorreto. Esperado: {requiredSlot.expectedTotemStateIsTruly}, Recebido: {submittedItem.totem_IsTrue.Value}.");
                return false;
            }
        }

        // Se todas as verificações passaram, a solução está correta.
        Debug.Log("ModusPonensSolutionRule: Sucesso - A conclusão submetida está correta.");
        return true;
    }
}