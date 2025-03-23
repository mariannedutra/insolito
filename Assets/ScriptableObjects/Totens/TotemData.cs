using UnityEngine;

[CreateAssetMenu(fileName = "NewTotem", menuName = "Items/Totem", order = 1)]
public class TotemData : ScriptableObject
{
    [Header("Display Settings")]
    [SerializeField] private string totemName;
    [TextArea(3, 5)] [SerializeField] private string description;
    
    [Header("Sprites")]
    [SerializeField] private Sprite trueTotemSprite;
    [SerializeField] private Sprite falseTotemSprite;

    // Propriedades públicas para acesso seguro
    public string TotemName => totemName;
    public string Description => description;
    public Sprite TrueSprite => trueTotemSprite;
    public Sprite FalseSprite => falseTotemSprite;
}