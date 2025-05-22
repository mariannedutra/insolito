// TotemData.cs
using UnityEngine;

[CreateAssetMenu(fileName = "NewTotem", menuName = "Items/Totem", order = 1)]
public class TotemData : ItemData // Herda de ItemData (que tem 'iconSprite' e a propriedade 'Icon')
{
    [Header("Aparência do Totem no Mundo")]
    [Tooltip("Sprite para o totem no mundo quando ele é inerentemente Verdadeiro (se aplicável).")]
    [SerializeField] private Sprite trueTotemSprite; 
    [Tooltip("Sprite para o totem no mundo quando ele é inerentemente Falso (se aplicável).")]
    [SerializeField] private Sprite falseTotemSprite; 

    [Header("Ícones para UI (Estado Específico)")]
    [Tooltip("Ícone para a UI quando este tipo de totem está no estado FALSO.")]
    [SerializeField] private Sprite uiIcon_FalseState;
    [Tooltip("Ícone para a UI quando este tipo de totem está no estado VERDADEIRO.")]
    [SerializeField] private Sprite uiIcon_TrueState; 

    // Propriedades para os sprites de aparência no mundo
    public Sprite TrueSprite => trueTotemSprite;
    public Sprite FalseSprite => falseTotemSprite;

    // Propriedades para os ícones de UI com estado específico
    public Sprite UiIcon_TrueState => uiIcon_TrueState;
    public Sprite UiIcon_FalseState => uiIcon_FalseState;

    // NOTA: A propriedade 'public Sprite Icon => iconSprite;' é herdada de ItemData.
    // Configure o campo 'Icon Sprite' (que aparecerá no Inspector devido à ItemData)
    // com um ícone genérico para este tipo de totem (ex: uma coruja sem cor V/F específica).
    // Este ícone genérico pode ser usado na UI principal do inventário.
    // Os UiIcon_TrueState e UiIcon_FalseState serão usados pelo ChallengeUISlot.
}