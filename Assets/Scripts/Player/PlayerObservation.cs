using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class PlayerObservation : MonoBehaviour
{
    [Header("Observation Settings")]
    [SerializeField] private float observationRadius = 3f;
    [SerializeField] private float fieldOfViewAngle = 360f;

    [Header("Layer for Overlap Detection")]
    [SerializeField] private LayerMask observableLayer;

    [Header("Tags Observáveis")]
    [SerializeField] private ObservationSettings observationConfig; // Referência ao ScriptableObject

    // Dicionário para armazenar quem está no campo de visão
    // Poderia ser <GameObject, bool> se você preferir
    private Dictionary<GameObject, bool> observedObjects = new Dictionary<GameObject, bool>();

    private PlayerController playerController;

    private void Start()
    {
        playerController = GetComponent<PlayerController>();
        if (playerController == null)
        {
            Debug.LogWarning("PlayerController não encontrado no mesmo GameObject.", this);
        }
    }

    private void Update()
    {
        // OverlapCircleAll para saber quais colliders estão perto
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, observationRadius, observableLayer);

        List<GameObject> currentFrameObjects = new List<GameObject>();

        foreach (Collider2D col in hits)
        {
            GameObject obj = col.gameObject;

            // 1) Verifica se a Tag do objeto está na nossa lista "observável"
            if (!IsInObservableTags(obj.tag))
                continue;

            // 2) Verifica se está dentro do cone de visão (se não for 360°)
            if (!IsInFieldOfView(obj.transform.position))
                continue;

            // Se passou nos filtros, adiciona na lista do frame
            currentFrameObjects.Add(obj);

            // Se não estava no dicionário, significa que entrou agora
            if (!observedObjects.ContainsKey(obj))
            {
                observedObjects[obj] = true;
                TriggerEnteredFOVEvent(obj);
            }
        }

        // Verificar quem saiu da visão
        var observedKeys = observedObjects.Keys.ToList();
        foreach (GameObject obj in observedKeys)
        {
            if (!currentFrameObjects.Contains(obj))
            {
                observedObjects.Remove(obj);
                TriggerExitedFOVEvent(obj);
            }
        }
    }

    private bool IsInFieldOfView(Vector2 targetPosition)
    {
        if (fieldOfViewAngle >= 360f)
            return true;

        // Se quiser usar a direção do playerController
        Vector2 playerDir = (playerController != null) 
            ? playerController.direction 
            : transform.up;
        Vector2 dirToTarget = (targetPosition - (Vector2)transform.position).normalized;

        float angle = Vector2.Angle(playerDir, dirToTarget);
        return angle <= (fieldOfViewAngle * 0.5f);
    }

    private bool IsInObservableTags(string objTag)
    {
        // Verifica se a tag está na lista do ScriptableObject
        if (observationConfig == null || observationConfig.observableTags == null)
            return false;

        return observationConfig.observableTags.Contains(objTag);
    }

    private void TriggerEnteredFOVEvent(GameObject obj)
    {

        // Exemplo de evento
        Dictionary<string, object> data = new Dictionary<string, object>()
        {
            {"observedObject", obj},
            {"objectPosition", obj.transform.position}
        };
        EventManager.TriggerEvent("ObjectEnteredFOV", data);
    }

    private void TriggerExitedFOVEvent(GameObject obj)
    {
        if (obj == null)
        {
            // O objeto já foi destruído, então não faz mais sentido acessar .name ou .transform
            return;
        }

        Dictionary<string, object> data = new Dictionary<string, object>()
        {
            {"observedObject", obj},
            {"objectPosition", obj.transform.position}
        };
        EventManager.TriggerEvent("ObjectExitedFOV", data);
    }

    private void OnDrawGizmosSelected()
    {
        // Desenha a área de observação
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, observationRadius);
    }
}
