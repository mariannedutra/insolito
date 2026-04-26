// ChallengePanelUI.cs
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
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

    [Header("Destaque de Troca de Operador")]
    [SerializeField] private float transitionFocusScale = 1.65f;
    [SerializeField] private float transitionFocusDuration = 2.4f;
    [SerializeField] private int operatorBlinkCount = 4;
    [SerializeField] private float operatorBlinkInterval = 0.18f;
    [SerializeField] private Color operatorBlinkColor = new Color(1f, 0.86f, 0.18f, 1f);

    [Header("Ajuste do Modus Ponens")]
    [SerializeField] private float conditionalPanelWidthMultiplier = 1.9f;
    [SerializeField] private float conditionalFormulaContainerWidthMultiplier = 1.65f;
    [SerializeField] private float conditionalFormulaSpacing = -18f;
    [SerializeField] private Vector2 conditionalGridCellSize = new Vector2(52f, 70f);
    [SerializeField] private Vector2 conditionalGridSpacing = new Vector2(-20f, 0f);
    [SerializeField] private float conditionalSlotScale = 0.72f;
    [SerializeField] private float conditionalParenthesisScale = 1.35f;

    // Rastreamento interno
    private LogicalChallengeData currentChallengeDataRef;
    private List<GameObject> instantiatedFormulaElements = new List<GameObject>();
    private List<GameObject> operatorFormulaElements = new List<GameObject>();
    private Dictionary<int, ChallengeUISlot> playerSlotIndexToUIScriptMap = new Dictionary<int, ChallengeUISlot>();
    private RectTransform panelRect;
    private Coroutine transitionHighlightRoutine;
    private bool hasLoadedAnyChallenge;
    private bool challengeWasClearedBeforeNextLoad;
    private bool panelFocusApplied;
    private Vector2 savedAnchorMin;
    private Vector2 savedAnchorMax;
    private Vector2 savedPivot;
    private Vector2 savedAnchoredPosition;
    private Vector3 savedLocalScale;
    private int savedSiblingIndex;
    private Vector2 defaultPanelSizeDelta;
    private float defaultPanelWidth;
    private RectTransform formulaContainerRect;
    private Vector2 defaultFormulaContainerSizeDelta;
    private float defaultFormulaContainerWidth;
    private HorizontalLayoutGroup formulaLayoutGroup;
    private float defaultFormulaSpacing;
    private bool defaultFormulaChildControlWidth;
    private bool defaultFormulaChildForceExpandWidth;
    private GridLayoutGroup formulaGridLayoutGroup;
    private Vector2 defaultGridCellSize;
    private Vector2 defaultGridSpacing;
    private GridLayoutGroup.Constraint defaultGridConstraint;
    private int defaultGridConstraintCount;

    private void Awake()
    {
        panelRect = GetComponent<RectTransform>();
        if (panelRect != null)
        {
            defaultPanelSizeDelta = panelRect.sizeDelta;
            defaultPanelWidth = panelRect.rect.width > 0f ? panelRect.rect.width : defaultPanelSizeDelta.x;
        }

        if (formulaElementsContainer != null)
        {
            formulaContainerRect = formulaElementsContainer.GetComponent<RectTransform>();
            if (formulaContainerRect != null)
            {
                defaultFormulaContainerSizeDelta = formulaContainerRect.sizeDelta;
                defaultFormulaContainerWidth = formulaContainerRect.rect.width > 0f
                    ? formulaContainerRect.rect.width
                    : defaultFormulaContainerSizeDelta.x;
            }

            formulaLayoutGroup = formulaElementsContainer.GetComponent<HorizontalLayoutGroup>();
            if (formulaLayoutGroup != null)
            {
                defaultFormulaSpacing = formulaLayoutGroup.spacing;
                defaultFormulaChildControlWidth = formulaLayoutGroup.childControlWidth;
                defaultFormulaChildForceExpandWidth = formulaLayoutGroup.childForceExpandWidth;
            }

            formulaGridLayoutGroup = formulaElementsContainer.GetComponent<GridLayoutGroup>();
            if (formulaGridLayoutGroup != null)
            {
                defaultGridCellSize = formulaGridLayoutGroup.cellSize;
                defaultGridSpacing = formulaGridLayoutGroup.spacing;
                defaultGridConstraint = formulaGridLayoutGroup.constraint;
                defaultGridConstraintCount = formulaGridLayoutGroup.constraintCount;
            }
        }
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

        if (transitionHighlightRoutine != null)
        {
            StopCoroutine(transitionHighlightRoutine);
            transitionHighlightRoutine = null;
        }

        RestorePanelFocus();
        RestoreDefaultPanelSize();
        RestoreDefaultFormulaContainerSize();
        RestoreDefaultFormulaSpacing();
        RestoreDefaultGridLayout();
    }

    private void ClearFormulaDisplay()
    {
        foreach (var go in instantiatedFormulaElements) Destroy(go);
        instantiatedFormulaElements.Clear();
        operatorFormulaElements.Clear();
        playerSlotIndexToUIScriptMap.Clear();
        challengeDescriptionText.text = "Nenhum desafio ativo.";
        currentChallengeDataRef = null;
        RestoreDefaultPanelSize();
        RestoreDefaultFormulaContainerSize();
        RestoreDefaultFormulaSpacing();
        RestoreDefaultGridLayout();
    }

    private void HandleChallengeUIDataReady(Dictionary<string, object> payload)
    {
        if (payload == null
            || !payload.TryGetValue("challengeData", out var challengeObj)
            || !(challengeObj is LogicalChallengeData loadedChallenge))
        {
            if (currentChallengeDataRef != null || hasLoadedAnyChallenge)
            {
                challengeWasClearedBeforeNextLoad = true;
            }

            ClearFormulaDisplay();
            return;
        }

        bool shouldHighlightTransition = hasLoadedAnyChallenge && challengeWasClearedBeforeNextLoad;
        challengeWasClearedBeforeNextLoad = false;

        ClearFormulaDisplay();

        currentChallengeDataRef = loadedChallenge;
        hasLoadedAnyChallenge = true;
        challengeDescriptionText.text = loadedChallenge.uiDescription;
        ApplyChallengePanelSize(loadedChallenge);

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
                    ApplyConditionalElementScale(instance, loadedChallenge, conditionalSlotScale);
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
                        ApplyFormulaElementScale(instance, rectTransform, iconScale);
                    }

                    if (element.type == FormulaDisplayElement.ElementType.OperatorIcon)
                    {
                        operatorFormulaElements.Add(instance);
                    }
                    break;

                case FormulaDisplayElement.ElementType.DescriptiveText:
                    instance = Instantiate(textDisplayPrefab, formulaElementsContainer);
                    var tmp = instance.GetComponent<TextMeshProUGUI>();
                    if (tmp != null)
                    {
                        tmp.text = element.textToDisplay;
                        ApplyDescriptiveTextStyle(instance, tmp, element, loadedChallenge);
                    }
                    break;
            }

            if (instance != null) instantiatedFormulaElements.Add(instance);
        }

        if (shouldHighlightTransition)
        {
            RequestTransitionHighlight();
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

    private IEnumerator FlashImageColor(Image image, Color flashColor, float duration)
    {
        if (image == null) yield break;
        var original = image.color;
        float half = duration / 2f;
        float t = 0f;

        // Fade para flashColor
        while (t < 1f)
        {
            t += Time.unscaledDeltaTime / half;
            image.color = Color.Lerp(original, flashColor, t);
            yield return null;
        }
        image.color = flashColor;

        // Fade de volta
        t = 0f;
        while (t < 1f)
        {
            t += Time.unscaledDeltaTime / half;
            image.color = Color.Lerp(flashColor, original, t);
            yield return null;
        }
        image.color = original;
    }

    private void RequestTransitionHighlight()
    {
        if (transitionHighlightRoutine != null)
        {
            StopCoroutine(transitionHighlightRoutine);
            RestorePanelFocus();
        }

        transitionHighlightRoutine = StartCoroutine(PlayTransitionHighlightAfterGhostDialogue());
    }

    private IEnumerator PlayTransitionHighlightAfterGhostDialogue()
    {
        GhostDialogueController ghostDialogue = FindFirstObjectByType<GhostDialogueController>();
        while (ghostDialogue != null && ghostDialogue.IsDialogueActive)
        {
            yield return null;
        }

        yield return PlayTransitionHighlight();
    }

    private IEnumerator PlayTransitionHighlight()
    {
        ApplyPanelFocus();

        float duration = Mathf.Max(0.3f, transitionFocusDuration);
        float blinkDuration = Mathf.Max(1, operatorBlinkCount) * Mathf.Max(0.05f, operatorBlinkInterval) * 2f;

        yield return BlinkOperatorChange();

        float remainingDuration = duration - blinkDuration;
        if (remainingDuration > 0f)
        {
            yield return new WaitForSecondsRealtime(remainingDuration);
        }

        RestorePanelFocus();
        transitionHighlightRoutine = null;
    }

    private IEnumerator BlinkOperatorChange()
    {
        List<GameObject> targets = operatorFormulaElements.Count > 0
            ? operatorFormulaElements
            : instantiatedFormulaElements;

        if (targets.Count == 0)
        {
            yield return new WaitForSecondsRealtime(operatorBlinkInterval);
            yield break;
        }

        Dictionary<Graphic, Color> originalGraphicColors = new Dictionary<Graphic, Color>();
        Dictionary<RectTransform, Vector3> originalScales = new Dictionary<RectTransform, Vector3>();

        foreach (GameObject target in targets)
        {
            if (target == null)
            {
                continue;
            }

            foreach (Graphic graphic in target.GetComponentsInChildren<Graphic>(true))
            {
                if (!originalGraphicColors.ContainsKey(graphic))
                {
                    originalGraphicColors.Add(graphic, graphic.color);
                }
            }

            RectTransform targetRect = target.GetComponent<RectTransform>();
            if (targetRect != null && !originalScales.ContainsKey(targetRect))
            {
                originalScales.Add(targetRect, targetRect.localScale);
            }
        }

        int blinkCount = Mathf.Max(1, operatorBlinkCount);
        float interval = Mathf.Max(0.05f, operatorBlinkInterval);

        for (int i = 0; i < blinkCount; i++)
        {
            foreach (var pair in originalGraphicColors)
            {
                if (pair.Key != null)
                {
                    pair.Key.color = operatorBlinkColor;
                }
            }

            foreach (var pair in originalScales)
            {
                if (pair.Key != null)
                {
                    pair.Key.localScale = pair.Value * 1.18f;
                }
            }

            yield return new WaitForSecondsRealtime(interval);

            foreach (var pair in originalGraphicColors)
            {
                if (pair.Key != null)
                {
                    pair.Key.color = pair.Value;
                }
            }

            foreach (var pair in originalScales)
            {
                if (pair.Key != null)
                {
                    pair.Key.localScale = pair.Value;
                }
            }

            yield return new WaitForSecondsRealtime(interval);
        }
    }

    private void ApplyPanelFocus()
    {
        if (panelRect == null || panelFocusApplied)
        {
            return;
        }

        savedAnchorMin = panelRect.anchorMin;
        savedAnchorMax = panelRect.anchorMax;
        savedPivot = panelRect.pivot;
        savedAnchoredPosition = panelRect.anchoredPosition;
        savedLocalScale = panelRect.localScale;
        savedSiblingIndex = panelRect.GetSiblingIndex();

        panelRect.anchorMin = new Vector2(0.5f, 0.5f);
        panelRect.anchorMax = new Vector2(0.5f, 0.5f);
        panelRect.pivot = new Vector2(0.5f, 0.5f);
        panelRect.anchoredPosition = Vector2.zero;
        panelRect.localScale = savedLocalScale * Mathf.Max(1f, transitionFocusScale);
        panelRect.SetAsLastSibling();
        panelFocusApplied = true;
    }

    private void RestorePanelFocus()
    {
        if (panelRect == null || !panelFocusApplied)
        {
            return;
        }

        panelRect.anchorMin = savedAnchorMin;
        panelRect.anchorMax = savedAnchorMax;
        panelRect.pivot = savedPivot;
        panelRect.anchoredPosition = savedAnchoredPosition;
        panelRect.localScale = savedLocalScale;
        panelRect.SetSiblingIndex(savedSiblingIndex);
        panelFocusApplied = false;
    }

    private void ApplyChallengePanelSize(LogicalChallengeData loadedChallenge)
    {
        if (panelRect == null)
        {
            return;
        }

        if (!IsConditionalChallenge(loadedChallenge))
        {
            RestoreDefaultPanelSize();
            RestoreDefaultFormulaContainerSize();
            RestoreDefaultFormulaSpacing();
            RestoreDefaultGridLayout();
            return;
        }

        float widthMultiplier = Mathf.Max(1f, conditionalPanelWidthMultiplier);
        panelRect.sizeDelta = new Vector2(defaultPanelSizeDelta.x * widthMultiplier, defaultPanelSizeDelta.y);
        if (defaultPanelWidth > 0f)
        {
            panelRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, defaultPanelWidth * widthMultiplier);
        }
        ApplyConditionalFormulaContainerSize();
        ApplyConditionalFormulaSpacing();
        ApplyConditionalGridLayout();
    }

    private void RestoreDefaultPanelSize()
    {
        if (panelRect == null)
        {
            return;
        }

        panelRect.sizeDelta = defaultPanelSizeDelta;
        if (defaultPanelWidth > 0f)
        {
            panelRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, defaultPanelWidth);
        }
    }

    private void ApplyConditionalFormulaContainerSize()
    {
        if (formulaContainerRect == null)
        {
            return;
        }

        float widthMultiplier = Mathf.Max(1f, conditionalFormulaContainerWidthMultiplier);
        formulaContainerRect.sizeDelta = new Vector2(
            defaultFormulaContainerSizeDelta.x * widthMultiplier,
            defaultFormulaContainerSizeDelta.y);

        if (defaultFormulaContainerWidth > 0f)
        {
            formulaContainerRect.SetSizeWithCurrentAnchors(
                RectTransform.Axis.Horizontal,
                defaultFormulaContainerWidth * widthMultiplier);
        }
    }

    private void RestoreDefaultFormulaContainerSize()
    {
        if (formulaContainerRect == null)
        {
            return;
        }

        formulaContainerRect.sizeDelta = defaultFormulaContainerSizeDelta;
        if (defaultFormulaContainerWidth > 0f)
        {
            formulaContainerRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, defaultFormulaContainerWidth);
        }
    }

    private void ApplyConditionalFormulaSpacing()
    {
        if (formulaLayoutGroup == null)
        {
            return;
        }

        formulaLayoutGroup.spacing = conditionalFormulaSpacing;
        formulaLayoutGroup.childControlWidth = true;
        formulaLayoutGroup.childForceExpandWidth = false;
    }

    private void RestoreDefaultFormulaSpacing()
    {
        if (formulaLayoutGroup == null)
        {
            return;
        }

        formulaLayoutGroup.spacing = defaultFormulaSpacing;
        formulaLayoutGroup.childControlWidth = defaultFormulaChildControlWidth;
        formulaLayoutGroup.childForceExpandWidth = defaultFormulaChildForceExpandWidth;
    }

    private void ApplyConditionalGridLayout()
    {
        if (formulaGridLayoutGroup == null)
        {
            return;
        }

        formulaGridLayoutGroup.cellSize = conditionalGridCellSize;
        formulaGridLayoutGroup.spacing = conditionalGridSpacing;
        formulaGridLayoutGroup.constraint = GridLayoutGroup.Constraint.FixedRowCount;
        formulaGridLayoutGroup.constraintCount = 1;
    }

    private void RestoreDefaultGridLayout()
    {
        if (formulaGridLayoutGroup == null)
        {
            return;
        }

        formulaGridLayoutGroup.cellSize = defaultGridCellSize;
        formulaGridLayoutGroup.spacing = defaultGridSpacing;
        formulaGridLayoutGroup.constraint = defaultGridConstraint;
        formulaGridLayoutGroup.constraintCount = defaultGridConstraintCount;
    }

    private void ApplyFormulaElementScale(GameObject instance, RectTransform rectTransform, float scale)
    {
        float resolvedScale = Mathf.Max(0.1f, scale);
        rectTransform.localScale = new Vector3(resolvedScale, resolvedScale, 1f);

        LayoutElement layoutElement = instance.GetComponent<LayoutElement>();
        if (layoutElement == null)
        {
            return;
        }

        if (layoutElement.preferredWidth > 0f)
        {
            layoutElement.preferredWidth *= resolvedScale;
        }

        if (layoutElement.minWidth > 0f)
        {
            layoutElement.minWidth *= resolvedScale;
        }
    }

    private void ApplyConditionalElementScale(GameObject instance, LogicalChallengeData challengeData, float scale)
    {
        if (!IsConditionalChallenge(challengeData) || instance == null)
        {
            return;
        }

        RectTransform rectTransform = instance.GetComponent<RectTransform>();
        if (rectTransform == null)
        {
            return;
        }

        ApplyFormulaElementScale(instance, rectTransform, scale);
    }

    private void ApplyDescriptiveTextStyle(
        GameObject instance,
        TextMeshProUGUI text,
        FormulaDisplayElement element,
        LogicalChallengeData challengeData)
    {
        if (!IsConditionalChallenge(challengeData) || string.IsNullOrEmpty(element.textToDisplay))
        {
            return;
        }

        string trimmedText = element.textToDisplay.Trim();
        if (trimmedText != "(" && trimmedText != ")")
        {
            return;
        }

        float scale = element.iconScaleMultiplier > 0f
            ? element.iconScaleMultiplier
            : conditionalParenthesisScale;

        text.textWrappingMode = TextWrappingModes.NoWrap;
        text.overflowMode = TextOverflowModes.Overflow;
        text.alignment = TextAlignmentOptions.Center;
        text.fontSize *= Mathf.Max(1f, scale);
        text.ForceMeshUpdate();

        RectTransform textRect = text.GetComponent<RectTransform>();
        if (textRect != null)
        {
            textRect.sizeDelta = new Vector2(
                Mathf.Max(textRect.sizeDelta.x, 24f * scale),
                Mathf.Max(textRect.sizeDelta.y, 48f * scale));
        }

        LayoutElement layoutElement = instance.GetComponent<LayoutElement>();
        if (layoutElement != null)
        {
            layoutElement.preferredWidth = Mathf.Max(layoutElement.preferredWidth, 22f * scale);
            layoutElement.minWidth = Mathf.Max(layoutElement.minWidth, 18f * scale);
        }
    }

    private bool IsConditionalChallenge(LogicalChallengeData challengeData)
    {
        if (challengeData == null || string.IsNullOrWhiteSpace(challengeData.challengeID))
        {
            return false;
        }

        string challengeId = challengeData.challengeID.ToUpperInvariant();
        return challengeId.Contains("COND") &&
            !challengeId.Contains("BICOND") &&
            !challengeId.Contains("BICON");
    }
}
