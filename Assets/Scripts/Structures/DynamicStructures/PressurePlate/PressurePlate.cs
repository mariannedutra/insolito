using System;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class PressurePlate : DynamicStructure
{
    [Header("PressurePlate Settings")]
    [Tooltip("Valor lógico inicial (true = V, false = F)")]
    [SerializeField] private bool initialValue = false;

    [Header("PressurePlate Sprites")]
    [Tooltip("Valor TRUE e inativo (antes de pisar)")]
    [SerializeField] private Sprite trueInactiveSprite;
    [Tooltip("Valor TRUE e ativo (após pisar)")]
    [SerializeField] private Sprite trueActiveSprite;
    [Tooltip("Valor FALSE e inativo")]
    [SerializeField] private Sprite falseInactiveSprite;
    [Tooltip("Valor FALSE e ativo")]
    [SerializeField] private Sprite falseActiveSprite;

    public bool Value { get; private set; }
    public event Action<PressurePlate> OnPlateToggled;

    private SpriteRenderer _sr;
    private bool previewState;

    private void Awake()
    {
        _sr = GetComponent<SpriteRenderer>();

        Value = initialValue;
        previewState = false;
        isActive = false;

        UpdateRender(isActive);
    }


    /// <summary>
    /// Chamado pelo manager para definir V/F em runtime.
    /// </summary>
    public void SetValue(bool value)
    {
        initialValue = value;
        Value = value;
        isActive = false;
        previewState = false;
        UpdateRender(isActive);
    }

    /// <summary>
    /// Obrigatório para implementar o membro abstrato.
    /// Aqui não fazemos nada porque o toggle é tratado nos triggers.
    /// </summary>
    public override void Interact(PlayerController player)
    {
        // Intencionalmente vazio o OnTriggerExit2D já faz Activate/Deactivate + OnPlateToggled...
    }

    public override void Activate()
    {
        isActive = true;
        UpdateRender(true);
    }

    public override void Deactivate()
    {
        isActive = false;
        UpdateRender(false);
    }

    private void UpdateRender(bool active)
    {
        if (trueActiveSprite && trueInactiveSprite && falseActiveSprite && falseInactiveSprite)
        {
            _sr.sprite = Value
                ? (active ? trueActiveSprite : trueInactiveSprite)
                : (active ? falseActiveSprite : falseInactiveSprite);
            _sr.color = Color.white;
        }
        else
        {
            _sr.color = !active
                ? Color.gray
                : (Value ? Color.black : Color.white);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !RequiresExplicitInteraction)
        {
            previewState = !isActive;
            UpdateRender(previewState);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !RequiresExplicitInteraction)
        {
            if (previewState != isActive)
            {
                if (previewState) Activate();
                else Deactivate();

                OnPlateToggled?.Invoke(this);
            }
        }
    }
}
