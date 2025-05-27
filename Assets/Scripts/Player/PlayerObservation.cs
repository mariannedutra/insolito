// Assets/Scripts/Player/PlayerObservation.cs
using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using System;
using UnityEngine.SceneManagement;

public class PlayerObservation : MonoBehaviour
{
    [Header("Observation Settings")]
    [Tooltip("Raio maior para a detecção inicial e evento de 'observacao'.")]
    [SerializeField] private float observationRadius = 5f; // Ex: Raio maior
    [Tooltip("Raio menor, dentro do observationRadius, para o evento de 'analise'.")]
    [SerializeField] private float analysisRadius = 2f;  // Ex: Raio menor
    [SerializeField] private float fieldOfViewAngle = 360f;

    [Header("Layer for Overlap Detection")]
    [SerializeField] private LayerMask observableLayer;

    [Header("Tags Observáveis")]
    [SerializeField] private ObservationSettings observationConfig;

    private PlayerController playerController;

    // Dicionário para rastrear o estado dos objetos
    private Dictionary<GameObject, ObservationStateData> trackedObjects = new Dictionary<GameObject, ObservationStateData>();

    private struct ObservationStateData
    {
        public bool HasTriggeredAnalysisInCurrentProximity;
        // Não precisamos de um flag para observacao aqui, pois ela dispara na primeira adição ao dicionário.
    }

    public const string PlayerObservedObjectEventName = "PlayerObservedObject";
    public const string PlayerAnalyzedObjectEventName = "PlayerAnalyzedObject";
    public const string LegacyObjectEnteredFOVEventName = "ObjectEnteredFOV";
    public const string LegacyObjectExitedFOVEventName = "ObjectExitedFOV";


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

            if (!IsValidTarget(obj)) // Combina verificação de tag e campo de visão
                continue;

            objectsInViewThisFrame.Add(obj);
            GameObjectData genericData = null; // Obter os dados do objeto uma vez, se necessário

            // Objeto acabou de entrar no raio de observação (mais longe)
            if (!trackedObjects.ContainsKey(obj))
            {
                FireLegacyObjectEnteredFOVEvent(obj); // Dispara o evento antigo

                genericData = GetGameObjectDataFromObserved(obj);
                if (genericData != null)
                {
                    FirePlayerObservationEvent(obj, genericData); // Dispara o novo evento "observacao"
                }
                trackedObjects.Add(obj, new ObservationStateData { HasTriggeredAnalysisInCurrentProximity = false });
            }

            // Verifica se objetos já rastreados entraram no raio de análise (mais perto)
            if (trackedObjects.TryGetValue(obj, out ObservationStateData currentState))
            {
                float distanceToObj = Vector2.Distance(transform.position, obj.transform.position);

                if (distanceToObj <= analysisRadius)
                {
                    if (!currentState.HasTriggeredAnalysisInCurrentProximity)
                    {
                        if (genericData == null) genericData = GetGameObjectDataFromObserved(obj); // Busca dados se ainda não buscou

                        if (genericData != null)
                        {
                            FirePlayerAnalysisEvent(obj, genericData); // Dispara o novo evento "analise"
                            currentState.HasTriggeredAnalysisInCurrentProximity = true;
                            trackedObjects[obj] = currentState; // Atualiza o estado no dicionário
                        }
                    }
                }
                else // Objeto está fora do raio de análise (mas dentro do raio de observação)
                {
                    if (currentState.HasTriggeredAnalysisInCurrentProximity)
                    {
                        // Reseta o flag se saiu do raio de análise, para poder disparar de novo se entrar
                        currentState.HasTriggeredAnalysisInCurrentProximity = false;
                        trackedObjects[obj] = currentState; // Atualiza o estado
                    }
                }
            }
        }

        // Lida com objetos que saíram completamente do raio de observação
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
            FireLegacyObjectExitedFOVEvent(objThatLeft); // Dispara o evento antigo de saída
            trackedObjects.Remove(objThatLeft);
        }
    }

    private bool IsValidTarget(GameObject obj)
    {
        if (observationConfig == null || !IsInObservableTags(obj.tag))
            return false;
        if (!IsInFieldOfView(obj.transform.position)) // Usa a posição do objeto para FOV
            return false;
        return true;
    }
    
    private bool IsInFieldOfView(Vector2 targetPosition)
    {
        if (fieldOfViewAngle >= 360f)
            return true;

        Vector2 playerDir = (playerController != null && playerController.direction.sqrMagnitude > 0.01f)
            ? playerController.direction.normalized
            : transform.up; // Default direction if player is still
        Vector2 dirToTarget = (targetPosition - (Vector2)transform.position).normalized;

        float angle = Vector2.Angle(playerDir, dirToTarget);
        return angle <= (fieldOfViewAngle * 0.5f);
    }

    private bool IsInObservableTags(string objTag)
    {
        // observationConfig já é verificado como não nulo em IsValidTarget
        return observationConfig.observableTags.Contains(objTag);
    }

    private GameObjectData GetGameObjectDataFromObserved(GameObject obj)
    {
        GameObjectData data = null;
        ItemController itemCtrl = obj.GetComponent<ItemController>();
        if (itemCtrl != null && itemCtrl.ItemData != null) // Usando a propriedade pública ItemData
        {
            data = itemCtrl.ItemData;
        }
        
        if (data == null) // Se não encontrou via ItemController, tenta o Holder genérico
        {
            ObservableObjectDataHolder dataHolder = obj.GetComponent<ObservableObjectDataHolder>();
            if (dataHolder != null && dataHolder.Data != null)
            {
                data = dataHolder.Data;
            }
        }
        return data;
    }

    private void FireLegacyObjectEnteredFOVEvent(GameObject obj)
    {
        Debug.Log($"LOG: (Legacy) objeto {obj.name} entrou na visão do Player.");
        Dictionary<string, object> payload = new Dictionary<string, object>()
        {
            {"observedObjectName", obj.name},
            {"objectPositionX", obj.transform.position.x},
            {"objectPositionY", obj.transform.position.y}
        };
        if (EventManager.Instance != null)
            EventManager.TriggerEvent(LegacyObjectEnteredFOVEventName, payload);
    }

    private void FireLegacyObjectExitedFOVEvent(GameObject obj)
    {
        if (obj == null) return;
        Debug.Log($"LOG: (Legacy) objeto {obj.name} saiu da visão!");
        Dictionary<string, object> payload = new Dictionary<string, object>()
        {
            {"observedObjectName", obj.name},
            {"objectPositionX", obj.transform.position.x},
            {"objectPositionY", obj.transform.position.y}
        };
        if (EventManager.Instance != null)
            EventManager.TriggerEvent(LegacyObjectExitedFOVEventName, payload);
    }

    private void FirePlayerObservationEvent(GameObject obj, GameObjectData genericData)
    {
        string timestamp = DateTime.Now.ToString("o");
        string location = SceneManager.GetActiveScene().name;
        Dictionary<string, float> position = new Dictionary<string, float>
        {
            { "x", obj.transform.position.x },
            { "y", obj.transform.position.y }
        };

        Dictionary<string, object> observacaoPayload = new Dictionary<string, object>()
        {
            { "type", "observacao" },
            { "timestamp", timestamp },
            { "description", genericData.Description },
            { "location", location },
            { "position", position }
        };
        if (EventManager.Instance != null)
        {
            Debug.Log($"Disparando PlayerObservedObjectEvent para {obj.name}");
            EventManager.TriggerEvent(PlayerObservedObjectEventName, observacaoPayload);
        }
    }

    private void FirePlayerAnalysisEvent(GameObject obj, GameObjectData genericData)
    {
        string analysisTimestamp = DateTime.Now.ToString("o");
        string location = SceneManager.GetActiveScene().name;
        Dictionary<string, float> position = new Dictionary<string, float>
        {
            { "x", obj.transform.position.x },
            { "y", obj.transform.position.y }
        };

        Dictionary<string, object> analisePayload = new Dictionary<string, object>()
        {
            { "type", "analise" },
            { "timestamp", analysisTimestamp },
            { "name", genericData.Name },
            { "description", genericData.AnalysisDescription },
            { "location", location },
            { "position", position }
        };

        TotemController totemCtrl = obj.GetComponent<TotemController>();
        if (totemCtrl != null)
        {
            analisePayload["isTotemTrue"] = totemCtrl.IsTrueInWorldState;
        }
        
        if (EventManager.Instance != null)
        {
            Debug.Log($"Disparando PlayerAnalyzedObjectEvent para {obj.name}");
            EventManager.TriggerEvent(PlayerAnalyzedObjectEventName, analisePayload);
        }
    }

    private void OnDrawGizmosSelected()
    {
        // Gizmo para o raio de observação (maior)
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, observationRadius);

        // Gizmo para o raio de análise (menor)
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, analysisRadius);

        // Gizmo para o campo de visão (se não for 360 graus)
        if (fieldOfViewAngle < 360f && playerController != null)
        {
            Gizmos.color = new Color(0, 0, 1, 0.1f); // Azul semi-transparente para FOV
             Vector2 playerDir = (playerController.direction.sqrMagnitude > 0.01f)
                ? playerController.direction.normalized
                : (Vector2)transform.up; // Default direction

            Vector3 forward = playerDir;
            // Desenha o FOV baseado no observationRadius para visualização
            Vector3 leftBoundary = Quaternion.Euler(0, 0, fieldOfViewAngle / 2) * forward * observationRadius;
            Vector3 rightBoundary = Quaternion.Euler(0, 0, -fieldOfViewAngle / 2) * forward * observationRadius;
            
            // Para desenhar um arco/cone, precisaríamos de mais pontos ou usar Handles.DrawSolidArc
            // Simplesmente desenhando as linhas de limite do FOV
            Gizmos.DrawLine(transform.position, transform.position + leftBoundary);
            Gizmos.DrawLine(transform.position, transform.position + rightBoundary);

        }
    }
}