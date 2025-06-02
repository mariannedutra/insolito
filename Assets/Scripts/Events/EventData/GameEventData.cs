// Scripts/EventData/GameEventData.cs
// Evento genérico do jogo. Renomeei para GameEventData.
[System.Serializable]
public struct GameEventData // Usar struct se a maioria dos eventos não precisar de 'success' opcional complexo.
                           // Se precisar de mais flexibilidade ou herança, poderia ser uma classe base e classes derivadas.
{
    public string type;         // 'observacao', 'analise', 'tentativa'
    public string description;  // Descrição do que aconteceu
    public string location;     // Cena/área onde o evento ocorreu
    public Position position;   // Posição exata do evento (pode ser a do jogador ou do objeto de interação)
    
    // Para o campo opcional 'success', temos algumas opções em C#:
    // 1. Usar um bool? (nullable boolean): bool? success;
    // 2. Ter um campo booleano extra para indicar se 'success' é relevante: bool hasSuccessData;
    // Por simplicidade e alinhamento com o 'só presente em tentativa', vamos usar bool?
    public bool? success;       // Só é preenchido para eventos do tipo 'tentativa'

    // Construtor para eventos sem 'success' (observacao, analise)
    public GameEventData(string type, string description, string location, Position position)
    {
        this.type = type;
        this.description = description;
        this.location = location;
        this.position = position;
        this.success = null; // Ou pode ser omitido se você tiver construtores diferentes
    }

    // Construtor para eventos de 'tentativa' que incluem 'success'
    public GameEventData(string type, string description, string location, Position position, bool success)
    {
        this.type = type;
        this.description = description;
        this.location = location;
        this.position = position;
        this.success = success;
    }
}