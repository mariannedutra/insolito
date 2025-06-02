using UnityEngine;

/// <summary>
/// Um componente simples para associar um GameObjectData a um GameObject
/// que não seja necessariamente um Item, permitindo que ele seja observado
/// pelo PlayerObservation e gere eventos de observacao/analise.
/// </summary>
public class ObservableObjectDataHolder : MonoBehaviour
{
    [Tooltip("O ScriptableObject GameObjectData (ou derivado) associado a este objeto.")]
    [SerializeField] private GameObjectData data;

    /// <summary>
    /// O GameObjectData associado a este objeto.
    /// </summary>
    public GameObjectData Data => data;
}