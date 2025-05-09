// InventoryEntry.cs
using UnityEngine;

[System.Serializable]
public struct InventoryEntry
{
    // O ScriptableObject que define o item (pode ser TotemData, KeyData, etc.)
    public ItemData itemDefinition;

    // Valor lógico, aplicável apenas se itemDefinition for um TotemData.
    // 'bool?' (nullable boolean) para que possa ser nulo para itens não-totens.
    public bool? totem_IsTrue;

    // Construtor para facilitar a criação de entradas de Totem
    public InventoryEntry(TotemData totemDef, bool isTrueValue)
    {
        this.itemDefinition = totemDef;
        this.totem_IsTrue = isTrueValue;
    }

    // Construtor para facilitar a criação de entradas de itens genéricos (não-totens)
    public InventoryEntry(ItemData genericItemDef)
    {
        // Validação para garantir que este construtor não seja usado indevidamente para totens
        if (genericItemDef is TotemData)
        {
            Debug.LogError("Para Totens, use o construtor que especifica o valor 'isTrue'. Esta entrada de totem não terá estado definido.");
            this.itemDefinition = genericItemDef;
            this.totem_IsTrue = null; // Estado indefinido
        }
        else
        {
            this.itemDefinition = genericItemDef;
            this.totem_IsTrue = null; // Não aplicável para itens não-totens
        }
    }
}