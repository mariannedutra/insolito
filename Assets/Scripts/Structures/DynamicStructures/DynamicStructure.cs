using UnityEngine;

public abstract class DynamicStructure : MonoBehaviour
{
    [SerializeField]
    protected bool isOpen = false;
    protected virtual void Start()
    {
        if (DynamicStructureManager.Instance != null)
        {
            DynamicStructureManager.Instance.RegisterStructure(this);
        }
    }

    public abstract void Interact();

    public virtual void Open()
    {
        if (!isOpen)
        {
            isOpen = true;
            Debug.Log($"{gameObject.name} foi aberta.");
        }
    }
    public virtual void Close()
    {
        if (isOpen)
        {
            isOpen = false;
            Debug.Log($"{gameObject.name} foi fechada.");
        }
    }
    public bool IsOpen()
    {
        return isOpen;
    }
}
