using UnityEngine;
using System.Collections.Generic; 
public abstract class LogicalSolutionRule : ScriptableObject
{
    /// <summary>
    /// Avalia se os itens submetidos pelo jogador atendem aos requisitos dos slots do desafio.
    /// </summary>
    /// <param name="submittedItems">Lista de InventoryEntry? representando os itens nos slots, na ordem dos slots. Pode conter nulos para slots vazios.</param>
    /// <param name="requiredSlots">A lista de ChallengeSlotData que define os requisitos do desafio.</param>
    /// <returns>True se a solução for válida, False caso contrário.</returns>
    public abstract bool Evaluate(List<InventoryEntry?> submittedItems, List<ChallengeSlotData> requiredSlots);
}