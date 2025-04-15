using UnityEngine;

[CreateAssetMenu(fileName = "ObservationSettings", menuName = "GameSettings/ObservationSettings")]
public class ObservationSettings : ScriptableObject
{
    [Header("Lista de Tags Observáveis")]
    public string[] observableTags;
}
