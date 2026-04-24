using UnityEngine;

public static class TouchGameplayInput
{
    private static Vector2 movement;

    public static Vector2 Movement => movement;

    public static void SetMovement(Vector2 value)
    {
        movement = Vector2.ClampMagnitude(value, 1f);
    }

    public static void ClearMovement()
    {
        movement = Vector2.zero;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetState()
    {
        movement = Vector2.zero;
    }
}
