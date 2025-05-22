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

    [Header("Configuração dos Slots Interativos")]
    [Tooltip("Define os slots que o JOGADOR precisa preencher. A ordem aqui é importante se 'playerSlotDataIndex' em FormulaDisplayElement se refere a estes.")]
    public List<ChallengeSlotData> playerSlots = new List<ChallengeSlotData>(); // MUDANÇA: Renomeado de 'slots' para 'playerSlots' para clareza

    // NOVO: Define a sequência completa de elementos visuais para a fórmula na UI
    [Header("Configuração da Exibição da Fórmula na UI")]
    [Tooltip("Define como a fórmula completa é exibida, misturando slots do jogador, ícones fixos e operadores.")]
    public List<FormulaDisplayElement> formulaDisplaySequence = new List<FormulaDisplayElement>();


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