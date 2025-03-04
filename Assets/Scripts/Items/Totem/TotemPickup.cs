using UnityEngine;

public class TotemPickup : MonoBehaviour
{
    private TotemController _controller;

    public void Initialize(TotemController controller)
    {
        _controller = controller;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            _controller.OnPickup();
        }
    }
}