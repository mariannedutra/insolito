// Scripts/EventData/GameState.cs
// Estado completo do jogo.
[System.Serializable]
public struct GameState
{
    public PlayerState player;
    public GameEventData[] eventStack; 
    public float? idleness_score;     

    public GameState(PlayerState player, GameEventData[] eventStack, float idlenessScore)
    {
        this.player = player;
        this.eventStack = eventStack;
        this.idleness_score = idlenessScore;
    }
}