// ChallengeUISlot.cs
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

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
    [SerializeField] private Image slotBackgroundFeedbackImage;

    [Header("Configuração de Cores de Fundo do Slot")] // Renomeado para clareza
    [SerializeField] private Color defaultBackgroundColor = Color.grey;
    [SerializeField] private Color emptyWithPlaceholderColor = new Color(0.8f, 0.8f, 0.8f, 0.5f);
    [SerializeField] private Color trueTotemBackgroundColor = Color.black;
    [SerializeField] private Color falseTotemBackgroundColor = Color.white;

    [Header("Configuração de Feedback de Falha")] // Movido para seção própria
    [SerializeField] private Color failureFlashColor = Color.red;
    [SerializeField] private float feedbackFlashDuration = 0.5f;

    private Coroutine currentFeedbackCoroutine;
    // REMOVIDO: private Material iconMaterialInstance;

    private void Awake()
    {
        if (itemIconImage == null) Debug.LogError($"ChallengeUISlot ('{gameObject.name}'): 'itemIconImage' não atribuído!", this);
        // REMOVIDA: Lógica de instanciar material
        if (slotBackgroundFeedbackImage == null) Debug.LogWarning($"ChallengeUISlot ('{gameObject.name}'): 'slotBackgroundFeedbackImage' não atribuído. Feedbacks de cor de fundo não funcionarão.", this);
    }

    public void SetupSlot(ChallengeSlotData slotDefinition, InventoryEntry? filledEntry)
    {
        StopFeedbackCoroutine();

        if (slotIdentifierText != null)
        {
            slotIdentifierText.text = slotDefinition.slotIdentifier;
            slotIdentifierText.gameObject.SetActive(!string.IsNullOrEmpty(slotDefinition.slotIdentifier));
        }

        if (filledEntry.HasValue && filledEntry.Value.itemDefinition != null)
        {
            // --- Slot está PREENCHIDO ---
            ItemData itemInSlotDefinition = filledEntry.Value.itemDefinition;
            bool isTotemWithState = itemInSlotDefinition is TotemData && filledEntry.Value.totem_IsTrue.HasValue;

            if (itemIconImage != null)
            {
                itemIconImage.enabled = true;
                itemIconImage.color = Color.white; // Reset para cor padrão para exibir sprite original

                if (isTotemWithState)
                {
                    TotemData totemData = itemInSlotDefinition as TotemData;
                    bool totemState = filledEntry.Value.totem_IsTrue.Value;
                    itemIconImage.sprite = totemState ? totemData.UiIcon_TrueState : totemData.UiIcon_FalseState;
                }
                else
                {
                    itemIconImage.sprite = itemInSlotDefinition.Icon; // Ícone genérico para itens não-totens ou totens sem estado definido aqui
                }

                if (itemIconImage.sprite == null)
                {
                    // Fallback se o sprite específico (True/False/Genérico) não estiver definido
                    Debug.LogWarning($"ChallengeUISlot: Ícone nulo para o item '{itemInSlotDefinition.Name}' no estado apropriado. Escondendo ícone.", this);
                    itemIconImage.enabled = false;
                }
            }

            if (placeholderIconImage != null)
            {
                placeholderIconImage.gameObject.SetActive(false);
            }

            if (slotBackgroundFeedbackImage != null)
            {
                if (isTotemWithState)
                {
                    slotBackgroundFeedbackImage.color = filledEntry.Value.totem_IsTrue.Value ? trueTotemBackgroundColor : falseTotemBackgroundColor;
                }
                else
                {
                    slotBackgroundFeedbackImage.color = defaultBackgroundColor;
                }
            }
        }
        else
        {
            // --- Slot está VAZIO ---
            if (itemIconImage != null)
            {
                itemIconImage.sprite = null;
                itemIconImage.enabled = false;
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

            if(slotBackgroundFeedbackImage != null)
            {
                slotBackgroundFeedbackImage.color = placeholderVisible ? emptyWithPlaceholderColor : defaultBackgroundColor;
            }
        }
    }

    public void ShowFailureFeedback()
    {
        if (slotBackgroundFeedbackImage != null && gameObject.activeInHierarchy)
        {
            // Debug.Log($"ChallengeUISlot '{slotIdentifierText?.text ?? gameObject.name}': Feedback de FALHA ativado."); // Opcional
            StopFeedbackCoroutine();
            currentFeedbackCoroutine = StartCoroutine(FlashBackgroundColor(failureFlashColor, feedbackFlashDuration));
        }
    }

    private void StopFeedbackCoroutine()
    {
        if (currentFeedbackCoroutine != null)
        {
            StopCoroutine(currentFeedbackCoroutine);
            currentFeedbackCoroutine = null;
            // Nota: A cor original do background é restaurada pela SetupSlot ou pelo final da coroutine FlashBackgroundColor
        }
    }

    private IEnumerator FlashBackgroundColor(Color flashColor, float duration)
    {
        if (slotBackgroundFeedbackImage == null) yield break;

        Color originalColor = slotBackgroundFeedbackImage.color;
        float flashHalfDuration = duration / 2f;
        if (flashHalfDuration <= 0) flashHalfDuration = 0.1f;

        float t = 0;
        while (t < 1.0f) { t += Time.deltaTime / flashHalfDuration; slotBackgroundFeedbackImage.color = Color.Lerp(originalColor, flashColor, t); yield return null; }
        slotBackgroundFeedbackImage.color = flashColor;
        t = 0;
        while (t < 1.0f) { t += Time.deltaTime / flashHalfDuration; slotBackgroundFeedbackImage.color = Color.Lerp(flashColor, originalColor, t); yield return null; }
        slotBackgroundFeedbackImage.color = originalColor;
        currentFeedbackCoroutine = null;
    }
}