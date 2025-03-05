using UnityEngine;

[CreateAssetMenu(fileName = "NewTotem", menuName = "Items/Totem")]
public class TotemData : ScriptableObject
{
    public string totemName;
    public Sprite trueTotemSprite;
    public Sprite falseTotemSprite;
    [TextArea] public string description;
}