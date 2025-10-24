using UnityEngine;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Regra de solução para um desafio de Bicondicional (Equivalência Lógica: A ⇔ B).
/// A regra é satisfeita se e somente se as duas entradas tiverem o mesmo valor lógico.
/// V ⇔ V (Verdadeiro)
/// F ⇔ F (Verdadeiro)
/// V ⇔ F (Falso)
/// F ⇔ V (Falso)
/// </summary>
[CreateAssetMenu(fileName = "BiconditionalSolution", menuName = "Challenges/Solution Rules/Biconditional")]
public class BiconditionalSolutionRule : LogicalSolutionRule
{
    /// <summary>
    /// Avalia a solução do jogador para a regra bicondicional.
    /// </summary>
    /// <param name="submittedItems">A lista de itens que o jogador colocou nos slots.</param>
    /// <param name="requiredSlots">A configuração dos slots do desafio (deve ter exatamente 2 slots).</param>
    /// <returns>True se a condição de equivalência for satisfeita, False caso contrário.</returns>
    public override bool Evaluate(List<InventoryEntry?> submittedItems, List<ChallengeSlotData> requiredSlots)
    {
        // Validação inicial para garantir que as listas não são nulas.
        if (submittedItems == null || requiredSlots == null)
        {
            Debug.LogError("BiconditionalSolutionRule: As listas de itens ou slots são nulas.");
            return false;
        }

        // Um desafio bicondicional DEVE ter exatamente 2 slots.
        if (requiredSlots.Count != 2)
        {
            Debug.LogError("BiconditionalSolutionRule: A configuração do desafio é inválida. São necessários exatamente 2 slots para esta regra.");
            return false;
        }

        // 1. Filtramos para obter apenas os itens que o jogador realmente inseriu.
        var actualSubmittedItems = submittedItems.Where(entry => entry.HasValue).Select(entry => entry.Value).ToList();

        // 2. Verificamos se o jogador inseriu exatamente 2 itens.
        if (actualSubmittedItems.Count != 2)
        {
            Debug.Log($"BiconditionalSolutionRule: Falha - Número incorreto de itens. Esperado: 2, Recebido: {actualSubmittedItems.Count}");
            return false;
        }

        // 3. Garantimos que ambos os itens são Totens.
        if (actualSubmittedItems.Any(item => item.itemDefinition.Type != ItemType.Totem))
        {
            Debug.Log("BiconditionalSolutionRule: Falha - Um dos itens submetidos não é um Totem.");
            return false;
        }

        // 4. Extraímos os valores lógicos dos dois totens.
        bool? valueA_opt = actualSubmittedItems[0].totem_IsTrue;
        bool? valueB_opt = actualSubmittedItems[1].totem_IsTrue;

        if (!valueA_opt.HasValue || !valueB_opt.HasValue)
        {
            Debug.Log("BiconditionalSolutionRule: Falha - Um ou ambos os totens não possuem um estado lógico definido.");
            return false;
        }

        bool valueA = valueA_opt.Value;
        bool valueB = valueB_opt.Value;

        // 5. Avaliamos a lógica bicondicional (A ⇔ B).
        // A forma mais simples de verificar a equivalência é comparar se os dois valores são iguais.
        bool isCorrect = (valueA == valueB);

        if (isCorrect)
        {
            Debug.Log($"BiconditionalSolutionRule: Sucesso! A condição '{valueA} ⇔ {valueB}' é VÁLIDA.");
            return true;
        }
        else
        {
            Debug.Log($"BiconditionalSolutionRule: Falha! A condição '{valueA} ⇔ {valueB}' é INVÁLIDA.");
            return false;
        }
    }
}