using UnityEngine;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Solution rule for a Modus Ponens challenge (P -> Q, P |- ?).
/// The rule succeeds when the player submits the correct conclusion (Q)
/// in the single available slot. The expected item (which totem and state)
/// is configured on the ChallengeSlotData in the Unity editor.
/// </summary>
[CreateAssetMenu(fileName = "ModusPonensSolution", menuName = "Challenges/Solution Rules/ModusPonens")]
public class ModusPonensSolutionRule : LogicalSolutionRule
{
    /// <summary>
    /// Evaluates the player's submission for the Modus Ponens rule.
    /// </summary>
    /// <param name="submittedItems">List with exactly one entry representing the submitted item.</param>
    /// <param name="playerSlots">Challenge slot configuration (must contain exactly one slot).</param>
    /// <returns>True if the submitted conclusion is correct, false otherwise.</returns>
    public override bool Evaluate(List<InventoryEntry?> submittedItems, List<ChallengeSlotData> playerSlots)
    {
        if (submittedItems == null || playerSlots == null)
        {
            Debug.LogError("ModusPonensSolutionRule: submitted item list or player slot list is null.");
            return false;
        }

        if (playerSlots.Count != 1)
        {
            Debug.LogError($"ModusPonensSolutionRule: invalid setup. Expected 1 slot but found {playerSlots.Count}.");
            return false;
        }

        if (submittedItems.Count(entry => entry.HasValue) != 1 || !submittedItems[0].HasValue)
        {
            Debug.Log("ModusPonensSolutionRule: failure - exactly one item must be submitted.");
            return false;
        }

        ChallengeSlotData requiredSlot = playerSlots[0];
        InventoryEntry submittedItem = submittedItems[0].Value;

        if (requiredSlot.expectedSpecificItem != null && submittedItem.itemDefinition != requiredSlot.expectedSpecificItem)
        {
            Debug.Log($"ModusPonensSolutionRule: failure - wrong item. Expected '{requiredSlot.expectedSpecificItem.Name}', received '{submittedItem.itemDefinition.Name}'.");
            return false;
        }
        else if (submittedItem.itemDefinition.Type != requiredSlot.expectedItemType)
        {
            Debug.Log($"ModusPonensSolutionRule: failure - wrong item type. Expected {requiredSlot.expectedItemType}, received {submittedItem.itemDefinition.Type}.");
            return false;
        }

        if (requiredSlot.expectedItemType == ItemType.Totem && requiredSlot.requireSpecificTotemState)
        {
            if (!submittedItem.totem_IsTrue.HasValue)
            {
                Debug.Log("ModusPonensSolutionRule: failure - submitted totem is missing a logical state.");
                return false;
            }

            if (submittedItem.totem_IsTrue.Value != requiredSlot.expectedTotemStateIsTruly)
            {
                Debug.Log($"ModusPonensSolutionRule: failure - wrong totem state. Expected {requiredSlot.expectedTotemStateIsTruly}, received {submittedItem.totem_IsTrue.Value}.");
                return false;
            }
        }

        Debug.Log("ModusPonensSolutionRule: success - submitted conclusion is correct.");
        return true;
    }
}
