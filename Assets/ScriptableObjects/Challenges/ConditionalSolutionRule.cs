using UnityEngine;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Regra de solução para um desafio de Condicional (Implicação Lógica: A → B).
/// A regra é satisfeita se a combinação de valores lógicos for válida.
/// V → V (Verdadeiro)
/// F → V (Verdadeiro)
/// F → F (Verdadeiro)
/// V → F (Falso)
/// A ordem dos itens é crucial.
/// </summary>
[CreateAssetMenu(fileName = "ConditionalSolution", menuName = "Challenges/Solution Rules/Conditional")]
public class ConditionalSolutionRule : LogicalSolutionRule
{
    /// <summary>
    /// Avalia a solução do jogador para a regra condicional.
    /// </summary>
    /// <param name="submittedItems">A lista de itens que o jogador colocou. O primeiro é o antecedente, o segundo é o consequente.</param>
    /// <param name="requiredSlots">A configuração dos slots do desafio (deve ter exatamente 2 slots).</param>
    /// <returns>True se a condição for satisfeita, False caso contrário.</returns>
    public override bool Evaluate(List<InventoryEntry?> submittedItems, List<ChallengeSlotData> requiredSlots)
    {
        // Validação inicial para garantir que as listas não são nulas.
        if (submittedItems == null || requiredSlots == null)
        {
            Debug.LogError("ConditionalSolutionRule: As listas de itens ou slots são nulas.");
            return false;
        }

        // Um desafio condicional DEVE ter exatamente 2 slots.
        if (requiredSlots.Count != 2)
        {
            Debug.LogError("ConditionalSolutionRule: A configuração do desafio é inválida. São necessários exatamente 2 slots para esta regra.");
            return false;
        }

        // 1. Filtramos para obter apenas os itens que o jogador realmente inseriu.
        var actualSubmittedItems = submittedItems.Where(entry => entry.HasValue).Select(entry => entry.Value).ToList();

        // 2. Verificamos se o jogador inseriu exatamente 2 itens.
        if (actualSubmittedItems.Count != 2)
        {
            Debug.Log($"ConditionalSolutionRule: Falha - Número incorreto de itens. Esperado: 2, Recebido: {actualSubmittedItems.Count}");
            return false;
        }

        // 3. Garantimos que ambos os itens são Totens.
        if (actualSubmittedItems.Any(item => item.itemDefinition.Type != ItemType.Totem))
        {
            Debug.Log("ConditionalSolutionRule: Falha - Um dos itens submetidos não é um Totem.");
            return false;
        }

        // 4. Extraímos os valores lógicos. A ordem importa!
        // O primeiro item (índice 0) é o Antecedente (A).
        // O segundo item (índice 1) é o Consequente (B).
        bool? antecedentValue = actualSubmittedItems[0].totem_IsTrue;
        bool? consequentValue = actualSubmittedItems[1].totem_IsTrue;

        if (!antecedentValue.HasValue || !consequentValue.HasValue)
        {
            Debug.Log("ConditionalSolutionRule: Falha - Um ou ambos os totens não possuem um estado lógico (verdadeiro/falso) definido.");
            return false;
        }

        bool antecedent = antecedentValue.Value; // Valor de A
        bool consequent = consequentValue.Value; // Valor de B

        // 5. Avaliamos a lógica condicional (A → B).
        // A expressão "A → B" é logicamente equivalente a "(NÃO A) OU B".
        // Esta expressão só é falsa quando A é verdadeiro e B é falso.
        bool isCorrect = !antecedent || consequent;

        if (isCorrect)
        {
            Debug.Log($"ConditionalSolutionRule: Sucesso! A condição '{antecedent} → {consequent}' é VÁLIDA.");
            return true;
        }
        else
        {
            Debug.Log($"ConditionalSolutionRule: Falha! A condição '{antecedent} → {consequent}' é INVÁLIDA.");
            return false;
        }
    }
}