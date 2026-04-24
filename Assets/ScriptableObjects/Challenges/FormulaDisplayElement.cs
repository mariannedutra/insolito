// FormulaDisplayElement.cs
using UnityEngine;

[System.Serializable]
public class FormulaDisplayElement
{
    public enum ElementType
    {
        PlayerInputSlot,  // Um slot interativo para o jogador colocar um totem
        FixedItemIcon,    // Um ícone de item/totem fixo, já parte da fórmula (ex: um P conhecido)
        OperatorIcon,     // Um ícone para um operador lógico (ex: →, ∧, ¬)
        Parenthesis,      // Para parênteses ou outros símbolos de agrupamento
        DescriptiveText   // Um texto simples (ex: "⊢", ou rótulos)
    }

    [Tooltip("Tipo deste elemento na fórmula visual.")]
    public ElementType type = ElementType.PlayerInputSlot;

    [Header("Configuração Condicional")]
    [Tooltip("Para PlayerInputSlot: Índice que mapeia para a lista 'Slots' em LogicalChallengeData. Este slot da fórmula corresponde àquele 'ChallengeSlotData'.")]
    public int playerSlotDataIndex = 0; // Usado se type == PlayerInputSlot

    [Tooltip("Para FixedItemIcon, OperatorIcon, Parenthesis: O sprite a ser exibido.")]
    public Sprite iconToDisplay; // Usado se type == FixedItemIcon, OperatorIcon, Parenthesis

    [Tooltip("Para DescriptiveText ou se o operador/parêntese for texto: O texto a ser exibido.")]
    public string textToDisplay; // Usado se type == DescriptiveText

    [Tooltip("Multiplicador visual para icones fixos e operadores. Use 1 para tamanho padrao.")]
    public float iconScaleMultiplier = 1f;
}
