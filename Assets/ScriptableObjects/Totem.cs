using UnityEngine;

public enum TotemType { Positive, Negative } 

[CreateAssetMenu(fileName = "NewTotem", menuName = "Items/Totem")]
public class TotemData : ScriptableObject
{
    public string totemName;
    public Sprite totemSprite;
    public TotemType type;
    [TextArea] public string description;
}