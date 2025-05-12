// ChallengeUISlot.cs
using UnityEngine;
using UnityEngine.UI;    // Para Image
using System.Collections; // Para IEnumerator (Coroutines)
using TMPro;             // Para TextMeshProUGUI

public class ChallengeUISlot : MonoBehaviour
{
    [Header("Referências Internas do Slot")]
    [Tooltip("Imagem para exibir o ícone do item/totem colocado neste slot.")]
    [SerializeField] private Image itemIconImage;

    [Tooltip("Opcional: Imagem para exibir um ícone de placeholder quando o slot está vazio.")]
    [SerializeField] private Image placeholderIconImage;

    [Tooltip("Opcional: Texto para exibir um identificador ou label do slot (ex: P, Q).")]
    [SerializeField] private TextMeshProUGUI slotIdentifierText;

    [Tooltip("Imagem de fundo deste slot, usada para feedback de cor (estado do totem, falha).")]
    [SerializeField] private Image slotBackgroundFeedbackImage; // NOVO: Para cor de fundo e feedback

    [Header("Configuração de Cores de Feedback")]
    [SerializeField] private Color defaultBackgroundColor = Color.grey; // Cor quando um item não-totem está no slot, ou slot vazio sem placeholder
    [SerializeField] private Color emptyWithPlaceholderColor = new Color(0.8f, 0.8f, 0.8f, 0.5f); // Cor quando placeholder é visível
    [SerializeField] private Color trueTotemBackgroundColor = Color.black;
    [SerializeField] private Color falseTotemBackgroundColor = Color.white;
    [SerializeField] private Color failureFlashColor = Color.red;
    [SerializeField] private float feedbackFlashDuration = 0.5f;

    private Coroutine currentFeedbackCoroutine; // Para controlar a coroutine de piscar

    private void Awake()
    {
        // Validações iniciais
        if (itemIconImage == null) Debug.LogError($"ChallengeUISlot ('{gameObject.name}'): 'itemIconImage' não atribuído!", this);
        if (slotBackgroundFeedbackImage == null) Debug.LogWarning($"ChallengeUISlot ('{gameObject.name}'): 'slotBackgroundFeedbackImage' não atribuído. Feedbacks de cor de fundo não funcionarão.", this);
        // Placeholder e Identifier são opcionais
    }

    /// <summary>
    /// Configura a aparência deste slot da UI com base nos dados do desafio e se já foi preenchido.
    /// </summary>
    public void SetupSlot(ChallengeSlotData slotDefinition, InventoryEntry? filledEntry)
    {
        // Para qualquer feedback anterior que ainda possa estar rodando
        StopFeedbackCoroutine();

        // Configura o identificador do slot (se houver)
        if (slotIdentifierText != null)
        {
            slotIdentifierText.text = slotDefinition.slotIdentifier;
            slotIdentifierText.gameObject.SetActive(!string.IsNullOrEmpty(slotDefinition.slotIdentifier));
        }

        if (filledEntry.HasValue && filledEntry.Value.itemDefinition != null)
        {
            // --- Slot está PREENCHIDO ---
            ItemData itemInSlot = filledEntry.Value.itemDefinition;
            if (itemIconImage != null)
            {
                itemIconImage.sprite = itemInSlot.Icon;
                itemIconImage.enabled = true;
            }

            if (placeholderIconImage != null)
            {
                placeholderIconImage.gameObject.SetActive(false); // Esconde o placeholder
            }

            // Configura a cor de fundo do slot
            if (slotBackgroundFeedbackImage != null)
            {
                if (itemInSlot is TotemData && filledEntry.Value.totem_IsTrue.HasValue)
                {
                    slotBackgroundFeedbackImage.color = filledEntry.Value.totem_IsTrue.Value ? trueTotemBackgroundColor : falseTotemBackgroundColor;
                }
                else
                {
                    slotBackgroundFeedbackImage.color = defaultBackgroundColor; // Cor para itens genéricos preenchidos
                }
            }
        }
        else
        {
            // --- Slot está VAZIO ---
            if (itemIconImage != null)
            {
                itemIconImage.sprite = null; // Limpa o sprite
                itemIconImage.enabled = false; // Esconde o ícone do item
            }

            bool placeholderVisible = false;
            if (placeholderIconImage != null)
            {
                if (slotDefinition.uiPlaceholderIcon != null)
                {
                    placeholderIconImage.sprite = slotDefinition.uiPlaceholderIcon;
                    placeholderIconImage.gameObject.SetActive(true);
                    placeholderVisible = true;
                }
                else
                {
                    placeholderIconImage.gameObject.SetActive(false);
                }
            }
            
            // Define a cor de fundo para slot vazio
            if(slotBackgroundFeedbackImage != null)
            {
                slotBackgroundFeedbackImage.color = placeholderVisible ? emptyWithPlaceholderColor : defaultBackgroundColor;
            }
        }
    }

    /// <summary>
    /// Mostra um feedback visual de falha neste slot (ex: piscar a cor de fundo).
    /// </summary>
    public void ShowFailureFeedback()
    {
        if (slotBackgroundFeedbackImage != null && gameObject.activeInHierarchy) // Só pisca se estiver ativo
        {
            Debug.Log($"ChallengeUISlot '{slotIdentifierText?.text ?? gameObject.name}': Feedback de FALHA ativado.");
            StopFeedbackCoroutine(); // Para qualquer feedback anterior
            currentFeedbackCoroutine = StartCoroutine(FlashBackgroundColor(failureFlashColor, feedbackFlashDuration));
        }
    }
    
    private void StopFeedbackCoroutine()
    {
        if (currentFeedbackCoroutine != null)
        {
            StopCoroutine(currentFeedbackCoroutine);
            currentFeedbackCoroutine = null;
            // Idealmente, resetar a cor para o estado normal aqui,
            // mas SetupSlot já é chamado para redefinir a cor após falha e reset dos slots.
        }
    }

    private IEnumerator FlashBackgroundColor(Color flashColor, float duration)
    {
        if (slotBackgroundFeedbackImage == null) yield break;

        Color originalColor = slotBackgroundFeedbackImage.color; // Cor atual do fundo
        float flashHalfDuration = duration / 2f;
        if (flashHalfDuration <= 0) flashHalfDuration = 0.1f; // Evita divisão por zero ou duração inválida

        // Fade para a cor do flash
        float t = 0;
        while (t < 1.0f)
        {
            t += Time.deltaTime / flashHalfDuration;
            slotBackgroundFeedbackImage.color = Color.Lerp(originalColor, flashColor, t);
            yield return null;
        }
        slotBackgroundFeedbackImage.color = flashColor;

        // Fade de volta para a cor original
        t = 0;
        while (t < 1.0f)
        {
            t += Time.deltaTime / flashHalfDuration;
            slotBackgroundFeedbackImage.color = Color.Lerp(flashColor, originalColor, t);
            yield return null;
        }
        slotBackgroundFeedbackImage.color = originalColor;
        currentFeedbackCoroutine = null; // Marca a coroutine como concluída
    }
}