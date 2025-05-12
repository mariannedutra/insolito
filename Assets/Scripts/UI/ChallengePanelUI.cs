// ChallengePanelUI.cs
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq; // Para Count() em listas com predicado, se necessário
using TMPro; // Usando TextMeshPro como padrão agora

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

    [Header("Configuração de Feedback Visual")]
    [SerializeField] private Color successColor = Color.green;
    [SerializeField] private Color failureColor = Color.red;
    [SerializeField] private float feedbackFlashDuration = 0.5f;
    [SerializeField] private Image panelBackgroundImage; // Opcional: Imagem de fundo do painel para piscar

    // Rastreamento interno
    private LogicalChallengeData currentChallengeDataRef; // Referência ao desafio atualmente exibido
    private List<GameObject> instantiatedFormulaElements = new List<GameObject>();
    // Mapeia o índice do playerSlot (da lista LogicalChallengeData.playerSlots) para o script ChallengeUISlot instanciado
    private Dictionary<int, ChallengeUISlot> playerSlotIndexToUIScriptMap = new Dictionary<int, ChallengeUISlot>();


    private void Awake()
    {
        // Validações iniciais
        if (challengeDescriptionText == null) Debug.LogError("ChallengePanelUI: 'challengeDescriptionText' não atribuído!", this);
        if (formulaElementsContainer == null) Debug.LogError("ChallengePanelUI: 'formulaElementsContainer' não atribuído!", this);
        if (playerInputSlotPrefab == null || playerInputSlotPrefab.GetComponent<ChallengeUISlot>() == null)
            Debug.LogError("ChallengePanelUI: 'playerInputSlotPrefab' não atribuído ou não contém o script 'ChallengeUISlot'!", this);
        if (fixedIconDisplayPrefab == null || fixedIconDisplayPrefab.GetComponent<Image>() == null)
            Debug.LogError("ChallengePanelUI: 'fixedIconDisplayPrefab' não atribuído ou não contém um componente Image!", this);
        if (textDisplayPrefab == null || textDisplayPrefab.GetComponent<TextMeshProUGUI>() == null)
            Debug.LogError("ChallengePanelUI: 'textDisplayPrefab' não atribuído ou não contém um componente TextMeshProUGUI!", this);
        if (panelBackgroundImage == null) Debug.LogWarning("ChallengePanelUI: 'panelBackgroundImage' não atribuído. Feedback de piscar no painel não funcionará.", this);
    }

    private void OnEnable()
    {
        if (EventManager.Instance != null)
        {
            EventManager.StartListening(ActiveChallengeHandler.ChallengeUIDataReadyEvent, HandleChallengeUIDataReady);
            EventManager.StartListening(ActiveChallengeHandler.ChallengeSlotUpdatedEvent, HandleChallengeSlotUpdated);
            EventManager.StartListening(ActiveChallengeHandler.ChallengeAttemptResultEvent, HandleChallengeAttemptResult);
        }
        else Debug.LogWarning("ChallengePanelUI: EventManager.Instance é nulo.", this);

        // Tenta buscar o desafio atual ao ser ativado
        if (ActiveChallengeHandler.Instance != null && ActiveChallengeHandler.Instance.CurrentChallenge != null)
        {
            var eventData = new Dictionary<string, object> {
                { "challengeData", ActiveChallengeHandler.Instance.CurrentChallenge },
                { "filledSlotsData", ActiveChallengeHandler.Instance.CurrentFilledSlots }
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
        foreach (GameObject elementGO in instantiatedFormulaElements) Destroy(elementGO);
        instantiatedFormulaElements.Clear();
        playerSlotIndexToUIScriptMap.Clear();

        if (challengeDescriptionText != null) challengeDescriptionText.text = "Nenhum desafio ativo.";
        currentChallengeDataRef = null;
    }

    private void HandleChallengeUIDataReady(Dictionary<string, object> payload)
    {
        ClearFormulaDisplay();

        if (payload == null || !payload.TryGetValue("challengeData", out object challengeObj) || !(challengeObj is LogicalChallengeData loadedChallengeData))
        {
            return; // Nenhum desafio ativo ou payload inválido
        }

        currentChallengeDataRef = loadedChallengeData; // Armazena referência para uso posterior

        if (challengeDescriptionText != null) challengeDescriptionText.text = currentChallengeDataRef.uiDescription;

        if (!payload.TryGetValue("filledSlotsData", out object filledSlotsObj) || !(filledSlotsObj is List<InventoryEntry?> filledPlayerSlotEntries))
        {
            Debug.LogError("ChallengePanelUI: 'filledSlotsData' ausente ou inválido.", this);
            return;
        }

        // Itera pela sequência de exibição da fórmula
        foreach (FormulaDisplayElement displayElement in currentChallengeDataRef.formulaDisplaySequence)
        {
            GameObject instance = null;
            switch (displayElement.type)
            {
                case FormulaDisplayElement.ElementType.PlayerInputSlot:
                    if (playerInputSlotPrefab == null) break;
                    instance = Instantiate(playerInputSlotPrefab, formulaElementsContainer);
                    ChallengeUISlot uiSlotScript = instance.GetComponent<ChallengeUISlot>();
                    if (uiSlotScript != null)
                    {
                        if (displayElement.playerSlotDataIndex < 0 || displayElement.playerSlotDataIndex >= currentChallengeDataRef.playerSlots.Count)
                        {
                            Debug.LogError($"ChallengePanelUI: playerSlotDataIndex ({displayElement.playerSlotDataIndex}) inválido na fórmula '{currentChallengeDataRef.challengeName}'.", instance);
                            instance.SetActive(false); break;
                        }
                        ChallengeSlotData actualSlotData = currentChallengeDataRef.playerSlots[displayElement.playerSlotDataIndex];
                        InventoryEntry? entryInThisPlayerSlot = (displayElement.playerSlotDataIndex < filledPlayerSlotEntries.Count) ? filledPlayerSlotEntries[displayElement.playerSlotDataIndex] : null;
                        
                        uiSlotScript.SetupSlot(actualSlotData, entryInThisPlayerSlot);
                        playerSlotIndexToUIScriptMap[displayElement.playerSlotDataIndex] = uiSlotScript; // Mapeia índice do playerSlot para o script da UI
                    }
                    break;

                case FormulaDisplayElement.ElementType.FixedItemIcon:
                case FormulaDisplayElement.ElementType.OperatorIcon:
                case FormulaDisplayElement.ElementType.Parenthesis:
                    if (fixedIconDisplayPrefab == null) break;
                    instance = Instantiate(fixedIconDisplayPrefab, formulaElementsContainer);
                    Image iconImg = instance.GetComponent<Image>();
                    if (iconImg != null && displayElement.iconToDisplay != null)
                    {
                        iconImg.sprite = displayElement.iconToDisplay;
                        iconImg.enabled = true;
                    }
                    else if (iconImg != null) iconImg.enabled = false;
                    break;

                case FormulaDisplayElement.ElementType.DescriptiveText:
                    if (textDisplayPrefab == null) break;
                    instance = Instantiate(textDisplayPrefab, formulaElementsContainer);
                    TextMeshProUGUI textCompTMP = instance.GetComponent<TextMeshProUGUI>();
                    if (textCompTMP != null) textCompTMP.text = displayElement.textToDisplay;
                    break;
            }
            if (instance != null) instantiatedFormulaElements.Add(instance);
        }
    }

    private void HandleChallengeSlotUpdated(Dictionary<string, object> payload)
    {
        if (payload == null || currentChallengeDataRef == null) return;

        if (payload.TryGetValue("slotIndex", out object slotIdxObj) && slotIdxObj is int playerSlotIndex &&
            payload.TryGetValue("itemEntry", out object itemEntryObj) && itemEntryObj is InventoryEntry itemPlacedEntry)
        {
            if (playerSlotIndexToUIScriptMap.TryGetValue(playerSlotIndex, out ChallengeUISlot slotToUpdate))
            {
                if (playerSlotIndex < 0 || playerSlotIndex >= currentChallengeDataRef.playerSlots.Count)
                {
                     Debug.LogError($"ChallengePanelUI: playerSlotIndex ({playerSlotIndex}) recebido em ChallengeSlotUpdatedEvent é inválido para o desafio atual '{currentChallengeDataRef.challengeName}'.", this);
                     return;
                }
                ChallengeSlotData slotDef = currentChallengeDataRef.playerSlots[playerSlotIndex];
                slotToUpdate.SetupSlot(slotDef, itemPlacedEntry);
                Debug.Log($"ChallengePanelUI: Slot visual para playerSlotIndex {playerSlotIndex} atualizado com item '{itemPlacedEntry.itemDefinition.Name}'.");
            }
            else Debug.LogWarning($"ChallengePanelUI: Não foi possível encontrar o slot da UI mapeado para playerSlotIndex {playerSlotIndex} para atualizar.", this);
        }
        else Debug.LogError("ChallengePanelUI: Payload inválido para ChallengeSlotUpdatedEvent.", this);
    }

    private void HandleChallengeAttemptResult(Dictionary<string, object> payload)
    {
        if (payload == null || !payload.TryGetValue("wasSuccessful", out object successObj) || !(successObj is bool wasSuccessful))
        {
            Debug.LogError("ChallengePanelUI: Payload inválido para ChallengeAttemptResultEvent.", this);
            return;
        }

        if (!wasSuccessful)
        {
            Debug.Log("ChallengePanelUI: Tentativa de desafio FALHOU. Ativando feedback de falha.", this);
            PlayFailureFeedback();
        }
        else
        {
            Debug.Log("ChallengePanelUI: Tentativa de desafio BEM-SUCEDIDA. Ativando feedback de sucesso.", this);
            PlaySuccessFeedback();
        }
    }

    private void PlayFailureFeedback()
    {
        if (panelBackgroundImage != null) StartCoroutine(FlashImageColor(panelBackgroundImage, failureColor, feedbackFlashDuration));
        // Opcional: piscar slots individuais também
        foreach (var kvp in playerSlotIndexToUIScriptMap) kvp.Value.ShowFailureFeedback();
    }

    private void PlaySuccessFeedback()
    {
        if (panelBackgroundImage != null) StartCoroutine(FlashImageColor(panelBackgroundImage, successColor, feedbackFlashDuration));
    }

    private System.Collections.IEnumerator FlashImageColor(Image imageToFlash, Color flashColor, float duration)
    {
        if (imageToFlash == null) yield break;
        Color originalColor = imageToFlash.color;
        float flashHalfDuration = duration / 2f;

        // Fade para a cor do flash
        float t = 0;
        while (t < 1.0f)
        {
            t += Time.deltaTime / flashHalfDuration;
            imageToFlash.color = Color.Lerp(originalColor, flashColor, t);
            yield return null;
        }
        imageToFlash.color = flashColor; // Garante a cor final

        // Fade de volta para a cor original
        t = 0;
        while (t < 1.0f)
        {
            t += Time.deltaTime / flashHalfDuration;
            imageToFlash.color = Color.Lerp(flashColor, originalColor, t);
            yield return null;
        }
        imageToFlash.color = originalColor; // Garante a cor final
    }
}