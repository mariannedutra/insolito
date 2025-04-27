using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PlayerInventory : Singleton<PlayerInventory>
{
    [Header("Configuração de Inventário")]
    [SerializeField]
    private int maxSlots = 8;         // Limite de quantos totens o jogador pode carregar

    [SerializeField]
    private bool allowDuplicates = true;  // Permitir múltiplos do mesmo totem?

    [Header("Debug")]
    [SerializeField]
    private List<InventoryEntry> inventory = new List<InventoryEntry>();

    // Evento disparado sempre que o inventário mudar
    public delegate void InventoryChanged();
    public event InventoryChanged OnInventoryChanged;

    protected override void Awake()
    {
        base.Awake();
        // Garante que nosso inventário começa vazio
        inventory = new List<InventoryEntry>();
    }

    /// <summary>
    /// Tenta adicionar um novo totem ao inventário.
    /// </summary>
    public bool AddEntry(TotemData data, bool isTrue)
    {
        // 1) Verifica limite de slots
        if (inventory.Count >= maxSlots)
        {
            Debug.LogWarning("Inventário cheio!");
            return false;
        }

        // 2) Se duplicatas não são permitidas, checa existência
        if (!allowDuplicates && HasEntry(data.Name, isTrue))
        {
            Debug.LogWarning($"Totem {data.Name} já coletado.");
            return false;
        }

        // 3) Cria e adiciona
        var entry = new InventoryEntry { Data = data, IsTrue = isTrue };
        inventory.Add(entry);

        Debug.Log($"Inventário: adicionado {data.Name} ({(isTrue ? "Preto" : "Branco")}). Total: {inventory.Count}");

        // 4) Dispara evento para UI ou outras classes reagirem
        OnInventoryChanged?.Invoke();
        return true;
    }

    /// <summary>
    /// Consulta se já existe um dado totem no inventário.
    /// </summary>
    public bool HasEntry(string name, bool isTrue)
    {
        return inventory.Any(e => e.Data.Name == name && e.IsTrue == isTrue);
    }

    /// <summary>
    /// Retorna cópia da lista de inventário (read-only).
    /// </summary>
    public IReadOnlyList<InventoryEntry> GetAllEntries()
    {
        return inventory.AsReadOnly();
    }

    /// <summary>
    /// Remove um totem (caso precise usá-lo num puzzle, etc).
    /// </summary>
    public bool RemoveEntry(string name, bool isTrue)
    {
        var entry = inventory.FirstOrDefault(e => e.Data.Name == name && e.IsTrue == isTrue);
        if (entry.Data == null) return false;

        inventory.Remove(entry);
        OnInventoryChanged?.Invoke();
        return true;
    }

    /// <summary>
    /// Limpa todo o inventário.
    /// </summary>
    public void Clear()
    {
        inventory.Clear();
        OnInventoryChanged?.Invoke();
    }
}
