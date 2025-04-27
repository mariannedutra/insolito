using UnityEngine;

public class Alavanca : DynamicStructure
{
    [Header("Sprites da Alavanca")]
    // [SerializeField] private Sprite alavancaUpSprite;
    // [SerializeField] private Sprite alavancaDownSprite;

    private SpriteRenderer sr;

    protected override void Start()
    {
        base.Start();
        sr = GetComponent<SpriteRenderer>();
        // UpdateVisual();
    }

    public override void Interact(PlayerController player)
    {
        if (IsActive())
        {
            Deactivate();
        }
        else
        {
            Activate();
        }
    }

    public override void Activate()
    {
        base.Activate();
        // UpdateVisual();
        transform.eulerAngles = new Vector2(0, 180);
        Debug.Log("Alavanca ativada.");
    }

    public override void Deactivate()
    {
        base.Deactivate();
        // UpdateVisual();
        transform.eulerAngles = new Vector2(0, 0);
        Debug.Log("Alavanca desativada.");
    }

    // private void UpdateVisual()
    // {
    //     if (sr == null) sr = GetComponent<SpriteRenderer>();
    //     sr.sprite = IsActive() ? alavancaDownSprite : alavancaUpSprite;
    // }

    private void OnMouseDown()
    {
        if (!RequiresExplicitInteraction)
        {
            Interact(null);
        }
    }
}
