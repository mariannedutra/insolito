using UnityEngine;

public class RoomExit : MonoBehaviour
{
    [SerializeField] private RoomData destination;

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
            RoomManager.Instance.GoTo(destination);
    }
}
