// ChallengePanelUI.cs
using UnityEngine;
using UnityEngine.UI; // Para Text e Layout Groups
using System.Collections.Generic; // Para List<>
using TMPro; // Descomente se estiver usando TextMeshPro

public class ChallengePanelUI : MonoBehaviour
{
    [Header("Referências da UI do Painel")]

    [SerializeField] private TextMeshProUGUI challengeDescriptionText; 

    [Tooltip("O GameObject Transform que atuará como pai/container para os slots da UI instanciados. Idealmente, deve ter um HorizontalLayoutGroup ou GridLayoutGroup.")]
    [SerializeField] private Transform slotsContainer;

    [Tooltip("O Prefab de um único slot da UI (que tem o script ChallengeUISlot).")]
    [SerializeField] private GameObject uiSlotPrefab;

    // Lista para manter referência aos GameObjects dos slots instanciados, para poder limpá-los depois
    private List<GameObject> instantiatedUiSlots = new List<GameObject>();

    private void Awake()
    {
        // Validações iniciais
        if (challengeDescriptionText == null)
            Debug.LogError("ChallengePanelUI: 'challengeDescriptionText' não atribuído!", this);
        if (slotsContainer == null)
            Debug.LogError("ChallengePanelUI: 'slotsContainer' não atribuído!", this);
        if (uiSlotPrefab == null)
            Debug.LogError("ChallengePanelUI: 'uiSlotPrefab' não atribuído!", this);
        else if (uiSlotPrefab.GetComponent<ChallengeUISlot>() == null)
            Debug.LogError("ChallengePanelUI: O 'uiSlotPrefab' não contém o script 'ChallengeUISlot'!", this);
    }

    private void OnEnable()
    {
        if (EventManager.Instance != null)
        {
            EventManager.StartListening(ActiveChallengeHandler.ChallengeUIDataReadyEvent, HandleChallengeUIDataReady);
            // Futuramente: Ouvir ChallengeSlotUpdatedEvent, ChallengeAttemptResultEvent
        }
        else
        {
            Debug.LogWarning("ChallengePanelUI: EventManager.Instance é nulo. Não será possível atualizar a UI do desafio.", this);
        }

        // Opcional: Tenta buscar o desafio atual ao ser ativado, caso já haja um carregado
        // Se o ActiveChallengeHandler já for um Singleton e tiver um desafio carregado.
        if (ActiveChallengeHandler.Instance != null && ActiveChallengeHandler.Instance.CurrentChallenge != null)
        {
             var eventData = new Dictionary<string, object> {
                { "challengeData", ActiveChallengeHandler.Instance.CurrentChallenge },
                { "filledSlotsData", ActiveChallengeHandler.Instance.CurrentFilledSlots }
             };
            HandleChallengeUIDataReady(eventData);
        } else {
            ClearChallengeDisplay(); // Garante que comece limpo se não houver desafio
        }
    }

    private void OnDisable()
    {
        if (EventManager.Instance != null)
        {
            EventManager.StopListening(ActiveChallengeHandler.ChallengeUIDataReadyEvent, HandleChallengeUIDataReady);
        }
    }

    /// <summary>
    /// Limpa os slots de UI existentes na tela.
    /// </summary>
    private void ClearExistingUiSlots()
    {
        foreach (GameObject slotGO in instantiatedUiSlots)
        {
            Destroy(slotGO);
        }
        instantiatedUiSlots.Clear();
    }

    /// <summary>
    /// Limpa toda a exibição do desafio.
    /// </summary>
    private void ClearChallengeDisplay()
    {
        if (challengeDescriptionText != null)
        {
            challengeDescriptionText.text = "Nenhum desafio ativo."; // Ou string vazia
        }
        ClearExistingUiSlots();
    }

    /// <summary>
    /// Handler para o evento ChallengeUIDataReadyEvent. Atualiza a UI com o novo desafio.
    /// </summary>
    private void HandleChallengeUIDataReady(Dictionary<string, object> payload)
    {
        if (payload == null) return;

        ClearExistingUiSlots(); // Limpa quaisquer slots antigos

        if (payload.TryGetValue("challengeData", out object challengeObj) && challengeObj is LogicalChallengeData loadedChallengeData)
        {
            // Há um desafio para exibir
            if (challengeDescriptionText != null)
            {
                challengeDescriptionText.text = loadedChallengeData.uiDescription;
            }

            if (payload.TryGetValue("filledSlotsData", out object slotsObj) && slotsObj is List<InventoryEntry?> filledSlots)
            {
                if (loadedChallengeData.slots != null && uiSlotPrefab != null && slotsContainer != null)
                {
                    for (int i = 0; i < loadedChallengeData.slots.Count; i++)
                    {
                        ChallengeSlotData slotDef = loadedChallengeData.slots[i];
                        InventoryEntry? entryInSlot = (i < filledSlots.Count) ? filledSlots[i] : null;

                        GameObject slotInstance = Instantiate(uiSlotPrefab, slotsContainer);
                        instantiatedUiSlots.Add(slotInstance);

                        ChallengeUISlot uiSlotScript = slotInstance.GetComponent<ChallengeUISlot>();
                        if (uiSlotScript != null)
                        {
                            uiSlotScript.SetupSlot(slotDef, entryInSlot);
                        }
                    }
                }
            }
            else
            {
                 Debug.LogError("ChallengePanelUI: 'filledSlotsData' ausente ou inválido no payload do evento ChallengeUIDataReadyEvent.", this);
            }
        }
        else
        {
            // Nenhum desafio ativo (challengeData é null no payload)
            ClearChallengeDisplay();
        }
    }
}