
using UnityEngine;

[CreateAssetMenu(fileName = "GameObjectData", menuName = "GameSettings/GameObjectData")]
public class GameObjectData : ScriptableObject
{
    [Header("Game Object Settings")]
    [SerializeField] private string gameObjectName;
    [TextArea(3, 5)] [SerializeField] private string gameObjectSimpleDescription;

    public string Name => gameObjectName;
    public string Description => gameObjectSimpleDescription;
}