using UnityEngine;

public abstract class Portal : DynamicStructure
{
    // Método que encapsula a lógica de validação e abertura do portal.
    // Cada tipo de portal implementará sua própria verificação.
    public abstract void ValidateAndOpen();
    public override void Interact()
    {
        ValidateAndOpen();
    }
}
