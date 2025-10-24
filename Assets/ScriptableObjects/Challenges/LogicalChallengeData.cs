// LogicalChallengeData.cs
using UnityEngine;
using System.Collections.Generic; // Para List<>

[CreateAssetMenu(fileName = "NewLogicalChallenge", menuName = "Challenges/Logical Challenge Data")]
public class LogicalChallengeData : ScriptableObject
{
    [Header("Identificacao do Desafio")]
    [Tooltip("ID unico para este desafio (ex: L01_TUT_IMPLICATION).")]
    public string challengeID;

    [Tooltip("Nome amigavel do desafio, pode ser exibido na UI.")]
    public string challengeName = "Novo Desafio Logico";

    [Header("Apresentacao na UI")]
    [TextArea(3, 5)]
    [Tooltip("Descricao ou formula exibida no painel do desafio (ex: P -> Q, P |- Q).")]
    public string uiDescription = "Complete a formula.";

    [Header("Configuracao dos Slots Interativos")]
    [Tooltip("Define os slots que o jogador precisa preencher. A ordem aqui importa se 'playerSlotDataIndex' em FormulaDisplayElement fizer referencia a eles.")]
    public List<ChallengeSlotData> playerSlots = new List<ChallengeSlotData>();

    [Header("Configuracao da Exibicao da Formula na UI")]
    [Tooltip("Define como a formula completa aparece, misturando slots do jogador, icones fixos e operadores.")]
    public List<FormulaDisplayElement> formulaDisplaySequence = new List<FormulaDisplayElement>();

    [Header("Logica de Solucao")]
    [Tooltip("ScriptableObject que valida o desafio (OrderedExactMatchSolution, ModusPonens etc.).")]
    public LogicalSolutionRule solutionRule;

    [Header("Recompensas")]
    [Tooltip("Recompensas concedidas ao jogador quando o desafio e resolvido.")]
    public List<ChallengeReward> rewardsOnSuccess = new List<ChallengeReward>();

    [Header("Configuracao em Caso de Falha")]
    [Tooltip("Se os itens submetidos devem ser devolvidos ao inventario do jogador em caso de falha.")]
    public bool returnItemsOnFail = true;

    [Tooltip("Tempo (em segundos) removido quando o jogador falha.")]
    public float timePenaltyOnFail = 60f;
}
