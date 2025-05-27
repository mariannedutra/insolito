using UnityEngine;

public class TotemController : ItemController
{
    [Header("Configuração Específica do Totem no Mundo")]
    [Tooltip("Define o estado lógico (Verdadeiro/Falso) deste totem quando ele está no mundo.")]
    [SerializeField] private bool isTrueInWorld = true;

    public bool IsTrueInWorldState => isTrueInWorld;
    private TotemData SpecificTotemData
    {
        get { return itemData as TotemData; }
    }
    protected override void ConfigureItemAppearance()
    {
        // Primeiro, valida se o itemData atribuído é realmente um TotemData.
        if (SpecificTotemData == null)
        {
            if (itemData != null) // itemData foi atribuído, mas não é do tipo TotemData
            {
                Debug.LogError($"TotemController ('{gameObject.name}'): O ItemData atribuído ('{itemData.Name}') não é um TotemData. Por favor, atribua um ScriptableObject do tipo TotemData no campo 'Item Data'. Usando configuração de aparência base como fallback.", this);
                base.ConfigureItemAppearance(); // Chama a configuração da classe base
            }
            else // Nenhum ItemData foi atribuído no Inspector
            {
                Debug.LogError($"TotemController ('{gameObject.name}'): Nenhum ItemData (esperado TotemData) atribuído no campo 'Item Data'! O totem não pode ser configurado corretamente.", this);
                gameObject.name = "Totem_Sem_ItemData";
                if (spriteRenderer != null) spriteRenderer.enabled = false;
            }
            return;
        }

        if (spriteRenderer != null)
        {
            spriteRenderer.sprite = isTrueInWorld ? SpecificTotemData.TrueSprite : SpecificTotemData.FalseSprite;

            // Validação do sprite (opcional, mas útil para debug)
            if (spriteRenderer.sprite == null)
            {
                Debug.LogWarning($"TotemController ('{gameObject.name}'): Sprite para o estado '{(isTrueInWorld ? "Verdadeiro" : "Falso")}' não está definido no TotemData '{SpecificTotemData.Name}'.", this);
            }
        }

        // Define o nome do GameObject para fácil identificação na hierarquia
        gameObject.name = $"Totem_{(isTrueInWorld ? "V" : "F")}_{SpecificTotemData.Name}";
    }

    /// <summary>
    /// Sobrescreve o método da classe base para fornecer o estado lógico (Verdadeiro/Falso)
    /// deste totem específico no mundo. A lógica de coleta da classe base usará isso.
    /// </summary>
    /// <returns>O estado lógico (true ou false) do totem no mundo.</returns>
    protected override bool GetTotemStateFromWorld()
    {
        return isTrueInWorld;
    }
}