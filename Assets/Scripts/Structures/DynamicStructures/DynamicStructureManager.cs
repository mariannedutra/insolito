using UnityEngine;
using System.Collections.Generic;

public class DynamicStructureManager : MonoBehaviour
{
    public static DynamicStructureManager Instance { get; private set; }
    private List<DynamicStructure> dynamicStructures = new List<DynamicStructure>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            // Para que o gerenciador persista entre cenas:
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public void RegisterStructure(DynamicStructure ds)
    {
        if (!dynamicStructures.Contains(ds))
        {
            dynamicStructures.Add(ds);
        }
    }
    public void UnregisterStructure(DynamicStructure ds)
    {
        if (dynamicStructures.Contains(ds))
        {
            dynamicStructures.Remove(ds);
        }
    }

    public List<DynamicStructure> GetDynamicStructures() => dynamicStructures;

    public void ActivateAllStructures()
    {
        foreach (var ds in dynamicStructures)
        {
            ds.Activate();
        }
    }

        public void DeactivateAllStructures()
    {
        foreach (var ds in dynamicStructures)
        {
            ds.Deactivate();
        }
    }

}
