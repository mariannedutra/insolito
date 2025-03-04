using UnityEngine;

public enum TotemType { True, False } 

[CreateAssetMenu(fileName = "NewTotem", menuName = "Items/Totem")]
public class TotemData : ScriptableObject
{
    public string totemName;
    public Sprite totemSprite;
    public TotemType type;
    [TextArea] public string description;
}