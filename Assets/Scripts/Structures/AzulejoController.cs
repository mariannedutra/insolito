using UnityEngine;
using UnityEngine.UI; 

public class AzulejoController : MonoBehaviour
{

    public string stamp = "";
    
    private SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        // Opcional: desenhar a estampa se for um TextMesh ou outro método
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player"))
        {
            Debug.Log("Player stepped on tile with stamp: " + stamp);
            TriggerAction();
        }
    }

    // só para testar
    void OnMouseDown()
    {
        Debug.Log("Tile clicked with stamp: " + stamp);
        TriggerAction();
    }

    private void TriggerAction()
    {
        StartCoroutine(ChangeColorRoutine());
    }

    private System.Collections.IEnumerator ChangeColorRoutine()
    {
        sr.color = Color.red;
        yield return new WaitForSeconds(1f);
        sr.color = Color.white;
    }
}
