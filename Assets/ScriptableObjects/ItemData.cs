// ItemData.cs
using UnityEngine;

public abstract class ItemData : GameObjectData // Herda de GameObjectData
{
    [Header("Configurações Gerais do Item")]
    [SerializeField]
    private Sprite iconSprite; // Ícone para exibir na UI do inventário

    [SerializeField]
    private ItemType itemType = ItemType.None; // Tipo do item

    // Propriedade para acessar o ícone
    public Sprite Icon => iconSprite;

    // Propriedade para acessar o tipo do item
    public ItemType Type => itemType;

    // talvez implementar mais pra frente: public virtual void UseItem(PlayerController player) { }
}