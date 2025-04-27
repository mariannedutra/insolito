using UnityEngine;

public interface IInteractable
{
    bool RequiresExplicitInteraction { get; }
    void Interact(PlayerController player);
}
