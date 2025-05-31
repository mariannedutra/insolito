using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using System;
using UnityEngine.SceneManagement;

// Certifique-se de que a struct Position esteja acessível.
// Se estiver em um namespace, adicione o using correspondente.
// Ex: using MyGame.EventData; (se Position estiver nesse namespace)
// Se Position.cs estiver na pasta Events/EventData e não tiver namespace,
// e PlayerObservation.cs estiver em uma pasta diferente mas no mesmo assembly,
// deve funcionar.

public class PlayerObservation : MonoBehaviour
{
    [Header("Observation Settings")]
    [Tooltip("Raio maior para a detecção inicial e evento de 'observacao'.")]
    [SerializeField] private float observationRadius = 6f;
    [Tooltip("Raio menor, dentro do observationRadius, para o evento de 'analise'.")]
    [SerializeField] private float analysisRadius = 3f;
    [SerializeField] private float fieldOfViewAngle = 360f;

    [Header("Layer for Overlap Detection")]
    [SerializeField] private LayerMask observableLayer;

    [Header("Tags Observáveis")]
    [SerializeField] private ObservationSettings observationConfig; // Supondo que ObservationSettings e GameObjectData existam e estejam configurados

    private PlayerController playerController;

    private Dictionary<GameObject, ObservationStateData> trackedObjects = new Dictionary<GameObject, ObservationStateData>();

    private struct ObservationStateData
    {
        public bool HasTriggeredAnalysisInCurrentProximity;
    }

    private void Start()
    {
        playerController = GetComponent<PlayerController>();
        if (playerController == null)
        {
            Debug.LogWarning("PlayerController não encontrado no mesmo GameObject.", this);
        }
        if (observationConfig == null)
        {
            Debug.LogError("ObservationSettings (observationConfig) não está atribuído no PlayerObservation.", this);
        }
        if (analysisRadius >= observationRadius)
        {
            Debug.LogWarning("AnalysisRadius deve ser menor que ObservationRadius para a lógica funcionar como esperado.", this);
        }
    }

    private void Update()
    {
        HashSet<GameObject> objectsInViewThisFrame = new HashSet<GameObject>();
        Collider2D[] hitsInObservationRadius = Physics2D.OverlapCircleAll(transform.position, observationRadius, observableLayer);

        foreach (Collider2D col in hitsInObservationRadius)
        {
            GameObject obj = col.gameObject;

            if (!IsValidTarget(obj))
                continue;

            objectsInViewThisFrame.Add(obj);
            GameObjectData genericData = null; 

            if (!trackedObjects.ContainsKey(obj))
            {
                genericData = GetGameObjectDataFromObserved(obj);
                if (genericData != null)
                {
                    FirePlayerObservationEvent(obj, genericData); // Modificado para novo formato
                }
                trackedObjects.Add(obj, new ObservationStateData { HasTriggeredAnalysisInCurrentProximity = false });
            }

            if (trackedObjects.TryGetValue(obj, out ObservationStateData currentState))
            {
                float distanceToObj = Vector2.Distance(transform.position, obj.transform.position);

                if (distanceToObj <= analysisRadius)
                {
                    if (!currentState.HasTriggeredAnalysisInCurrentProximity)
                    {
                        if (genericData == null) genericData = GetGameObjectDataFromObserved(obj);
                        
                        if (genericData != null)
                        {
                            FirePlayerAnalysisEvent(obj, genericData); // Modificado para novo formato
                            currentState.HasTriggeredAnalysisInCurrentProximity = true;
                            trackedObjects[obj] = currentState;
                        }
                    }
                }
                else
                {
                    if (currentState.HasTriggeredAnalysisInCurrentProximity)
                    {
                        currentState.HasTriggeredAnalysisInCurrentProximity = false;
                        trackedObjects[obj] = currentState;
                    }
                }
            }
        }

        List<GameObject> objectsThatLeftView = new List<GameObject>();
        foreach (var trackedObjectPair in trackedObjects)
        {
            if (!objectsInViewThisFrame.Contains(trackedObjectPair.Key))
            {
                objectsThatLeftView.Add(trackedObjectPair.Key);
            }
        }

        foreach (GameObject objThatLeft in objectsThatLeftView)
        {
            trackedObjects.Remove(objThatLeft);
        }
    }

    private bool IsValidTarget(GameObject obj)
    {
        if (observationConfig == null || !IsInObservableTags(obj.tag))
            return false;
        if (!IsInFieldOfView(obj.transform.position))
            return false;
        return true;
    }
    
    private bool IsInFieldOfView(Vector2 targetPosition)
    {
        if (fieldOfViewAngle >= 360f)
            return true;

        Vector2 playerDir = (playerController != null && playerController.direction.sqrMagnitude > 0.01f)
            ? playerController.direction.normalized
            : (Vector2)transform.up; // Use transform.up (2D forward) if PlayerController not moving or not available
        Vector2 dirToTarget = (targetPosition - (Vector2)transform.position).normalized;

        float angle = Vector2.Angle(playerDir, dirToTarget);
        return angle <= (fieldOfViewAngle * 0.5f);
    }

    private bool IsInObservableTags(string objTag)
    {
        return observationConfig.observableTags.Contains(objTag);
    }

    // Supondo que GameObjectData é uma classe ou struct que você tem definida
    // e que ItemController e ObservableObjectDataHolder a utilizam.
    // Se GameObjectData não existir, você precisará adaptar esta parte.
    private GameObjectData GetGameObjectDataFromObserved(GameObject obj)
    {
        GameObjectData data = null;
        ItemController itemCtrl = obj.GetComponent<ItemController>();
        if (itemCtrl != null && itemCtrl.ItemData != null)
        {
            data = itemCtrl.ItemData;
        }
        
        if (data == null)
        {
            ObservableObjectDataHolder dataHolder = obj.GetComponent<ObservableObjectDataHolder>();
            if (dataHolder != null && dataHolder.Data != null)
            {
                data = dataHolder.Data;
            }
        }
        if (data == null)
        {
            // Debug.LogWarning($"Não foi possível obter GameObjectData para {obj.name}", obj);
        }
        return data;
    }

    private void FirePlayerObservationEvent(GameObject obj, GameObjectData genericData)
    {
        // Os campos 'timestamp' e outros específicos do evento antigo podem ser mantidos
        // pois o LoggedEvent ainda os capturaria.
        // O GameStateManager só usará os campos que ele espera.
        
        Dictionary<string, object> payload = new Dictionary<string, object>()
        {
            { "game_event_type", "observacao" }, // Tipo de evento para GameEventData
            { "game_event_description", genericData.Description }, // Descrição para GameEventData
            { "game_event_location", SceneManager.GetActiveScene().name }, // Localização para GameEventData
            { "game_event_position", new Position(obj.transform.position.x, obj.transform.position.y) }, // Posição para GameEventData
            
            // Campos adicionais (opcionais, serão ignorados pelo GameEventData mas podem ser úteis para LoggedEvent)
            { "observed_object_name", obj.name },
            { "original_timestamp", DateTime.Now.ToString("o") } 
        };

        if (EventManager.Instance != null)
        {
            Debug.Log($"Disparando evento ESTRUTURADO de OBSERVACAO para {obj.name} via GameStateManager.STRUCTURED_GAME_EVENT");
            EventManager.TriggerEvent(GameStateManager.STRUCTURED_GAME_EVENT, payload);
        }
    }

    private void FirePlayerAnalysisEvent(GameObject obj, GameObjectData genericData)
    {
        Dictionary<string, object> payload = new Dictionary<string, object>()
        {
            { "game_event_type", "analise" }, // Tipo de evento para GameEventData
            { "game_event_description", genericData.AnalysisDescription }, // Descrição para GameEventData
            { "game_event_location", SceneManager.GetActiveScene().name }, // Localização para GameEventData
            { "game_event_position", new Position(obj.transform.position.x, obj.transform.position.y) }, // Posição para GameEventData

            // Campos adicionais (opcionais, serão ignorados pelo GameEventData mas podem ser úteis para LoggedEvent)
            { "analyzed_object_name", genericData.Name }, // Mantendo o nome original para possível uso no LoggedEvent
            { "original_timestamp", DateTime.Now.ToString("o") }
        };

        TotemController totemCtrl = obj.GetComponent<TotemController>();
        if (totemCtrl != null)
        {
            payload["isTotemTrue"] = totemCtrl.IsTrueInWorldState; // Campo específico do totem
        }
        
        if (EventManager.Instance != null)
        {
            Debug.Log($"Disparando evento ESTRUTURADO de ANALISE para {obj.name} via GameStateManager.STRUCTURED_GAME_EVENT");
            EventManager.TriggerEvent(GameStateManager.STRUCTURED_GAME_EVENT, payload);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, observationRadius);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, analysisRadius);

        if (fieldOfViewAngle < 360f) // FOV Gizmo
        {
            Vector2 playerDir = Application.isPlaying && playerController != null && playerController.direction.sqrMagnitude > 0.01f
                                ? playerController.direction.normalized
                                : (Vector2)transform.up; // Use transform.up (forward in 2D for a top-down view)
            
            Vector3 forwardV3 = new Vector3(playerDir.x, playerDir.y, 0); // Convert to Vector3 for rotation

            // Handles.color = new Color(0, 0, 1, 0.1f); // Use UnityEditor.Handles for a filled arc
            // Handles.DrawSolidArc(transform.position, Vector3.forward, Quaternion.AngleAxis(-fieldOfViewAngle / 2, Vector3.forward) * forwardV3, fieldOfViewAngle, observationRadius);
            
            // Fallback lines if Handles not preferred or for non-editor builds (though Gizmos are editor-only anyway)
            Gizmos.color = new Color(0, 0, 1, 0.5f);
            Vector3 leftBoundary = Quaternion.Euler(0, 0, fieldOfViewAngle / 2) * forwardV3 * observationRadius;
            Vector3 rightBoundary = Quaternion.Euler(0, 0, -fieldOfViewAngle / 2) * forwardV3 * observationRadius;
            Gizmos.DrawLine(transform.position, transform.position + leftBoundary);
            Gizmos.DrawLine(transform.position, transform.position + rightBoundary);
        }
    }

    // Adicione using UnityEditor; no topo do arquivo se for usar Handles
    #if UNITY_EDITOR
    void OnDrawGizmos() // OnDrawGizmosSelected só é chamado quando o objeto está selecionado
    {
        if (!Application.isPlaying && playerController == null) // Tenta pegar o PlayerController no editor se não estiver em play mode
        {
            // playerController = GetComponent<PlayerController>(); // Pode ser útil, mas arriscado fora de Start/Awake
        }
         // Se quiser que os gizmos do FOV apareçam mesmo sem selecionar, mova a lógica do FOV de OnDrawGizmosSelected para cá.
         // A lógica do Handles do FOV já está aqui implicitamente por causa do OnDrawGizmosSelected.
         // Para que funcione sempre, e não só ao selecionar, pode copiar a parte do FOV para cá.
    }
    #endif
}

// Definições Dummy para ObservationSettings, GameObjectData, ItemController, ObservableObjectDataHolder, TotemController
// Remova ou substitua pelas suas definições reais.
#if DUMMY_DEFINITIONS
public class ObservationSettings : ScriptableObject { public List<string> observableTags = new List<string>(); }
public class GameObjectData { public string Name; public string Description; public string AnalysisDescription; }
public class ItemController : MonoBehaviour { public GameObjectData ItemData; }
public class ObservableObjectDataHolder : MonoBehaviour { public GameObjectData Data; }
public class TotemController : MonoBehaviour { public bool IsTrueInWorldState; }
#endif

// Adicione `using UnityEditor;` no topo se for usar Handles nos Gizmos.
// Se `Position` estiver em um namespace, por exemplo `MyGame.Events`, adicione `using MyGame.Events;`