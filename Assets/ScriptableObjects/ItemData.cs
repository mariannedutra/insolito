// ItemData.cs
using UnityEngine;

public abstract class ItemData : GameObjectData
{
    [Header("Configurações Gerais do Item")]
    [SerializeField]
    private Sprite iconSprite;

    [SerializeField]
    private ItemType itemType = ItemType.None;

    [Header("Configurações de Uso")]
    [Tooltip("Número máximo de vezes que este item pode ser usado. 0 ou negativo para usos infinitos.")]
    [SerializeField]
    private int maxUses = 1; // Padrão para uso único

    [Tooltip("Se o item deve ser destruído/removido do inventário após todos os usos.")]
    [SerializeField]
    private bool destroyOnMaxUses = true;

    public Sprite Icon => iconSprite;

    public ItemType Type => itemType;

    public int MaxUses => maxUses;
    public bool DestroyOnMaxUses => destroyOnMaxUses;
}