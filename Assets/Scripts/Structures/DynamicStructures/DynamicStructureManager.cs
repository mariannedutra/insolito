using UnityEngine;
using System.Collections.Generic;

public class DynamicStructureManager : Singleton<DynamicStructureManager>
{
    private List<DynamicStructure> dynamicStructures = new List<DynamicStructure>();

    protected override void Awake() {
        base.Awake();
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
