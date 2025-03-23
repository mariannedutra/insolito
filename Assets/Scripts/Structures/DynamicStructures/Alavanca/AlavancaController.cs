using UnityEngine;

public class AlavancaController : MonoBehaviour
{
    public Sprite alavancaUpSprite;
    public Sprite alavancaDownSprite;
    private bool isAlavancaDown = false;
    private SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        sr.sprite = alavancaUpSprite;
    }

    public void AlavancaToggle()
    {
        isAlavancaDown = !isAlavancaDown;

        if(isAlavancaDown)
        {
            sr.sprite = alavancaDownSprite;
            OnAlavancaActivated();
        }
        else
        {
            sr.sprite = alavancaUpSprite;
            OnAlavancaDeactivated();
        }
    }

    public void OnMouseDown()
    {
        AlavancaToggle();
    }

    private void OnAlavancaActivated()
    {
        transform.eulerAngles = new Vector2(0, 180);
        Debug.Log("Lever activated. Execute your custom action here.");
    }

    private void OnAlavancaDeactivated()
    {
        transform.eulerAngles = new Vector2(0, 0);
        Debug.Log("Lever deactivated. Execute your custom action here.");
    }
}
