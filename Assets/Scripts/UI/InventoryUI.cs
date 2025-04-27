using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class InventoryUI : MonoBehaviour
{
    [Header("Slots da Hotbar (8 Images)")]
    [SerializeField] private List<Image> slotImages = new List<Image>();

    [Header("Cores")]
    [SerializeField] private Color emptyColor  = new Color(0.6f, 0.6f, 0.6f);

    [Header("Cores de Totens")]
    [SerializeField] private Color trueColor  = Color.black;
    [SerializeField] private Color falseColor = Color.white;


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

    private void UpdateUI()
    {
        var entries = PlayerInventory.Instance.GetAllEntries();
        int count  = entries.Count;

        for (int i = 0; i < slotImages.Count; i++)
        {
            if (i < count)
            {
                // Se o totem for “verdadeiro” pinta de preto, senão branco
                slotImages[i].color = entries[i].IsTrue
                    ? trueColor
                    : falseColor;
            }
            else
            {
                // Slot vazio
                slotImages[i].color = emptyColor;
            }
        }
    }

}
