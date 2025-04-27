using UnityEngine;

[CreateAssetMenu(fileName = "NewTotem", menuName = "Items/Totem", order = 1)]
public class TotemData : GameObjectData
{
    [Header("Sprites")]
    [SerializeField] private Sprite trueTotemSprite;
    [SerializeField] private Sprite falseTotemSprite;

    [SerializeField] private Sprite iconSprite;

    // Propriedades públicas para acesso seguro
    public Sprite TrueSprite => trueTotemSprite;
    public Sprite FalseSprite => falseTotemSprite;

    public Sprite Icon => iconSprite;
}