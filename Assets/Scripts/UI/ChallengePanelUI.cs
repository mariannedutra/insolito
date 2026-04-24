// ChallengePanelUI.cs
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;

public class ChallengePanelUI : MonoBehaviour
{
    [Header("Referências da UI do Painel")]
    [SerializeField] private TextMeshProUGUI challengeDescriptionText;
    [Tooltip("O GameObject Transform que atuará como pai/container para os elementos da fórmula. Idealmente, com um HorizontalLayoutGroup.")]
    [SerializeField] private Transform formulaElementsContainer;

    [Header("Prefabs para Elementos da Fórmula")]
    [Tooltip("Prefab para um slot interativo do jogador (deve ter o script ChallengeUISlot).")]
    [SerializeField] private GameObject playerInputSlotPrefab;
    [Tooltip("Prefab para exibir um ícone fixo (operador, parêntese, item já dado). Deve ter um componente Image.")]
    [SerializeField] private GameObject fixedIconDisplayPrefab;
    [Tooltip("Prefab para exibir texto simples na fórmula. Deve ter um componente TextMeshProUGUI.")]
    [SerializeField] private GameObject textDisplayPrefab;

    [Header("Configuração de Feedback Visual no Painel")]
    [SerializeField] private Color successColor = Color.green;
    [SerializeField] private Color failureColor = Color.red;
    [SerializeField] private float feedbackFlashDuration = 0.5f;
    [SerializeField] private Image panelBackgroundImage; // Opcional: Imagem de fundo do painel para piscar

    // Rastreamento interno
    private LogicalChallengeData currentChallengeDataRef;
    private List<GameObject> instantiatedFormulaElements = new List<GameObject>();
    private Dictionary<int, ChallengeUISlot> playerSlotIndexToUIScriptMap = new Dictionary<int, ChallengeUISlot>();

    private void Awake()
    {
        if (challengeDescriptionText == null) Debug.LogError("ChallengePanelUI: 'challengeDescriptionText' não atribuído!", this);
        if (formulaElementsContainer == null) Debug.LogError("ChallengePanelUI: 'formulaElementsContainer' não atribuído!", this);
        if (playerInputSlotPrefab == null || playerInputSlotPrefab.GetComponent<ChallengeUISlot>() == null)
            Debug.LogError("ChallengePanelUI: 'playerInputSlotPrefab' não atribuído ou não contém 'ChallengeUISlot'!", this);
        if (fixedIconDisplayPrefab == null || fixedIconDisplayPrefab.GetComponent<Image>() == null)
            Debug.LogError("ChallengePanelUI: 'fixedIconDisplayPrefab' não atribuído ou não contém componente Image!", this);
        if (textDisplayPrefab == null || textDisplayPrefab.GetComponent<TextMeshProUGUI>() == null)
            Debug.LogError("ChallengePanelUI: 'textDisplayPrefab' não atribuído ou não contém TextMeshProUGUI!", this);
        if (panelBackgroundImage == null)
            Debug.LogWarning("ChallengePanelUI: 'panelBackgroundImage' não atribuído. Feedback de piscar não funcionará.", this);
    }

    private void OnEnable()
    {
        if (EventManager.Instance != null)
        {
            EventManager.StartListening(ActiveChallengeHandler.ChallengeUIDataReadyEvent, HandleChallengeUIDataReady);
            EventManager.StartListening(ActiveChallengeHandler.ChallengeSlotUpdatedEvent, HandleChallengeSlotUpdated);
            EventManager.StartListening(ActiveChallengeHandler.ChallengeAttemptResultEvent, HandleChallengeAttemptResult);
        }

        if (ActiveChallengeHandler.Instance?.CurrentChallenge != null)
        {
            var eventData = new Dictionary<string, object> {
                { "challengeData", ActiveChallengeHandler.Instance.CurrentChallenge },
                { "filledSlotsData", ActiveChallengeHandler.Instance.CurrentFilledSlots ?? new List<InventoryEntry?>(new InventoryEntry?[ActiveChallengeHandler.Instance.CurrentChallenge.playerSlots.Count]) }
            };
            HandleChallengeUIDataReady(eventData);
        }
        else ClearFormulaDisplay();
    }

    private void OnDisable()
    {
        if (EventManager.Instance != null)
        {
            EventManager.StopListening(ActiveChallengeHandler.ChallengeUIDataReadyEvent, HandleChallengeUIDataReady);
            EventManager.StopListening(ActiveChallengeHandler.ChallengeSlotUpdatedEvent, HandleChallengeSlotUpdated);
            EventManager.StopListening(ActiveChallengeHandler.ChallengeAttemptResultEvent, HandleChallengeAttemptResult);
        }
    }

    private void ClearFormulaDisplay()
    {
        foreach (var go in instantiatedFormulaElements) Destroy(go);
        instantiatedFormulaElements.Clear();
        playerSlotIndexToUIScriptMap.Clear();
        challengeDescriptionText.text = "Nenhum desafio ativo.";
        currentChallengeDataRef = null;
    }

    private void HandleChallengeUIDataReady(Dictionary<string, object> payload)
    {
        ClearFormulaDisplay();

        if (payload == null
            || !payload.TryGetValue("challengeData", out var challengeObj)
            || !(challengeObj is LogicalChallengeData loadedChallenge))
            return;

        currentChallengeDataRef = loadedChallenge;
        challengeDescriptionText.text = loadedChallenge.uiDescription;

        List<InventoryEntry?> filledEntries;
        if (payload.TryGetValue("filledSlotsData", out var filledObj))
        {
            switch (filledObj)
            {
                case List<InventoryEntry?> list:
                    filledEntries = list;
                    break;
                case IReadOnlyList<InventoryEntry?> roList:
                    filledEntries = new List<InventoryEntry?>(roList);
                    break;
                case IEnumerable<InventoryEntry?> enumerable:
                    filledEntries = new List<InventoryEntry?>(enumerable);
                    break;
                default:
                    filledEntries = new List<InventoryEntry?>(new InventoryEntry?[loadedChallenge.playerSlots.Count]);
                    break;
            }
        }
        else
        {
            filledEntries = new List<InventoryEntry?>(new InventoryEntry?[loadedChallenge.playerSlots.Count]);
        }

        foreach (var element in loadedChallenge.formulaDisplaySequence)
        {
            GameObject instance = null;

            switch (element.type)
            {
                case FormulaDisplayElement.ElementType.PlayerInputSlot:
                    instance = Instantiate(playerInputSlotPrefab, formulaElementsContainer);
                    var uiSlot = instance.GetComponent<ChallengeUISlot>();
                    int idx = element.playerSlotDataIndex;
                    if (idx < 0 || idx >= loadedChallenge.playerSlots.Count)
                    {
                        Debug.LogError($"Índice de slot inválido: {idx}", instance);
                        instance.SetActive(false);
                        break;
                    }
                    uiSlot.SetupSlot(loadedChallenge.playerSlots[idx],
                                     idx < filledEntries.Count ? filledEntries[idx] : null);
                    playerSlotIndexToUIScriptMap[idx] = uiSlot;
                    break;

                case FormulaDisplayElement.ElementType.FixedItemIcon:
                case FormulaDisplayElement.ElementType.OperatorIcon:
                case FormulaDisplayElement.ElementType.Parenthesis:
                    instance = Instantiate(fixedIconDisplayPrefab, formulaElementsContainer);
                    var img = instance.GetComponent<Image>();
                    if (img != null && element.iconToDisplay != null)
                    {
                        img.sprite = element.iconToDisplay;
                        img.preserveAspect = true;
                    }
                    else img.enabled = false;

                    var rectTransform = instance.GetComponent<RectTransform>();
                    if (rectTransform != null)
                    {
                        float iconScale = element.iconScaleMultiplier > 0f ? element.iconScaleMultiplier : 1f;
                        rectTransform.localScale = new Vector3(iconScale, iconScale, 1f);
                    }
                    break;

                case FormulaDisplayElement.ElementType.DescriptiveText:
                    instance = Instantiate(textDisplayPrefab, formulaElementsContainer);
                    var tmp = instance.GetComponent<TextMeshProUGUI>();
                    if (tmp != null) tmp.text = element.textToDisplay;
                    break;
            }

            if (instance != null) instantiatedFormulaElements.Add(instance);
        }
    }

    private void HandleChallengeSlotUpdated(Dictionary<string, object> payload)
    {
        if (payload == null || currentChallengeDataRef == null) return;

        if (payload.TryGetValue("slotIndex", out var idxObj)
            && idxObj is int idx
            && payload.TryGetValue("itemEntry", out var entryObj)
            && entryObj is InventoryEntry entry
            && playerSlotIndexToUIScriptMap.TryGetValue(idx, out var uiSlot))
        {
            uiSlot.SetupSlot(currentChallengeDataRef.playerSlots[idx], entry);
        }
        else Debug.LogWarning("Payload inválido ou slot não encontrado para atualização.", this);
    }

    private void HandleChallengeAttemptResult(Dictionary<string, object> payload)
    {
        if (payload == null
            || !payload.TryGetValue("wasSuccessful", out var ok)
            || !(ok is bool success))
        {
            Debug.LogError("Payload inválido para ChallengeAttemptResultEvent.", this);
            return;
        }

        if (panelBackgroundImage != null)
            StartCoroutine(FlashImageColor(
                panelBackgroundImage,
                success ? successColor : failureColor,
                feedbackFlashDuration));
    }

    private System.Collections.IEnumerator FlashImageColor(Image image, Color flashColor, float duration)
    {
        if (image == null) yield break;
        var original = image.color;
        float half = duration / 2f;
        float t = 0f;

        // Fade para flashColor
        while (t < 1f)
        {
            t += Time.deltaTime / half;
            image.color = Color.Lerp(original, flashColor, t);
            yield return null;
        }
        image.color = flashColor;

        // Fade de volta
        t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / half;
            image.color = Color.Lerp(flashColor, original, t);
            yield return null;
        }
        image.color = original;
    }
}
