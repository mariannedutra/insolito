// ChallengeReward.cs
using UnityEngine;

public abstract class ChallengeReward : ScriptableObject
{
    [TextArea(2,4)]
    public string rewardDescription = "Descrição da recompensa."; 

    /// <summary>
    /// Executa a lógica para conceder esta recompensa ao jogador.
    /// </summary>
    /// <param name="player">O PlayerController que completou o desafio (pode ser nulo se a recompensa for global).</param>
    public abstract void GrantReward(PlayerController player);
}