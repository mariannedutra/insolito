using UnityEngine;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Regra de solução para um desafio de Conjunção (E Lógico: A ∧ B).
/// A regra só é satisfeita se AMBAS as entradas forem verdadeiras.
/// V ∧ V (Verdadeiro)
/// Todas as outras combinações são falsas.
/// </summary>
[CreateAssetMenu(fileName = "NewConjunctionSolution", menuName = "Challenges/Solution Rules/Conjunction")]
public class ConjunctionSolutionRule : LogicalSolutionRule
{
    /// <summary>
    /// Avalia a solução do jogador para a regra de conjunção.
    /// </summary>
    /// <param name="submittedItems">A lista de itens que o jogador colocou nos slots.</param>
    /// <param name="requiredSlots">A configuração dos slots do desafio (deve ter exatamente 2 slots).</param>
    /// <returns>True se a condição de conjunção for satisfeita, False caso contrário.</returns>
    public override bool Evaluate(List<InventoryEntry?> submittedItems, List<ChallengeSlotData> requiredSlots)
    {
        // Validação inicial para garantir que as listas não são nulas.
        if (submittedItems == null || requiredSlots == null)
        {
            Debug.LogError("ConjunctionSolutionRule: As listas de itens ou slots são nulas.");
            return false;
        }

        // Um desafio de conjunção DEVE ter exatamente 2 slots.
        if (requiredSlots.Count != 2)
        {
            Debug.LogError("ConjunctionSolutionRule: A configuração do desafio é inválida. São necessários exatamente 2 slots para esta regra.");
            return false;
        }

        // 1. Filtramos para obter apenas os itens que o jogador realmente inseriu.
        var actualSubmittedItems = submittedItems.Where(entry => entry.HasValue).Select(entry => entry.Value).ToList();

        // 2. Verificamos se o jogador inseriu exatamente 2 itens.
        if (actualSubmittedItems.Count != 2)
        {
            Debug.Log($"ConjunctionSolutionRule: Falha - Número incorreto de itens. Esperado: 2, Recebido: {actualSubmittedItems.Count}");
            return false;
        }

        // 3. Garantimos que ambos os itens são Totens.
        if (actualSubmittedItems.Any(item => item.itemDefinition.Type != ItemType.Totem))
        {
            Debug.Log("ConjunctionSolutionRule: Falha - Um dos itens submetidos não é um Totem.");
            return false;
        }

        // 4. Extraímos os valores lógicos dos dois totens.
        bool? valueA_opt = actualSubmittedItems[0].totem_IsTrue;
        bool? valueB_opt = actualSubmittedItems[1].totem_IsTrue;

        if (!valueA_opt.HasValue || !valueB_opt.HasValue)
        {
            Debug.Log("ConjunctionSolutionRule: Falha - Um ou ambos os totens não possuem um estado lógico definido.");
            return false;
        }

        bool valueA = valueA_opt.Value;
        bool valueB = valueB_opt.Value;

        // 5. Avaliamos a lógica da Conjunção (A ∧ B).
        // A expressão é verdadeira se, e somente se, A e B forem ambos verdadeiros.
        bool isCorrect = (valueA && valueB);

        if (isCorrect)
        {
            Debug.Log($"ConjunctionSolutionRule: Sucesso! A condição '{valueA} ∧ {valueB}' é VÁLIDA.");
            return true;
        }
        else
        {
            Debug.Log($"ConjunctionSolutionRule: Falha! A condição '{valueA} ∧ {valueB}' é INVÁLIDA.");
            return false;
        }
    }
}