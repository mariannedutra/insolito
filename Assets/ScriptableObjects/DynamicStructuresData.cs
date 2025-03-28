using System;
using UnityEngine;

/// <summary>
/// ScriptableObject to hold data for dynamic structures.
/// </summary>
[CreateAssetMenu(fileName = "DynamicStructureSettings", menuName = "Structures/DynamicStructureSettings")]
public class DynamicStructureData : ScriptableObject
{
    public enum StructureTypes
    {
        LogicPortal,
        Door,
        Lever,
        Button
    }

    [Header("Dynamic Structure Settings")]
    [SerializeField] private string structureName;
    [TextArea(3, 5)] [SerializeField] private string description;
    [SerializeField] private StructureTypes structureType;

    [Header("Sprites")]
    [SerializeField] private Sprite onStructureSprite;
    [SerializeField] private Sprite offStructureSprite;

    public string StructureName => structureName;
    public string Description => description;
    public StructureTypes StructureType => structureType;
    public Sprite OnStructureSprite => onStructureSprite;
    public Sprite OffStructureSprite => offStructureSprite;
}