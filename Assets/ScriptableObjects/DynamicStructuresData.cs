using System;
using UnityEngine;

[CreateAssetMenu(fileName = "DynamicStructuresData", menuName = "GameSettings/DynamicStructuresData")]
public class DynamicStructuresData : GameObjectData
{
    public enum StructureTypes
    {
        LogicPortal,
        Door,
        Lever,
        PressurePlate
    }

    [Header("Dynamic Structure Settings")]
    [SerializeField] private StructureTypes structureType;

    [Header("Sprites")]
    [SerializeField] private Sprite onStructureSprite;
    [SerializeField] private Sprite offStructureSprite;

    public StructureTypes StructureType => structureType;
    public Sprite OnStructureSprite => onStructureSprite;
    public Sprite OffStructureSprite => offStructureSprite;
}