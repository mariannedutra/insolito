using UnityEngine;

[System.Serializable]
public struct InventoryEntry
{
    // O ScriptableObject que contém nome e sprites do Totem
    public TotemData Data;

    // Valor lógico do Totem (true = Preto, false = Branco)
    public bool IsTrue;
}
