using UnityEngine;

[CreateAssetMenu(fileName = "NewTotem", menuName = "Inventory/Totem")]
public class Totem : ScriptableObject
{
    public string totemName;
    public Sprite sprite;
    public int value;
    public bool isPositive; // True para preto/positivo, False para branco/negativo
    [TextArea] public string description;
}