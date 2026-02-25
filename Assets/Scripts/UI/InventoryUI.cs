// InventoryUI.cs
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class InventoryUI : MonoBehaviour
{
    [Header("Referências da UI")]
    [Tooltip("Lista das Imagens que representam os fundos dos slots na hotbar.")]
    [SerializeField] private List<Image> slotBackgroundImages = new List<Image>();

    [Tooltip("Lista das Imagens que exibem os ícones dos itens na hotbar.")]
    [SerializeField] private List<Image> iconImages = new List<Image>();

    // <--- MUDANÇA: Removidas trueTotemColor, falseTotemColor e defaultItemColor.
    //               emptySlotColor será substituída pela nova cor de fundo padrão.

    [Header("Configuração de Cores")]
    [Tooltip("Cor de fundo padrão para todos os slots, preenchidos ou vazios.")] // <--- NOVO: Descrição atualizada
    [SerializeField] private Color universalSlotBackgroundColor = new Color(0.5f, 0.5f, 0.5f, 0.5f); // <--- NOVO: Cor padrão cinza translúcida

    [Header("Configuração de Seleção")]
    [SerializeField] private Color selectionOutlineColor = new Color(0.15f, 0f, 0.4f, 1f);
    private int currentSelectedVisualSlot = -1; // Índice do slot visualmente selecionado na UI

    private void Awake()
    {
        // Vincula o clique de cada slot ao método SelectSlotVisual(index)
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

            // <--- MUDANÇA: Define a cor de fundo padrão para todos os slots no Awake.
            // Isso garante que mesmo antes do primeiro RefreshInventoryDisplay, eles tenham a cor correta.
            slotBackgroundImages[i].color = universalSlotBackgroundColor;
        }
        UpdateSelectionVisuals();
    }

    private void Start()
    {
        if (PlayerInventory.Instance == null)
        {
            Debug.LogError("InventoryUI: PlayerInventory.Instance é nulo! A UI não será atualizada.");
            enabled = false;
            return;
        }

        PlayerInventory.Instance.OnInventoryChanged += RefreshInventoryDisplay;
        RefreshInventoryDisplay();
    }

    private void Update()
    {
        // Number-key hotkeys (1-8) map to slots 0-7.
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
        if (visualIndex < 0 || visualIndex >= slotBackgroundImages.Count) return;

        currentSelectedVisualSlot = visualIndex;
        UpdateSelectionVisuals();

        if (PlayerInventory.Instance != null)
        {
            var entries = PlayerInventory.Instance.GetAllEntries();
            if (visualIndex < entries.Count)
            {
                PlayerInventory.Instance.UpdateSelectedUIIndex(visualIndex);
            }
            else
            {
                PlayerInventory.Instance.UpdateSelectedUIIndex(-1);
            }
        }
    }

    private void UpdateSelectionVisuals()
    {
        for (int i = 0; i < slotBackgroundImages.Count; i++)
        {
            Outline outline = slotBackgroundImages[i].GetComponent<Outline>();
            if (outline == null) {
                continue;
            }
            outline.effectColor = selectionOutlineColor;
            outline.enabled = (i == currentSelectedVisualSlot);
        }
    }

    private void RefreshInventoryDisplay()
    {
        if (PlayerInventory.Instance == null) return;

        IReadOnlyList<InventoryEntry> entries = PlayerInventory.Instance.GetAllEntries();
        int itemCount = entries.Count;

        for (int i = 0; i < slotBackgroundImages.Count; i++)
        {
            Image slotBG = slotBackgroundImages[i];
            Image iconImg = (i < iconImages.Count) ? iconImages[i] : null;

            // <--- MUDANÇA: Define a cor de fundo padrão para todos os slots.
            // Esta linha é redundante se já feito no Awake e a cor não mudar dinamicamente,
            // mas mantê-la aqui garante consistência caso algo externo altere a cor.
            slotBG.color = universalSlotBackgroundColor;

            if (i < itemCount) // Se este slot da UI corresponde a um item no inventário
            {
                InventoryEntry currentEntry = entries[i];
                if (currentEntry.itemDefinition == null)
                {
                    // <--- MUDANÇA: Não é mais necessário mudar a cor de fundo para emptySlotColor aqui.
                    // A cor de fundo já é universalSlotBackgroundColor.
                    if (iconImg != null) iconImg.gameObject.SetActive(false);
                    continue;
                }

                if (iconImg != null)
                {
                    iconImg.gameObject.SetActive(true);
                    iconImg.color = Color.white; // Garante que o ícone não seja tingido

                    // <--- MUDANÇA: Lógica para definir o sprite do ícone
                    if (currentEntry.itemDefinition is TotemData totemData && currentEntry.totem_IsTrue.HasValue)
                    {
                        // É um Totem com estado definido
                        bool state = currentEntry.totem_IsTrue.Value;
                        Sprite totemSprite = state ? totemData.UiIcon_TrueState : totemData.UiIcon_FalseState;

                        if (totemSprite != null)
                        {
                            iconImg.sprite = totemSprite;
                        }
                        else
                        {
                            // Fallback: Se o sprite específico do estado não existir, usar o ícone genérico do totem
                            // ou mostrar um placeholder/aviso. Por ora, usaremos o ícone genérico.
                            Debug.LogWarning($"InventoryUI: Totem '{totemData.name}' (Estado: {state}) não possui UiIcon atribuído. Usando ícone padrão.");
                            iconImg.sprite = totemData.Icon; // Ou null, se preferir que nada apareça
                        }
                    }
                    else
                    {
                        // Item genérico ou Totem sem estado definido (usa o ícone padrão do ItemDefinition)
                        iconImg.sprite = currentEntry.itemDefinition.Icon;
                    }

                    // Se, após todas as tentativas, o sprite ainda for nulo, desative o ícone.
                    if (iconImg.sprite == null)
                    {
                        Debug.LogWarning($"InventoryUI: Ícone final para o item '{currentEntry.itemDefinition.name}' (Slot {i}) é NULO. Desativando imagem do ícone.");
                        iconImg.gameObject.SetActive(false);
                    }
                }
                // <--- MUDANÇA: Bloco de configuração da cor de fundo do slot foi removido daqui,
                // pois a cor de fundo é agora universal e definida no início do loop.
            }
            else // Este slot da UI está além da quantidade de itens no inventário (slot vazio)
            {
                // <--- MUDANÇA: Não é mais necessário mudar a cor de fundo para emptySlotColor aqui.
                if (iconImg != null)
                {
                    iconImg.gameObject.SetActive(false);
                    iconImg.sprite = null;
                }
            }
        }

        if (currentSelectedVisualSlot >= itemCount)
        {
            currentSelectedVisualSlot = (itemCount > 0) ? 0 : -1;
            if (PlayerInventory.Instance != null) PlayerInventory.Instance.UpdateSelectedUIIndex(currentSelectedVisualSlot);
        }
        
        UpdateSelectionVisuals();
    }
}
