using UnityEngine;

public class TotemPickup : MonoBehaviour {
    public TotemData totemData; // Referência para os dados do totem

    private void OnTriggerEnter2D(Collider2D collision) {
        if (collision.CompareTag("Player")) {
            // Adiciona o totem ao inventário
            // InventoryManager.Instance.AddItem(totemData);
            // Opcional: reproduza um som ou efeito de coleta
            // Remove o totem da cena
            Destroy(gameObject);
        }
    }
}
