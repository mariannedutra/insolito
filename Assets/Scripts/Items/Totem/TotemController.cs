using UnityEngine;

public class TotemController : ItemController
{
    [Header("Configuracao Especifica do Totem no Mundo")]
    [Tooltip("Define o estado logico (Verdadeiro/Falso) deste totem quando ele esta no mundo.")]
    [SerializeField] private bool isTrueInWorld = true;

    [Header("Rendering")]
    [SerializeField] private int worldSortingOrder = 10;

    public bool IsTrueInWorldState => isTrueInWorld;
    public TotemData TotemDefinition => SpecificTotemData;

    private TotemData SpecificTotemData => itemData as TotemData;

    protected override void Awake()
    {
        base.Awake();
        ApplySortingOrder();
    }

    private void OnValidate()
    {
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        ApplySortingOrder();
    }

    public void ConfigureRuntime(TotemData totemData, bool isTrueValue, bool explicitInteraction)
    {
        isTrueInWorld = isTrueValue;
        ConfigureRuntimeItem(totemData, explicitInteraction);
    }

    protected override void ConfigureItemAppearance()
    {
        if (SpecificTotemData == null)
        {
            if (itemData != null)
            {
                Debug.LogError($"TotemController ('{gameObject.name}'): O ItemData atribuido ('{itemData.Name}') nao e um TotemData. Use um ScriptableObject do tipo TotemData no campo 'Item Data'. Usando configuracao de aparencia base como fallback.", this);
                base.ConfigureItemAppearance();
            }
            else
            {
                Debug.LogError($"TotemController ('{gameObject.name}'): Nenhum ItemData (esperado TotemData) atribuido no campo 'Item Data'. O totem nao pode ser configurado corretamente.", this);
                gameObject.name = "Totem_Sem_ItemData";
                if (spriteRenderer != null)
                {
                    spriteRenderer.enabled = false;
                }
            }

            return;
        }

        if (spriteRenderer != null)
        {
            spriteRenderer.sprite = isTrueInWorld ? SpecificTotemData.TrueSprite : SpecificTotemData.FalseSprite;
            ApplySortingOrder();

            if (spriteRenderer.sprite == null)
            {
                Debug.LogWarning($"TotemController ('{gameObject.name}'): Sprite para o estado '{(isTrueInWorld ? "Verdadeiro" : "Falso")}' nao esta definido no TotemData '{SpecificTotemData.Name}'.", this);
            }
        }

        gameObject.name = $"Totem_{(isTrueInWorld ? "V" : "F")}_{SpecificTotemData.Name}";
    }

    protected override bool GetTotemStateFromWorld()
    {
        return isTrueInWorld;
    }

    private void ApplySortingOrder()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.sortingOrder = worldSortingOrder;
        }
    }
}
