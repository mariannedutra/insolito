using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class GroundOfTruth : MonoBehaviour
{
    public enum LogicalOperator { AND, OR, NOT, IMPLIES, IFF }

    [Header("Prefab")]
    [SerializeField] private GameObject pressurePlatePrefab;

    [Header("Grid Settings")]
    [Tooltip("Distância horizontal e vertical do centro para cada placa")]
    [SerializeField] private Vector2 padding = new Vector2(1f, 1f);

    [Header("Configuração Lógica")]
    [SerializeField] private LogicalOperator operatorType;

    // Nomes dos eventos
    private const string PlateToggledEvent = "GroundOfTruthPlateToggled";
    private const string SuccessEvent = "GroundOfTruthSuccess";

    private List<PressurePlate> plates = new List<PressurePlate>();
    private List<PressurePlate> selected = new List<PressurePlate>();

    private int requiredCount => operatorType == LogicalOperator.NOT ? 1 : 2;

    private void Start()
    {
        Debug.Log($"[GOT] Iniciando GroundOfTruth com operador {operatorType} e necessidade de {requiredCount} placas.");
        GeneratePlates();
    }

    private void GeneratePlates()
    {
        var values = new List<bool> { true, true, false, false };
        Shuffle(values);

        Vector2 center = transform.position;
        Vector2[] offsets = {
            new Vector2(-padding.x,  padding.y),
            new Vector2( padding.x,  padding.y),
            new Vector2(-padding.x, -padding.y),
            new Vector2( padding.x, -padding.y)
        };

        for (int i = 0; i < 4; i++)
        {
            var spawnPos = new Vector3(
                center.x + offsets[i].x,
                center.y + offsets[i].y,
                -1f
            );

            var go = Instantiate(pressurePlatePrefab, spawnPos, Quaternion.identity, transform);
            var plate = go.GetComponent<PressurePlate>();
            plate.SetValue(values[i]);
            plate.OnPlateToggled += HandlePlateToggled;
            plates.Add(plate);

            Debug.Log($"[GOT] Placa gerada em {spawnPos:f2} com valor {(values[i] ? "V" : "F")}");
        }
    }

    private void HandlePlateToggled(PressurePlate plate)
    {
        if (plate.IsActive())
            selected.Add(plate);
        else
            selected.Remove(plate);

        Debug.Log(
            $"[GOT] PlateToggled → posição: {plate.transform.position:f2}, " +
            $"valor: {(plate.Value ? "V" : "F")}, selecionada: {plate.IsActive()}"
        );

        EventManager.TriggerEvent(PlateToggledEvent, new Dictionary<string, object>
        {
            { "position",   plate.transform.position },
            { "value",      plate.Value },
            { "isSelected", plate.IsActive() }
        });

        if (selected.Count == requiredCount)
            Evaluate();
    }

    private void Evaluate()
    {
        bool result = operatorType switch
        {
            LogicalOperator.AND => selected[0].Value && selected[1].Value,
            LogicalOperator.OR => selected[0].Value || selected[1].Value,
            LogicalOperator.IMPLIES => !selected[0].Value || selected[1].Value,
            LogicalOperator.IFF => selected[0].Value == selected[1].Value,
            LogicalOperator.NOT => !selected[0].Value,
            _ => false
        };

        if (result)
        {
            string msg = $"[GOT] Desafio '{operatorType}' RESOLVIDO com placas: " +
                         string.Join(", ", selected.ConvertAll(p => p.Value ? "V" : "F"));

            Debug.Log(msg);

            EventManager.TriggerEvent(SuccessEvent, new Dictionary<string, object>
            {
                { "operator", operatorType },
                { "message",  msg   },
                { "plates",   selected }
            });
        }
        else
        {
            Debug.Log($"[GOT] Tentativa incorreta para '{operatorType}'. Resetando seleções.");
            ResetSelection();
        }
    }

    private void ResetSelection()
    {
        foreach (var p in selected)
            p.Deactivate();
        selected.Clear();
    }

    private void Shuffle<T>(IList<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int rnd = Random.Range(0, i + 1);
            (list[i], list[rnd]) = (list[rnd], list[i]);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Vector2 center = transform.position;
        Vector2[] offsets = {
            new Vector2(-padding.x,  padding.y),
            new Vector2( padding.x,  padding.y),
            new Vector2(-padding.x, -padding.y),
            new Vector2( padding.x, -padding.y)
        };

        Gizmos.color = Color.yellow;
        foreach (var off in offsets)
            Gizmos.DrawWireSphere(center + off, 0.2f);
    }
}
