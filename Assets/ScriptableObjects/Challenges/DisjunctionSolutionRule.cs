using UnityEngine;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Regra de solução para um desafio de disjunção (OU Lógico).
/// A regra é satisfeita se o número correto de totens for submetido
/// e pelo menos um deles for verdadeiro. A ordem não importa.
/// </summary>
[CreateAssetMenu(fileName = "NewDisjunctionSolution", menuName = "Challenges/Solution Rules/Disjunction")]
public class DisjunctionSolutionRule : LogicalSolutionRule
{
    /// <summary>
    /// Avalia a solução do jogador para a regra de disjunção.
    /// </summary>
    /// <param name="submittedItems">A lista de itens que o jogador colocou nos slots. Pode conter nulos.</param>
    /// <param name="requiredSlots">A configuração dos slots do desafio, usada para saber quantos itens são esperados.</param>
    /// <returns>True se a condição de disjunção for satisfeita, False caso contrário.</returns>
    public override bool Evaluate(List<InventoryEntry?> submittedItems, List<ChallengeSlotData> requiredSlots)
    {
        if (submittedItems == null || requiredSlots == null)
        {
            Debug.LogError("DisjunctionSolutionRule: As listas de itens ou slots são nulas.");
            return false;
        }

        // 1. Filtramos para obter apenas os itens que o jogador realmente inseriu (ignorando slots vazios).
        var actualSubmittedItems = submittedItems.Where(entry => entry.HasValue).Select(entry => entry.Value).ToList();

        // 2. Verificamos se a quantidade de itens inseridos é a mesma que o desafio exige.
        //    Para o desafio de disjunção, esperamos que todos os slots sejam preenchidos.
        if (actualSubmittedItems.Count != requiredSlots.Count)
        {
            Debug.Log($"DisjunctionSolutionRule: Falha - Número incorreto de itens. Esperado: {requiredSlots.Count}, Recebido: {actualSubmittedItems.Count}");
            return false;
        }
        
        // Se a contagem for zero, não há o que avaliar.
        if (actualSubmittedItems.Count == 0)
        {
             Debug.Log("DisjunctionSolutionRule: Nenhum item submetido.");
             return false;
        }

        // 3. Verificamos se todos os itens inseridos são realmente Totens.
        if (actualSubmittedItems.Any(item => item.itemDefinition.Type != ItemType.Totem))
        {
            Debug.Log("DisjunctionSolutionRule: Falha - Um dos itens submetidos não é um Totem.");
            return false;
        }

        // 4. Esta é a condição principal da Disjunção (OU):
        //    Verificamos se "qualquer" um dos totens submetidos tem o estado 'verdadeiro'.
        bool atLeastOneTrue = actualSubmittedItems.Any(item => item.totem_IsTrue.HasValue && item.totem_IsTrue.Value == true);

        if (atLeastOneTrue)
        {
            Debug.Log("DisjunctionSolutionRule: Sucesso! Pelo menos um totem verdadeiro foi encontrado.");
            return true;
        }
        else
        {
            Debug.Log("DisjunctionSolutionRule: Falha! Nenhum totem verdadeiro foi submetido.");
            return false;
        }
    }
}