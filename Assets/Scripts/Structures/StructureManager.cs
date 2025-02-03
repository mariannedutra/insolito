using UnityEngine;

public class StructureManager : MonoBehaviour {
    public static StructureManager Instance;
    void Start()
    {
        Instance = this;
    }

    public void PlaceStructure(GameObject structurePrefab, Vector3 position) {
        Instantiate(structurePrefab, position, Quaternion.identity);
    }
}
