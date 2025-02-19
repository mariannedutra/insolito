using UnityEngine;
using System.Collections.Generic;

public class DynamicStructureManager : MonoBehaviour
{
    // Singleton: garante que apenas uma instância exista
    public static DynamicStructureManager Instance { get; private set; }

    // Lista para armazenar todas as estruturas dinâmicas registradas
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

    public void OpenAllStructures()
    {
        foreach (var ds in dynamicStructures)
        {
            ds.Open();
        }
    }

        public void CloseAllStructures()
    {
        foreach (var ds in dynamicStructures)
        {
            ds.Close();
        }
    }

}
