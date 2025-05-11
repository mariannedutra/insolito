// ChallengeSlotData.cs
using UnityEngine;

[System.Serializable] // Permite que seja editado no Inspector quando parte de outra classe (ex: LogicalChallengeData)
public class ChallengeSlotData
{
    [Tooltip("Nome ou identificador para este slot (ex: P, Q, Premissa 1). Usado para referência e debug.")]
    public string slotIdentifier = "Slot";

    [Tooltip("O tipo de item esperado neste slot (ex: Totem, Chave).")]
    public ItemType expectedItemType = ItemType.Totem; // Assume que ItemType.cs já existe

    [Tooltip("Opcional: Se um item específico (ex: Totem da Coruja) é necessário. Deixe nulo para aceitar qualquer item do 'expectedItemType'.")]
    public ItemData expectedSpecificItem = null;

    [Tooltip("Opcional: Se o item for um Totem, qual o estado lógico (Verdadeiro/Falso) esperado. Ignorado se não for um totem ou se não houver requisito de estado.")]
    public bool expectedTotemStateIsTruly = true; // Padrão, mas só relevante se for totem e o desafio se importar com o estado

    [Tooltip("Define se o estado do totem (Verdadeiro/Falso) é um requisito para este slot. Se falso, qualquer estado do totem (do tipo correto) é aceito.")]
    public bool requireSpecificTotemState = true; // Por padrão, se for um totem, o estado importa

    [Tooltip("Opcional: Ícone a ser exibido no slot vazio na UI do desafio.")]
    public Sprite uiPlaceholderIcon = null;
}