// ChallengeUISlot.cs
using UnityEngine;
using UnityEngine.UI; // Para Image
using TMPro; // Descomente se estiver usando TextMeshPro

public class ChallengeUISlot : MonoBehaviour
{
    [Header("Referências Internas do Slot")]
    [Tooltip("Imagem para exibir o ícone do item/totem colocado neste slot.")]
    [SerializeField] private Image itemIconImage;

    [Tooltip("Opcional: Imagem para exibir um ícone de placeholder quando o slot está vazio.")]
    [SerializeField] private Image placeholderIconImage; // Pode ser a mesma Image que itemIconImage, apenas trocando o sprite

    [Tooltip("Opcional: Texto para exibir um identificador ou label do slot (ex: P, Q).")]
    [SerializeField] private TextMeshProUGUI slotIdentifierText; // Use Text se não for TextMeshPro
    // [SerializeField] private Text slotIdentifierText;


    /// <summary>
    /// Configura a aparência deste slot da UI com base nos dados do desafio e se já foi preenchido.
    /// </summary>
    /// <param name="slotDefinition">Os dados que definem o que este slot espera.</param>
    /// <param name="filledEntry">O InventoryEntry do item que preenche este slot, ou null se estiver vazio.</param>
    public void SetupSlot(ChallengeSlotData slotDefinition, InventoryEntry? filledEntry)
    {
        // Configura o identificador do slot (se houver)
        if (slotIdentifierText != null)
        {
            slotIdentifierText.text = slotDefinition.slotIdentifier;
            slotIdentifierText.gameObject.SetActive(!string.IsNullOrEmpty(slotDefinition.slotIdentifier));
        }

        if (filledEntry.HasValue && filledEntry.Value.itemDefinition != null)
        {
            // Slot está PREENCHIDO
            ItemData itemInSlot = filledEntry.Value.itemDefinition;
            if (itemIconImage != null)
            {
                itemIconImage.sprite = itemInSlot.Icon; // Usa o ícone do ItemData
                itemIconImage.enabled = true;

                // Se for um totem com estado, você pode querer tingir o ícone ou o fundo do slot
                // Esta é uma personalização que pode ser adicionada depois.
                // Por exemplo, se itemIconImage fosse o fundo:
                // if (itemInSlot is TotemData totemData && filledEntry.Value.totem_IsTrue.HasValue) {
                //    itemIconImage.color = filledEntry.Value.totem_IsTrue.Value ? Color.black : Color.white; // Exemplo
                // } else {
                //    itemIconImage.color = Color.grey; // Cor padrão para outros itens preenchidos
                // }
            }

            if (placeholderIconImage != null)
            {
                placeholderIconImage.gameObject.SetActive(false); // Esconde o placeholder
            }
        }
        else
        {
            // Slot está VAZIO
            if (itemIconImage != null)
            {
                itemIconImage.enabled = false; // Esconde o ícone do item
                // itemIconImage.color = Color.clear; // Garante que o fundo fique limpo se for o mesmo Image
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
                    // Sem placeholder específico, pode esconder ou mostrar um genérico
                    placeholderIconImage.gameObject.SetActive(false);
                }
            }
        }
    }

    /// <summary>
    /// (A ser implementado depois) Mostra um feedback visual de falha neste slot.
    /// </summary>
    public void ShowFailureFeedback()
    {
        // Exemplo: Piscar a cor do fundo do slot para vermelho rapidamente
        Debug.Log($"ChallengeUISlot '{gameObject.name}': Mostrar feedback de falha.");
        // Implementar animação de piscar ou mudança de cor temporária
    }
}