// LogicalChallengeData.cs
using UnityEngine;
using System.Collections.Generic; // Para List<>

[CreateAssetMenu(fileName = "NewLogicalChallenge", menuName = "Challenges/Logical Challenge Data")]
public class LogicalChallengeData : ScriptableObject
{
    [Header("Identificação do Desafio")]
    [Tooltip("ID único para este desafio (ex: L01_TUT_IMPLICATION).")]
    public string challengeID;

    [Tooltip("Nome amigável do desafio, pode ser exibido na UI.")]
    public string challengeName = "Novo Desafio Lógico";

    [Header("Apresentação na UI")]
    [TextArea(3, 5)]
    [Tooltip("Descrição ou fórmula a ser exibida no painel do desafio (ex: P → Q, P ⊢ Q).")]
    public string uiDescription = "Complete a fórmula.";

    [Header("Configuração dos Slots do Desafio")]
    [Tooltip("Lista ordenada dos 'espaços' que o jogador precisa preencher com itens/totens.")]
    public List<ChallengeSlotData> slots = new List<ChallengeSlotData>();

    [Header("Lógica de Solução")]
    [Tooltip("Referência ao ScriptableObject que define como este desafio é validado.")]
    public LogicalSolutionRule solutionRule; // Arraste uma instância de OrderedExactMatchSolution (ou outra) aqui

    [Header("Recompensas")]
    [Tooltip("Lista de recompensas a serem concedidas ao jogador após completar o desafio com sucesso.")]
    public List<ChallengeReward> rewardsOnSuccess = new List<ChallengeReward>();

    [Header("Configuração em Caso de Falha")]
    [Tooltip("Se os itens submetidos devem ser devolvidos ao inventário do jogador em caso de falha na tentativa.")]
    public bool returnItemsOnFail = true;
}