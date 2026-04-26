using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// Regra de solução para um desafio de Negação (¬P / ~P).
/// Para que a negação resulte em verdadeiro, o totem submetido precisa ser falso.
/// </summary>
[CreateAssetMenu(fileName = "NegationSolution", menuName = "Challenges/Solution Rules/Negation")]
public class NegationSolutionRule : LogicalSolutionRule
{
    public override bool Evaluate(List<InventoryEntry?> submittedItems, List<ChallengeSlotData> requiredSlots)
    {
        if (submittedItems == null || requiredSlots == null)
        {
            Debug.LogError("NegationSolutionRule: As listas de itens ou slots são nulas.");
            return false;
        }

        if (requiredSlots.Count != 1)
        {
            Debug.LogError("NegationSolutionRule: A configuração do desafio é inválida. É necessário exatamente 1 slot para esta regra.");
            return false;
        }

        var actualSubmittedItems = submittedItems.Where(entry => entry.HasValue).Select(entry => entry.Value).ToList();

        if (actualSubmittedItems.Count != 1)
        {
            Debug.Log($"NegationSolutionRule: Falha - Número incorreto de itens. Esperado: 1, Recebido: {actualSubmittedItems.Count}");
            return false;
        }

        if (actualSubmittedItems[0].itemDefinition.Type != ItemType.Totem)
        {
            Debug.Log("NegationSolutionRule: Falha - O item submetido não é um Totem.");
            return false;
        }

        bool? originalValue = actualSubmittedItems[0].totem_IsTrue;
        if (!originalValue.HasValue)
        {
            Debug.Log("NegationSolutionRule: Falha - O totem submetido não possui estado lógico definido.");
            return false;
        }

        bool isCorrect = !originalValue.Value;

        if (isCorrect)
        {
            Debug.Log($"NegationSolutionRule: Sucesso! A condição '~{originalValue.Value}' é VÁLIDA.");
            return true;
        }

        Debug.Log($"NegationSolutionRule: Falha! A condição '~{originalValue.Value}' é INVÁLIDA.");
        return false;
    }
}
