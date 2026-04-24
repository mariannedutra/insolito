using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    [Header("Referencias da UI")]
    [Tooltip("Lista das Imagens que representam os fundos dos slots na hotbar.")]
    [SerializeField] private List<Image> slotBackgroundImages = new List<Image>();

    [Tooltip("Lista das Imagens que exibem os icones dos itens na hotbar.")]
    [SerializeField] private List<Image> iconImages = new List<Image>();

    [Header("Configuracao de Cores")]
    [Tooltip("Cor de fundo padrao para todos os slots, preenchidos ou vazios.")]
    [SerializeField] private Color universalSlotBackgroundColor = new Color(0.5f, 0.5f, 0.5f, 0.5f);

    [Header("Configuracao de Selecao")]
    [SerializeField] private Color selectionOutlineColor = new Color(0.15f, 0f, 0.4f, 1f);

    private int currentSelectedVisualSlot = -1;

    private void Awake()
    {
        for (int i = 0; i < slotBackgroundImages.Count; i++)
        {
            Image slotBackground = slotBackgroundImages[i];
            if (slotBackground == null)
            {
                continue;
            }

            int visualIndex = i;
            Button button = slotBackground.GetComponent<Button>();
            if (button == null)
            {
                button = slotBackground.gameObject.AddComponent<Button>();
            }

            button.targetGraphic = slotBackground;
            button.onClick.AddListener(() => SelectSlotVisual(visualIndex));

            Outline outline = slotBackground.GetComponent<Outline>();
            if (outline == null)
            {
                outline = slotBackground.gameObject.AddComponent<Outline>();
                outline.effectDistance = new Vector2(4f, 4f);
                outline.useGraphicAlpha = false;
            }

            slotBackground.color = universalSlotBackgroundColor;

            if (i < iconImages.Count && iconImages[i] != null)
            {
                iconImages[i].raycastTarget = false;
                iconImages[i].gameObject.SetActive(false);
            }
        }

        UpdateSelectionVisuals();
    }

    private void Start()
    {
        if (PlayerInventory.Instance == null)
        {
            Debug.LogError("InventoryUI: PlayerInventory.Instance e nulo. A UI nao sera atualizada.");
            enabled = false;
            return;
        }

        PlayerInventory.Instance.OnInventoryChanged += RefreshInventoryDisplay;
        RefreshInventoryDisplay();
    }

    private void Update()
    {
        for (int i = 0; i < 8 && i < slotBackgroundImages.Count; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i) || Input.GetKeyDown(KeyCode.Keypad1 + i))
            {
                SelectSlotVisual(i);
                break;
            }
        }
    }

    private void OnDestroy()
    {
        if (PlayerInventory.Instance != null)
        {
            PlayerInventory.Instance.OnInventoryChanged -= RefreshInventoryDisplay;
        }
    }

    public void SelectSlotVisual(int visualIndex)
    {
        if (visualIndex < 0 || visualIndex >= slotBackgroundImages.Count)
        {
            return;
        }

        currentSelectedVisualSlot = visualIndex;
        UpdateSelectionVisuals();

        if (PlayerInventory.Instance == null)
        {
            return;
        }

        IReadOnlyList<InventoryEntry> entries = PlayerInventory.Instance.GetAllEntries();
        if (visualIndex < entries.Count)
        {
            PlayerInventory.Instance.UpdateSelectedUIIndex(visualIndex);
        }
        else
        {
            PlayerInventory.Instance.UpdateSelectedUIIndex(-1);
        }
    }

    private void UpdateSelectionVisuals()
    {
        for (int i = 0; i < slotBackgroundImages.Count; i++)
        {
            Image slotBackground = slotBackgroundImages[i];
            if (slotBackground == null)
            {
                continue;
            }

            Outline outline = slotBackground.GetComponent<Outline>();
            if (outline == null)
            {
                continue;
            }

            outline.effectColor = selectionOutlineColor;
            outline.enabled = i == currentSelectedVisualSlot;
        }
    }

    private void RefreshInventoryDisplay()
    {
        if (PlayerInventory.Instance == null)
        {
            return;
        }

        IReadOnlyList<InventoryEntry> entries = PlayerInventory.Instance.GetAllEntries();
        int itemCount = entries.Count;

        for (int i = 0; i < slotBackgroundImages.Count; i++)
        {
            Image slotBackground = slotBackgroundImages[i];
            if (slotBackground == null)
            {
                continue;
            }

            Image iconImage = i < iconImages.Count ? iconImages[i] : null;
            slotBackground.color = universalSlotBackgroundColor;

            if (i < itemCount)
            {
                InventoryEntry currentEntry = entries[i];
                if (currentEntry.itemDefinition == null)
                {
                    if (iconImage != null)
                    {
                        iconImage.gameObject.SetActive(false);
                    }
                    continue;
                }

                if (iconImage != null)
                {
                    iconImage.gameObject.SetActive(true);
                    iconImage.color = Color.white;

                    if (currentEntry.itemDefinition is TotemData totemData && currentEntry.totem_IsTrue.HasValue)
                    {
                        bool state = currentEntry.totem_IsTrue.Value;
                        Sprite totemSprite = state ? totemData.UiIcon_TrueState : totemData.UiIcon_FalseState;

                        if (totemSprite != null)
                        {
                            iconImage.sprite = totemSprite;
                        }
                        else
                        {
                            Debug.LogWarning($"InventoryUI: Totem '{totemData.name}' (Estado: {state}) nao possui UiIcon atribuido. Usando icone padrao.");
                            iconImage.sprite = totemData.Icon;
                        }
                    }
                    else
                    {
                        iconImage.sprite = currentEntry.itemDefinition.Icon;
                    }

                    if (iconImage.sprite == null)
                    {
                        Debug.LogWarning($"InventoryUI: Icone final para o item '{currentEntry.itemDefinition.name}' (Slot {i}) e nulo. Desativando imagem do icone.");
                        iconImage.gameObject.SetActive(false);
                    }
                }
            }
            else if (iconImage != null)
            {
                iconImage.gameObject.SetActive(false);
                iconImage.sprite = null;
            }
        }

        if (currentSelectedVisualSlot >= itemCount)
        {
            currentSelectedVisualSlot = itemCount > 0 ? 0 : -1;
            if (PlayerInventory.Instance != null)
            {
                PlayerInventory.Instance.UpdateSelectedUIIndex(currentSelectedVisualSlot);
            }
        }

        UpdateSelectionVisuals();
    }
}
