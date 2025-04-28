using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class InventoryUI : MonoBehaviour
{
    [Header("Slots da Hotbar (8 Images)")]
    [SerializeField] private List<Image> slotImages = new List<Image>();

    [Header("Icones da Hotbar (8 Images)")]
    [SerializeField] private List<Image> iconImages = new List<Image>();

    [Header("Cores")]
    [SerializeField] private Color emptyColor  = new Color(0.6f, 0.6f, 0.6f);

    [Header("Cores de Totens")]
    [SerializeField] private Color trueColor   = Color.black;
    [SerializeField] private Color falseColor  = Color.white;

    [Header("Seleção")]
    [SerializeField] private Color outlineColor = Color.yellow; 
    private int selectedSlot = -1;

    private void Awake()
    {
        // Vincula clique de cada slot ao método SelectSlot(index)
        for (int i = 0; i < slotImages.Count; i++)
        {
            int idx = i;
            var btn = slotImages[i].GetComponent<Button>();
            if (btn != null)
                btn.onClick.AddListener(() => SelectSlot(idx));
        }
    }

    private void Start()
    {
        if (PlayerInventory.Instance == null)
        {
            Debug.LogError("InventoryUI: PlayerInventory.Instance é nulo!");
            return;
        }

        PlayerInventory.Instance.OnInventoryChanged += UpdateUI;
        UpdateUI();
    }

    private void OnDestroy()
    {
        if (PlayerInventory.Instance != null)
            PlayerInventory.Instance.OnInventoryChanged -= UpdateUI;
    }

    /// <summary>
    /// Chamado ao clicar num slot
    /// </summary>
    public void SelectSlot(int index)
    {
        if (index < 0 || index >= slotImages.Count) return;
        selectedSlot = index;
        UpdateSelectionVisual();
        // Aqui você pode notificar outra parte do jogo de qual slot está ativo
    }

    /// <summary>
    /// Liga/desliga o Outline conforme selectedSlot
    /// </summary>
    private void UpdateSelectionVisual()
    {
        for (int i = 0; i < slotImages.Count; i++)
        {
            var outline = slotImages[i].GetComponent<Outline>();
            if (outline != null)
            {
                outline.effectColor = outlineColor;
                outline.enabled     = (i == selectedSlot);
            }
        }
    }

    /// <summary>
    /// Atualiza cores e ícones conforme inventário; também limpa seleção se necessário
    /// </summary>
    private void UpdateUI()
    {
        var entries = PlayerInventory.Instance.GetAllEntries();
        int count   = entries.Count;

        for (int i = 0; i < slotImages.Count; i++)
        {
            if (i < count)
            {
                slotImages[i].color    = entries[i].IsTrue ? trueColor : falseColor;
                iconImages[i].gameObject.SetActive(true);
                iconImages[i].sprite   = entries[i].Data.Icon;
            }
            else
            {
                slotImages[i].color    = emptyColor;
                iconImages[i].gameObject.SetActive(false);
            }
        }

        // Se a seleção apontar para um slot vazio, zera
        if (selectedSlot >= count)
            selectedSlot = -1;

        UpdateSelectionVisual();
    }
}
