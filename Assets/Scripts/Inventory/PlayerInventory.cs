// PlayerInventory.cs
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PlayerInventory : Singleton<PlayerInventory>
{
    [Header("Configuração de Inventário")]
    [SerializeField]
    private int maxSlots = 8; // Limite de quantos itens o jogador pode carregar

    [Tooltip("Permitir múltiplas instâncias do mesmo ItemData no inventário? Para totens, um Totem Verdadeiro e um Falso do mesmo tipo são considerados distintos.")]
    [SerializeField]
    private bool allowDuplicates = true;

    [Header("Debug")]
    [SerializeField]
    private List<InventoryEntry> inventory = new List<InventoryEntry>(); // Usa a nova InventoryEntry

    // Evento disparado sempre que o inventário mudar
    public delegate void InventoryChanged();
    public event InventoryChanged OnInventoryChanged;

    // Para gerenciar o item atualmente selecionado pela UI
    private int currentSelectedUIIndex = -1;

    protected override void Awake()
    {
        base.Awake();
        inventory = new List<InventoryEntry>();
    }

    /// <summary>
    /// Tenta adicionar um novo Totem ao inventário.
    /// </summary>
    /// <param name="totemData">O ScriptableObject do totem.</param>
    /// <param name="isTrueValue">O estado lógico do totem (Verdadeiro/Falso).</param>
    /// <returns>True se adicionado com sucesso, False caso contrário.</returns>
    public bool AddTotemEntry(TotemData totemData, bool isTrueValue) // MUDANÇA: Nome e lógica adaptados
    {
        if (totemData == null)
        {
            Debug.LogError("PlayerInventory: Tentativa de adicionar TotemData nulo.");
            return false;
        }

        if (inventory.Count >= maxSlots)
        {
            Debug.LogWarning("PlayerInventory: Inventário cheio!");
            // Opcional: Disparar um evento OnInventoryFull?.Invoke();
            return false;
        }

        if (!allowDuplicates && HasTotemEntry(totemData, isTrueValue))
        {
            Debug.LogWarning($"PlayerInventory: Totem '{totemData.Name}' ({(isTrueValue ? "Verdadeiro" : "Falso")}) já existe e duplicatas não são permitidas.");
            return false;
        }

        var entry = new InventoryEntry(totemData, isTrueValue);
        inventory.Add(entry);

        Debug.Log($"PlayerInventory: Adicionado Totem '{totemData.Name}' ({(isTrueValue ? "Verdadeiro" : "Falso")}). Total de itens: {inventory.Count}");
        OnInventoryChanged?.Invoke();
        return true;
    }

    /// <summary>
    /// Tenta adicionar um item genérico (não-totem) ao inventário.
    /// </summary>
    /// <param name="itemData">O ScriptableObject do item.</param>
    /// <returns>True se adicionado com sucesso, False caso contrário.</returns>
    public bool AddItemEntry(ItemData itemData) // NOVO: Método para itens genéricos
    {
        if (itemData == null)
        {
            Debug.LogError("PlayerInventory: Tentativa de adicionar ItemData nulo.");
            return false;
        }

        if (itemData is TotemData)
        {
            Debug.LogError($"PlayerInventory: Para adicionar totens, use AddTotemEntry(). Item: {itemData.Name}");
            return false;
        }

        if (inventory.Count >= maxSlots)
        {
            Debug.LogWarning("PlayerInventory: Inventário cheio!");
            return false;
        }

        if (!allowDuplicates && HasItemEntry(itemData))
        {
            Debug.LogWarning($"PlayerInventory: Item '{itemData.Name}' já existe e duplicatas não são permitidas.");
            return false;
        }

        var entry = new InventoryEntry(itemData);
        inventory.Add(entry);

        Debug.Log($"PlayerInventory: Adicionado Item '{itemData.Name}'. Total de itens: {inventory.Count}");
        OnInventoryChanged?.Invoke();
        return true;
    }

    /// <summary>
    /// Verifica se um totem específico (com seu estado lógico) existe no inventário.
    /// </summary>
    public bool HasTotemEntry(TotemData totemData, bool isTrueValue) // MUDANÇA: Adaptado
    {
        if (totemData == null) return false;
        return inventory.Any(e => e.itemDefinition == totemData && e.totem_IsTrue == isTrueValue);
    }

    /// <summary>
    /// Verifica se um item genérico (baseado no seu ItemData) existe no inventário.
    /// </summary>
    public bool HasItemEntry(ItemData itemData) // NOVO: Para itens genéricos
    {
        if (itemData == null) return false;
        // Não verifica totem_IsTrue aqui, pois é para itens genéricos ou qualquer totem independentemente do estado
        return inventory.Any(e => e.itemDefinition == itemData);
    }

    public bool RemoveTotemEntry(TotemData totemData, bool isTrueValue) // MUDANÇA: Adaptado
    {
        if (totemData == null) return false;
        int indexToRemove = inventory.FindIndex(e => e.itemDefinition == totemData && e.totem_IsTrue == isTrueValue);

        if (indexToRemove != -1)
        {
            inventory.RemoveAt(indexToRemove);
            Debug.Log($"PlayerInventory: Removido Totem '{totemData.Name}' ({(isTrueValue ? "Verdadeiro" : "Falso")}).");
            OnInventoryChanged?.Invoke();
            // Se o item removido era o selecionado, limpa a seleção
            if(currentSelectedUIIndex == indexToRemove || currentSelectedUIIndex >= inventory.Count) {
                UpdateSelectedUIIndex(-1); // Limpa ou ajusta a seleção
            }
            return true;
        }
        return false;
    }
    public bool RemoveItemEntry(ItemData itemData) // NOVO: Para itens genéricos
    {
        if (itemData == null) return false;
        int indexToRemove = inventory.FindIndex(e => e.itemDefinition == itemData);

        if (indexToRemove != -1)
        {
            inventory.RemoveAt(indexToRemove);
            Debug.Log($"PlayerInventory: Removido Item '{itemData.Name}'.");
            OnInventoryChanged?.Invoke();
            // Se o item removido era o selecionado, limpa a seleção
            if(currentSelectedUIIndex == indexToRemove || currentSelectedUIIndex >= inventory.Count) {
                 UpdateSelectedUIIndex(-1); // Limpa ou ajusta a seleção
            }
            return true;
        }
        return false;
    }


    /// <summary>
    /// Retorna uma cópia somente leitura da lista de inventário.
    /// </summary>
    public IReadOnlyList<InventoryEntry> GetAllEntries()
    {
        return inventory.AsReadOnly();
    }

    /// <summary>
    /// Limpa o inventário, removendo todos os itens.
    /// </summary>

    public void Clear()
    {
        inventory.Clear();
        UpdateSelectedUIIndex(-1); // Limpa a seleção
        Debug.Log("PlayerInventory: Inventário limpo.");
        OnInventoryChanged?.Invoke();
    }


    // --- Gerenciamento do Item Selecionado ---
    public void UpdateSelectedUIIndex(int uiIndex) // NOVO (ou formalizado)
    {
        if (uiIndex >= 0 && uiIndex < inventory.Count)
        {
            currentSelectedUIIndex = uiIndex;
        }
        else
        {
            currentSelectedUIIndex = -1; 
        }
    }

    /// <summary>
    /// Obtém a InventoryEntry do item atualmente selecionado na UI.
    /// Retorna null se nenhum item válido estiver selecionado.
    /// </summary>
    public InventoryEntry? GetSelectedItem() // NOVO (ou formalizado)
    {
        if (currentSelectedUIIndex >= 0 && currentSelectedUIIndex < inventory.Count)
        {
            return inventory[currentSelectedUIIndex];
        }
        return null;
    }

    /// <summary>
    /// Inverte o valor lógico do totem atualmente selecionado, se houver um.
    /// </summary>
    /// <returns>True se o valor foi invertido, False caso contrário.</returns>
    public bool InvertSelectedTotemValue() // MUDANÇA: Lógica interna adaptada
    {
        if (currentSelectedUIIndex < 0 || currentSelectedUIIndex >= inventory.Count)
        {
            // Nenhum item selecionado ou índice inválido
            return false;
        }

        InventoryEntry currentEntry = inventory[currentSelectedUIIndex]; // Obtém uma cópia da struct

        if (currentEntry.itemDefinition is TotemData && currentEntry.totem_IsTrue.HasValue)
        {
            // Modifica a cópia
            bool newBoolValue = !currentEntry.totem_IsTrue.Value;
            
            // Cria uma nova entrada com o valor invertido
            InventoryEntry newEntryState = new InventoryEntry(currentEntry.itemDefinition as TotemData, newBoolValue);

            // ANTES de substituir, verifique a regra `allowDuplicates` se a nova entrada já existe (e não é a mesma que estamos modificando)
            if (!allowDuplicates) {
                // Contamos quantas instâncias do NOVO estado existem.
                // Se houver alguma, e ela NÃO for a que estamos prestes a substituir (currentSelectedUIIndex), então é uma duplicata proibida.
                bool newEntryAlreadyExistsElsewhere = false;
                for(int i=0; i < inventory.Count; i++) {
                    if (i == currentSelectedUIIndex) continue; // Ignora o slot que estamos modificando
                    if (inventory[i].itemDefinition == newEntryState.itemDefinition && inventory[i].totem_IsTrue == newEntryState.totem_IsTrue) {
                        newEntryAlreadyExistsElsewhere = true;
                        break;
                    }
                }

                if (newEntryAlreadyExistsElsewhere) {
                    Debug.LogWarning($"PlayerInventory: Não é possível inverter o totem '{currentEntry.itemDefinition.Name}'. O estado resultante ({(newBoolValue ? "Verdadeiro" : "Falso")}) já existe e duplicatas não são permitidas.");
                    return false;
                }
            }
            
            // Reatribui a struct modificada de volta à lista na posição correta
            inventory[currentSelectedUIIndex] = newEntryState;
            
            Debug.Log($"PlayerInventory: Totem '{currentEntry.itemDefinition.Name}' no slot {currentSelectedUIIndex} invertido para {(newBoolValue ? "Verdadeiro" : "Falso")}.");
            OnInventoryChanged?.Invoke(); // Notifica a UI e outros sistemas
            return true;
        }
        // O item selecionado não é um totem ou seu estado é nulo
        return false;
    }

    /// <summary>
    /// Tenta consumir um uso do item atualmente selecionado no inventário.
    /// Se for o último uso e o item for configurado para ser destruído, ele será removido.
    /// </summary>
    /// <param name="consumedItemEntry">Retorna os detalhes da InventoryEntry consumida (com usesRemaining atualizado, ou como era antes da remoção).</param>
    /// <returns>True se um uso do item foi consumido com sucesso (mesmo que o item não seja removido), False caso contrário (nenhum item selecionado, sem usos, etc.).</returns>
    public bool ConsumeSelectedItem(out InventoryEntry consumedItemEntry)
    {
        consumedItemEntry = default; // Valor padrão para o parâmetro out

        if (currentSelectedUIIndex < 0 || currentSelectedUIIndex >= inventory.Count)
        {
            Debug.LogWarning("PlayerInventory.ConsumeSelectedItem: Nenhum item selecionado ou índice inválido.");
            return false;
        }

        InventoryEntry entryToConsume = inventory[currentSelectedUIIndex]; // Obtém uma cópia da struct

        if (entryToConsume.itemDefinition == null)
        {
            Debug.LogError("PlayerInventory.ConsumeSelectedItem: Item selecionado tem ItemDefinition nulo.", this);
            return false; // Não deveria acontecer com a lógica de adição atual
        }

        // Verifica se o item tem usos finitos e se acabaram
        if (entryToConsume.usesRemaining == 0) // Já sem usos (não int.MaxValue para infinito)
        {
            Debug.Log($"PlayerInventory.ConsumeSelectedItem: Item '{entryToConsume.itemDefinition.Name}' não tem mais usos restantes.");
            // Se ele não tem usos e ainda está no inventário, algo está errado,
            // ou ele não é 'destroyOnMaxUses' e simplesmente não pode mais ser usado.
            // De qualquer forma, não pode ser "consumido" novamente.
            consumedItemEntry = entryToConsume; // Retorna o estado atual
            return false; 
        }

        // Se tem usos infinitos (int.MaxValue), não decrementa
        if (entryToConsume.usesRemaining != int.MaxValue)
        {
            entryToConsume.usesRemaining--;
        }

        consumedItemEntry = entryToConsume; // Guarda o estado após o possível decremento para o out param


        if (entryToConsume.usesRemaining <= 0 && entryToConsume.itemDefinition.DestroyOnMaxUses)
        {
            // Remove o item da lista se os usos acabaram e ele deve ser destruído
            inventory.RemoveAt(currentSelectedUIIndex);
            Debug.Log($"PlayerInventory.ConsumeSelectedItem: Item '{consumedItemEntry.itemDefinition.Name}' consumido totalmente e removido do inventário.");

            // Se o item removido era o selecionado, precisamos atualizar a seleção
            // A UI será atualizada pelo OnInventoryChanged, mas a seleção lógica precisa ser cuidada.
            // Se o próximo item na lista for selecionado, ou o anterior, ou nada.
            // Por simplicidade, vamos resetar a seleção. A UI pode ter uma lógica mais inteligente.
            UpdateSelectedUIIndex(-1); // Reseta a seleção lógica
        }
        else
        {
            // Atualiza a entrada na lista com os usos restantes (structs precisam ser reatribuídas)
            inventory[currentSelectedUIIndex] = entryToConsume;
            Debug.Log($"PlayerInventory.ConsumeSelectedItem: Uso do item '{entryToConsume.itemDefinition.Name}' consumido. Usos restantes: {entryToConsume.usesRemaining}.");
        }

        OnInventoryChanged?.Invoke(); // Notifica a UI e outros sistemas
        return true; // Um uso foi processado com sucesso
    }

    public bool ForceAddItem(InventoryEntry entryToAdd)
    {
        // Este método tenta adicionar uma InventoryEntry diretamente.
        // Pode precisar adaptar a lógica de AddTotemEntry/AddItemEntry ou criar uma nova.
        // Por simplicidade, vamos tentar chamar os métodos existentes.
        // Cuidado: usesRemaining em entryToAdd pode já estar decrementado.
        // A lógica ideal seria restaurar o item como ele era ANTES do consumo.
        // Para isso, ConsumeSelectedItem deveria retornar o estado *antes* do consumo se a ideia é uma devolução perfeita.
        // Por ora, vamos adicionar o que foi passado:

        Debug.LogWarning($"PlayerInventory.ForceAddItem: Tentando adicionar item '{entryToAdd.itemDefinition.Name}' de volta. Usos restantes: {entryToAdd.usesRemaining}. Este método pode precisar de refinamento para restaurar o estado original do item.");

        if (entryToAdd.itemDefinition is TotemData td && entryToAdd.totem_IsTrue.HasValue)
        {
            // Se o AddTotemEntry não considerar usesRemaining, esta adição pode resetar os usos.
            // Idealmente, AddTotemEntry poderia ter um parâmetro opcional para usesRemaining.
            return AddTotemEntry(td, entryToAdd.totem_IsTrue.Value);
        }
        else if (entryToAdd.itemDefinition != null)
        {
            return AddItemEntry(entryToAdd.itemDefinition);
            // Similarmente, AddItemEntry pode não considerar usesRemaining de uma entrada existente.
        }
        return false;
    }

    // Em PlayerInventory.cs (temporário para debug)
    public ItemData testItem1_singleUse; // Arraste seu ItemData de uso único aqui no Inspector
    public ItemData testItem2_multiUse; // Arraste seu ItemData de multi-uso
    public ItemData testItem3_infiniteUse; // Arraste seu ItemData de uso infinito

    // Chame este método de algum lugar, por exemplo, no Start do PlayerController ou de um script de teste
    public void AddTestItems()
    {
        if (testItem1_singleUse != null) AddItemEntry(testItem1_singleUse);
        if (testItem2_multiUse != null) AddItemEntry(testItem2_multiUse);
        if (testItem3_infiniteUse != null) AddItemEntry(testItem3_infiniteUse);
    }
}

