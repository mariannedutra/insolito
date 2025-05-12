// ChallengeUISlot.cs
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ChallengeUISlot : MonoBehaviour
{
    [Header("Referências do Slot")]
    [SerializeField] private Image itemIconImage;
    [SerializeField] private Image placeholderIconImage;
    [SerializeField] private TextMeshProUGUI slotIdentifierText;
    [SerializeField] private Image slotBackgroundImage;

    [Header("Cor de Fundo (cinza translúcido)")]
    [SerializeField] private Color backgroundColor = new Color(0.5f, 0.5f, 0.5f, 0.5f);

    private void Awake()
    {
        if (itemIconImage == null)
            Debug.LogError($"[{name}] itemIconImage não atribuído!", this);

        if (placeholderIconImage == null)
            Debug.LogWarning($"[{name}] placeholderIconImage não atribuído.", this);

        if (slotBackgroundImage != null)
            slotBackgroundImage.color = backgroundColor;
        else
            Debug.LogWarning($"[{name}] slotBackgroundImage não atribuído.", this);
    }

    /// <summary>
    /// Configura o slot: define identificador, ícone ou placeholder. O background permanece sempre a mesma cor.
    /// </summary>

    public void SetupSlot(ChallengeSlotData slotDefinition, InventoryEntry? filledEntry)
    {
        // Identificador
        if (slotIdentifierText != null)
        {
            slotIdentifierText.text = slotDefinition.slotIdentifier;
            slotIdentifierText.gameObject.SetActive(!string.IsNullOrEmpty(slotDefinition.slotIdentifier));
        }

        // Slot preenchido
        if (filledEntry.HasValue && filledEntry.Value.itemDefinition != null)
        {
            var itemDef = filledEntry.Value.itemDefinition;
            bool isTotemWithState = itemDef is TotemData && filledEntry.Value.totem_IsTrue.HasValue;

            if (itemIconImage != null)
            {
                // Passo 1: Garantir que o GameObject do ícone esteja ativo.
                // Se o GameObject do itemIconImage estiver desativado no Prefab ou por outro script,
                // apenas habilitar o componente Image não o tornará visível.
                // Adicione esta linha se suspeitar que o GameObject em si está inativo:
                if (!itemIconImage.gameObject.activeSelf)
                {
                    itemIconImage.gameObject.SetActive(true);
                    Debug.LogWarning($"[{name}] {itemIconImage.gameObject.name} estava inativo e foi ativado.");
                }

                itemIconImage.enabled = true; // Habilita o componente Image
                itemIconImage.color = Color.white; // Garante a cor original do sprite

                string spriteNameForDebug = "NENHUM";

                if (isTotemWithState)
                {
                    var totem = (TotemData)itemDef;
                    bool state = filledEntry.Value.totem_IsTrue.Value;
                    itemIconImage.sprite = state ? totem.UiIcon_TrueState : totem.UiIcon_FalseState;
                    if (itemIconImage.sprite != null) spriteNameForDebug = itemIconImage.sprite.name;
                    Debug.Log($"[{name}] Configurando slot com Totem. Estado: {state}. Sprite: {spriteNameForDebug}");
                }
                else
                {
                    itemIconImage.sprite = itemDef.Icon;
                    if (itemIconImage.sprite != null) spriteNameForDebug = itemIconImage.sprite.name;
                    Debug.Log($"[{name}] Configurando slot com Item Padrão. Sprite: {spriteNameForDebug}");
                }

                // Passo 2: Se, após a atribuição, o sprite for nulo, o ícone será desabilitado.
                // Esta é a causa mais provável do seu problema se os sprites não estiverem atribuídos no TotemData.
                if (itemIconImage.sprite == null)
                {
                    Debug.LogWarning($"[{name}] Sprite é NULO para o item '{itemDef.name}'. O itemIconImage será desabilitado.");
                    itemIconImage.enabled = false;
                }
            }
            else
            {
                Debug.LogError($"[{name}] itemIconImage não está atribuído no Inspector!", this);
            }

            // Esconder placeholder
            if (placeholderIconImage != null)
            {
                placeholderIconImage.gameObject.SetActive(false);
            }
        }
        // Slot vazio
        else
        {
            if (itemIconImage != null)
            {
                itemIconImage.sprite = null;
                itemIconImage.enabled = false; // Desabilita o ícone se o slot estiver vazio
            }

            if (placeholderIconImage != null)
            {
                if (slotDefinition.uiPlaceholderIcon != null)
                {
                    placeholderIconImage.sprite = slotDefinition.uiPlaceholderIcon;
                    placeholderIconImage.gameObject.SetActive(true);
                }
                else
                {
                    placeholderIconImage.gameObject.SetActive(false);
                }
            }
            Debug.Log($"[{name}] Configurando slot como VAZIO.");
        }
    }
}
