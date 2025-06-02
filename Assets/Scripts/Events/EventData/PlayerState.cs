// Scripts/EventData/PlayerState.cs
// Dados do jogador. Renomeei para PlayerState para evitar conflito com a classe PlayerController.
[System.Serializable]
public struct PlayerState
{
    public string location;     // Nome da cena ou área onde o jogador está
    public Position position;   // Posição exata do jogador
    public string[] inventory;  // Lista de nomes ou IDs dos itens no inventário

    public PlayerState(string location, Position position, string[] inventory)
    {
        this.location = location;
        this.position = position;
        this.inventory = inventory;
    }
}