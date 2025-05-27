
using UnityEngine;

[CreateAssetMenu(fileName = "GameObjectData", menuName = "GameSettings/GameObjectData")]
public class GameObjectData : ScriptableObject
{
    [Header("Game Object Settings")]
    [SerializeField] private string gameObjectName;
    [TextArea(3, 5)][SerializeField] private string gameObjectSimpleDescription;
    [TextArea(3, 5)][SerializeField] private string gameObjectAnalysisDescription;

    public string Name => gameObjectName;
    public string Description => gameObjectSimpleDescription;
    public string AnalysisDescription => gameObjectAnalysisDescription;
}