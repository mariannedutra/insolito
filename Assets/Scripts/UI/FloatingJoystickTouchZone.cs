using UnityEngine;
using UnityEngine.EventSystems;

public class FloatingJoystickTouchZone : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    private TouchGameplayOverlay owner;
    private int activePointerId = int.MinValue;

    public void Configure(TouchGameplayOverlay overlay)
    {
        owner = overlay;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (owner == null || activePointerId != int.MinValue)
        {
            return;
        }

        activePointerId = eventData.pointerId;
        owner.BeginJoystick(eventData.position);
        owner.MoveJoystick(eventData.position);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (owner == null || eventData.pointerId != activePointerId)
        {
            return;
        }

        owner.MoveJoystick(eventData.position);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (owner == null || eventData.pointerId != activePointerId)
        {
            return;
        }

        activePointerId = int.MinValue;
        owner.EndJoystick();
    }

    private void OnDisable()
    {
        activePointerId = int.MinValue;
        owner?.EndJoystick();
    }
}
