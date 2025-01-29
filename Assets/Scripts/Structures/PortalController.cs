using UnityEngine;

public class PortalController : MonoBehaviour
{
    public bool isOpen = false;
    public Sprite closedPortalSprite;
    public Sprite openPortalSprite;
    private SpriteRenderer sr;

    // Caso utilize totens
    public int totemsRequired = 1;
    private int currentTotemsInserted = 0;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        sr.sprite = closedPortalSprite;
    }

    public void InsertTotem()
    {
        currentTotemsInserted++;
        CheckPortalState();
    }
    private void CheckPortalState()
    {
        if(currentTotemsInserted >= totemsRequired)
        {
            OpenPortal();
        }
    }

    public void OpenPortal()
    {
        if (!isOpen)
        {
            isOpen = true;
            sr.sprite = openPortalSprite;
            Debug.Log("Portal opened!");
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(isOpen && other.CompareTag("Player"))
        {
            // Teleportar jogador para outra cena ou outra posição
            Debug.Log("Teleporting player...");
            // SceneManager.LoadScene("NextLevel");
            // ou
            // other.transform.position = somePosition;
        }
    }
}
