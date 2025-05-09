// InventoryUI.cs
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class InventoryUI : MonoBehaviour
{
    [Header("Referências da UI")]
    [Tooltip("Lista das Imagens que representam os fundos dos slots na hotbar.")]
    [SerializeField] private List<Image> slotBackgroundImages = new List<Image>(); // MUDANÇA: Renomeado para clareza

    [Tooltip("Lista das Imagens que exibem os ícones dos itens na hotbar.")]
    [SerializeField] private List<Image> iconImages = new List<Image>();

    [Header("Configuração de Cores")]
    [SerializeField] private Color emptySlotColor = new Color(0.6f, 0.6f, 0.6f, 0.5f); // Cor para slots vazios
    [SerializeField] private Color defaultItemColor = new Color(0.8f, 0.8f, 0.8f, 1f); // NOVO: Cor para itens genéricos (não-totens)

    [Header("Cores Específicas de Totens")]
    [SerializeField] private Color trueTotemColor = Color.gray;
    [SerializeField] private Color falseTotemColor = Color.white;

    [Header("Configuração de Seleção")]
    [SerializeField] private Color selectionOutlineColor = new Color(0.15f, 0f, 0.4f, 1f);
    private int currentSelectedVisualSlot = -1; // Índice do slot visualmente selecionado na UI

    private void Awake()
    {
        // Vincula o clique de cada slot ao método SelectSlotVisual(index)
        // Usamos slotBackgroundImages como referência para os botões
        for (int i = 0; i < slotBackgroundImages.Count; i++)
        {
            int visualIndex = i; // Captura o índice para a closure do lambda
            Button btn = slotBackgroundImages[i].GetComponent<Button>();
            if (btn != null)
            {
                btn.onClick.AddListener(() => SelectSlotVisual(visualIndex));
            }

            // Garante que todos os ícones comecem desativados
            if (i < iconImages.Count)
            {
                iconImages[i].gameObject.SetActive(false);
            }
        }
        // Garante que todos os Outlines comecem desabilitados
        UpdateSelectionVisuals();
    }

    private void Start()
    {
        if (PlayerInventory.Instance == null)
        {
            Debug.LogError("InventoryUI: PlayerInventory.Instance é nulo! A UI não será atualizada.");
            enabled = false; // Desabilita o script se não houver inventário
            return;
        }

        PlayerInventory.Instance.OnInventoryChanged += RefreshInventoryDisplay;
        RefreshInventoryDisplay(); // Atualiza a UI no início
    }

    private void OnDestroy()
    {
        if (PlayerInventory.Instance != null)
        {
            PlayerInventory.Instance.OnInventoryChanged -= RefreshInventoryDisplay;
        }
    }

    /// <summary>
    /// Chamado quando um slot visual na UI é clicado.
    /// </summary>
    /// <param name="visualIndex">O índice do slot na UI (0 a N-1).</param>
    public void SelectSlotVisual(int visualIndex)
    {
        if (visualIndex < 0 || visualIndex >= slotBackgroundImages.Count) return;

        currentSelectedVisualSlot = visualIndex;
        UpdateSelectionVisuals();

        // Notifica o PlayerInventory sobre o slot da UI selecionado.
        // PlayerInventory irá internamente verificar se este slot corresponde a um item real.
        if (PlayerInventory.Instance != null)
        {
            // Verifica se o slot clicado realmente contém um item no inventário
            var entries = PlayerInventory.Instance.GetAllEntries();
            if (visualIndex < entries.Count)
            {
                PlayerInventory.Instance.UpdateSelectedUIIndex(visualIndex);
            }
            else
            {
                // O slot clicado está visualmente presente, mas não corresponde a um item no inventário (está vazio)
                PlayerInventory.Instance.UpdateSelectedUIIndex(-1);
            }
        }
         // Debug.Log($"InventoryUI: Slot visual {visualIndex} selecionado.");
    }

    /// <summary>
    /// Atualiza a aparência dos outlines de seleção nos slots da UI.
    /// </summary>
    private void UpdateSelectionVisuals()
    {
        for (int i = 0; i < slotBackgroundImages.Count; i++)
        {
            // Tenta obter o componente Outline. Adiciona se não existir e for configurável.
            Outline outline = slotBackgroundImages[i].GetComponent<Outline>();
            if (outline == null) {
                 // Para que o outline funcione, geralmente é adicionado via editor.
                 // Se quiser adicionar via código, precisaria configurar effectDistance também.
                 // Debug.LogWarning($"Slot {i} não possui componente Outline.", slotBackgroundImages[i]);
                 continue;
            }

            outline.effectColor = selectionOutlineColor;
            outline.enabled = (i == currentSelectedVisualSlot);
        }
    }

    /// <summary>
    /// Atualiza toda a exibição da UI do inventário com base nos dados do PlayerInventory.
    /// </summary>
    private void RefreshInventoryDisplay() // MUDANÇA: Renomeado de UpdateUI para clareza de propósito
    {
        if (PlayerInventory.Instance == null) return;

        IReadOnlyList<InventoryEntry> entries = PlayerInventory.Instance.GetAllEntries();
        int itemCount = entries.Count;

        for (int i = 0; i < slotBackgroundImages.Count; i++)
        {
            Image slotBG = slotBackgroundImages[i]; // Fundo do slot
            Image iconImg = (i < iconImages.Count) ? iconImages[i] : null; // Ícone do item

            if (i < itemCount) // Se este slot da UI corresponde a um item no inventário
            {
                InventoryEntry currentEntry = entries[i];
                if (currentEntry.itemDefinition == null) // Segurança extra
                {
                    slotBG.color = emptySlotColor;
                    if (iconImg != null) iconImg.gameObject.SetActive(false);
                    continue;
                }

                // Configura o ícone do item
                if (iconImg != null)
                {
                    iconImg.gameObject.SetActive(true);
                    iconImg.sprite = currentEntry.itemDefinition.Icon; // MUDANÇA: Usa o Icon do ItemData
                    iconImg.color = Color.white; // Garante que o ícone não seja tingido pela cor de fundo, a menos que desejado
                }

                // Configura a cor de fundo do slot
                if (currentEntry.itemDefinition is TotemData && currentEntry.totem_IsTrue.HasValue)
                {
                    slotBG.color = currentEntry.totem_IsTrue.Value ? trueTotemColor : falseTotemColor;
                }
                else // Item genérico ou totem com estado indefinido (que não deveria ocorrer)
                {
                    slotBG.color = defaultItemColor; // MUDANÇA: Usa a nova cor padrão para itens
                }
            }
            else // Este slot da UI está além da quantidade de itens no inventário (slot vazio)
            {
                slotBG.color = emptySlotColor;
                if (iconImg != null)
                {
                    iconImg.gameObject.SetActive(false);
                    iconImg.sprite = null; // Limpa o sprite para evitar que um antigo persista
                }
            }
        }

        // Se o slot visualmente selecionado agora aponta para um índice além dos itens reais,
        // ou se não há itens, reseta a seleção lógica no PlayerInventory.
        if (currentSelectedVisualSlot >= itemCount)
        {
            currentSelectedVisualSlot = (itemCount > 0) ? 0 : -1; // Seleciona o primeiro se houver itens, ou nada
            if (PlayerInventory.Instance != null) PlayerInventory.Instance.UpdateSelectedUIIndex(currentSelectedVisualSlot);
        }
        
        UpdateSelectionVisuals(); // Atualiza qual slot tem o outline
    }
}