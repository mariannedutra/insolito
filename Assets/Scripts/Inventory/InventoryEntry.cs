// InventoryEntry.cs
using UnityEngine;

[System.Serializable]
public struct InventoryEntry
{
    // O ScriptableObject que define o item (pode ser TotemData, KeyData, etc.)
    public ItemData itemDefinition;
    public bool? totem_IsTrue;
    public int usesRemaining;

    // Construtor para facilitar a criação de entradas de Totem
    public InventoryEntry(TotemData totemDef, bool isTrueValue)
    {
        this.itemDefinition = totemDef;
        this.totem_IsTrue = isTrueValue;
        this.usesRemaining = (totemDef.MaxUses <= 0) ? int.MaxValue : totemDef.MaxUses; // <=0 para infinito
    }

    // Construtor para facilitar a criação de entradas de itens genéricos (não-totens)
    public InventoryEntry(ItemData genericItemDef)
    {
        if (genericItemDef is TotemData)
        {
            Debug.LogError("Para Totens, use o construtor que especifica o valor 'isTrue'. Esta entrada de totem não terá estado ou usos definidos corretamente.");
            this.itemDefinition = genericItemDef;
            this.totem_IsTrue = null;
            this.usesRemaining = 1; // Default problemático, melhor evitar este caminho para totens
        }
        else
        {
            this.itemDefinition = genericItemDef;
            this.totem_IsTrue = null;
            // Inicializa os usos restantes com base no ItemData
            this.usesRemaining = (genericItemDef.MaxUses <= 0) ? int.MaxValue : genericItemDef.MaxUses; // <=0 para infinito
        }
    }
}