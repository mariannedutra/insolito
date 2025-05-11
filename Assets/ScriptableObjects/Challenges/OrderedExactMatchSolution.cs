using UnityEngine;
using System.Collections.Generic;
using System.Linq; // Para Count()

[CreateAssetMenu(fileName = "NewOrderedExactMatchSolution", menuName = "Challenges/Solution Rules/Ordered Exact Match")]
public class OrderedExactMatchSolution : LogicalSolutionRule
{
    public override bool Evaluate(List<InventoryEntry?> submittedItems, List<ChallengeSlotData> requiredSlots)
    {
        if (submittedItems == null || requiredSlots == null)
        {
            Debug.LogError("OrderedExactMatchSolution: Listas de itens submetidos ou slots requeridos são nulas.");
            return false;
        }

        // Verifica se o número de itens submetidos corresponde ao número de slots requeridos
        // Para esta regra, todos os slots devem ser preenchidos.
        if (submittedItems.Count(entry => entry.HasValue) != requiredSlots.Count || submittedItems.Any(entry => !entry.HasValue))
        {
            // Diferente número de itens preenchidos do que slots, ou algum slot obrigatório ficou nulo.
            Debug.Log("OrderedExactMatchSolution: Falha - Nem todos os slots foram preenchidos ou número incorreto de itens.");
            return false;
        }
         // Se submittedItems puder ter tamanho diferente de requiredSlots e alguns slots puderem ser opcionais,
         // a lógica acima e o loop abaixo precisariam ser ajustados.
         // Por agora, assumimos que submittedItems.Count == requiredSlots.Count.
         if (submittedItems.Count != requiredSlots.Count) {
            Debug.LogWarning("OrderedExactMatchSolution: Contagem de itens submetidos não corresponde à contagem de slots requeridos. Isso pode indicar um problema na lógica de submissão.");
            return false;
         }


        for (int i = 0; i < requiredSlots.Count; i++)
        {
            ChallengeSlotData requiredSlot = requiredSlots[i];
            InventoryEntry? submittedEntryOpt = submittedItems[i];

            // Se um slot requerido não foi preenchido (não deveria acontecer com a checagem acima, mas por segurança)
            if (!submittedEntryOpt.HasValue)
            {
                Debug.Log($"OrderedExactMatchSolution: Falha no Slot {i} ('{requiredSlot.slotIdentifier}') - Nenhum item submetido.");
                return false; 
            }

            InventoryEntry submittedItem = submittedEntryOpt.Value;

            // 1. Verifica o tipo de item
            if (submittedItem.itemDefinition.Type != requiredSlot.expectedItemType)
            {
                Debug.Log($"OrderedExactMatchSolution: Falha no Slot {i} ('{requiredSlot.slotIdentifier}') - Tipo de item incorreto. Esperado: {requiredSlot.expectedItemType}, Recebido: {submittedItem.itemDefinition.Type}");
                return false;
            }

            // 2. Verifica se um item específico é requisitado
            if (requiredSlot.expectedSpecificItem != null && submittedItem.itemDefinition != requiredSlot.expectedSpecificItem)
            {
                Debug.Log($"OrderedExactMatchSolution: Falha no Slot {i} ('{requiredSlot.slotIdentifier}') - Item específico incorreto. Esperado: {requiredSlot.expectedSpecificItem.Name}, Recebido: {submittedItem.itemDefinition.Name}");
                return false;
            }

            // 3. Se for um totem e o estado específico for requisitado, verifica o estado
            if (requiredSlot.expectedItemType == ItemType.Totem && requiredSlot.requireSpecificTotemState)
            {
                if (!submittedItem.totem_IsTrue.HasValue || submittedItem.totem_IsTrue.Value != requiredSlot.expectedTotemStateIsTruly)
                {
                    Debug.Log($"OrderedExactMatchSolution: Falha no Slot {i} ('{requiredSlot.slotIdentifier}') - Estado do totem incorreto. Esperado: {requiredSlot.expectedTotemStateIsTruly}, Recebido: {submittedItem.totem_IsTrue?.ToString() ?? "NULO"}");
                    return false;
                }
            }
        }

        // Se todas as verificações passaram para todos os slots
        Debug.Log("OrderedExactMatchSolution: Sucesso - Todos os itens correspondem aos requisitos na ordem correta.");
        return true;
    }
}