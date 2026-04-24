using System;
using System.Collections.Generic;
using UnityEngine;

public class LogicalOperatorsTotemManager : MonoBehaviour
{
    private enum TotemFamily
    {
        Unknown,
        Owl,
        Ghost
    }

    [System.Serializable]
    private class ManagedTotem
    {
        public TotemController controller;
        public TotemFamily family;
        public Vector3 originalPosition;
        public Quaternion originalRotation;
        public Vector3 originalScale;
    }

    public static LogicalOperatorsTotemManager Instance { get; private set; }

    [Header("Totem Assets")]
    [SerializeField] private TotemData owlTotemData;
    [SerializeField] private TotemData ghostTotemData;

    [Header("Scene Respawn Rotation")]
    [SerializeField] private bool preferScenePlacedTotems = true;
    [SerializeField] private string[] owlSceneTotemNames = { "totem coruja 1", "totem coruja 2" };
    [SerializeField] private string[] ghostSceneTotemNames = { "totem fantasma 1", "totem fantasma 2" };

    [Header("Auto Setup Fallback")]
    [SerializeField] private bool autoPopulateMissingTotems = true;
    [SerializeField] private Vector3 owlTrueSpawn = new Vector3(-1.53f, 1.19f, 0f);
    [SerializeField] private Vector3 owlFalseSpawn = new Vector3(-3.15f, 1.19f, 0f);
    [SerializeField] private Vector3 ghostTrueSpawn = new Vector3(2.35f, 1.18f, 0f);
    [SerializeField] private Vector3 ghostFalseSpawn = new Vector3(0.42f, 1.18f, 0f);

    [Header("Failure Drop")]
    [SerializeField] private Vector3 dropOffset = new Vector3(0f, -2.1f, 0f);
    [SerializeField] private float dropSpacing = 0.9f;

    private readonly List<ManagedTotem> managedTotems = new List<ManagedTotem>();
    private readonly List<Vector3> owlRespawnAnchors = new List<Vector3>();
    private readonly List<Vector3> ghostRespawnAnchors = new List<Vector3>();
    private int owlRotationOffset;
    private int ghostRotationOffset;

    private static readonly string[] DefaultOwlNames = { "totem coruja 1", "totem coruja 2" };
    private static readonly string[] DefaultGhostNames = { "totem fantasma 1", "totem fantasma 2" };

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        CacheSceneRespawnAnchors();
    }

    private void Start()
    {
        TotemController[] sceneTotems = FindAllSceneTotems();
        NormalizeScenePlacedTotemStates(sceneTotems);
        bool hasCompleteScenePool = HasCompleteSceneTotemPool(sceneTotems);

        if (autoPopulateMissingTotems && !hasCompleteScenePool)
        {
            EnsureRequiredTotemsPresent(sceneTotems);
        }

        RebuildRegistry();
        EnsureRespawnAnchors();

        if (!hasCompleteScenePool)
        {
            RealignActiveSceneTotems(null);
        }
    }

    public void DropSubmittedTotemsNear(Transform dropTarget, IReadOnlyList<InventoryEntry?> submittedItems)
    {
        if (dropTarget == null || submittedItems == null)
        {
            return;
        }

        List<InventoryEntry> validEntries = ExtractTotemEntries(submittedItems);
        List<TotemController> droppedControllers = new List<TotemController>();

        for (int i = 0; i < validEntries.Count; i++)
        {
            if (!TryGetInactiveMatch(validEntries[i], out ManagedTotem managedTotem))
            {
                Debug.LogWarning($"LogicalOperatorsTotemManager: Nenhum totem inativo encontrado para dropar '{validEntries[i].itemDefinition?.Name}'.", this);
                continue;
            }

            float centeredIndex = i - ((validEntries.Count - 1) * 0.5f);
            Vector3 dropPosition = dropTarget.position + dropOffset + new Vector3(centeredIndex * dropSpacing, 0f, 0f);

            managedTotem.controller.transform.rotation = managedTotem.originalRotation;
            managedTotem.controller.transform.localScale = managedTotem.originalScale;
            RestoreManagedTotem(managedTotem, dropPosition);
            droppedControllers.Add(managedTotem.controller);
        }

        AdvanceRespawnRotation();
        RealignActiveSceneTotems(droppedControllers);
    }

    public void RestoreSubmittedTotemsToOriginalPositions(IReadOnlyList<InventoryEntry?> submittedItems)
    {
        if (submittedItems == null)
        {
            return;
        }

        List<InventoryEntry> validEntries = ExtractTotemEntries(submittedItems);
        foreach (InventoryEntry entry in validEntries)
        {
            if (!TryGetInactiveMatch(entry, out ManagedTotem managedTotem))
            {
                Debug.LogWarning($"LogicalOperatorsTotemManager: Nenhum totem inativo encontrado para restaurar '{entry.itemDefinition?.Name}'.", this);
                continue;
            }

            managedTotem.controller.transform.rotation = managedTotem.originalRotation;
            managedTotem.controller.transform.localScale = managedTotem.originalScale;
            RestoreManagedTotem(managedTotem, managedTotem.originalPosition);
        }

        AdvanceRespawnRotation();
        RealignActiveSceneTotems(null);
    }

    private void CacheSceneRespawnAnchors()
    {
        owlRespawnAnchors.Clear();
        ghostRespawnAnchors.Clear();

        if (!preferScenePlacedTotems)
        {
            return;
        }

        TotemController[] sceneTotems = FindAllSceneTotems();
        CacheAnchorsByName(sceneTotems, GetConfiguredNames(owlSceneTotemNames, DefaultOwlNames), TotemFamily.Owl, owlRespawnAnchors);
        CacheAnchorsByName(sceneTotems, GetConfiguredNames(ghostSceneTotemNames, DefaultGhostNames), TotemFamily.Ghost, ghostRespawnAnchors);
    }

    private void CacheAnchorsByName(TotemController[] sceneTotems, string[] configuredNames, TotemFamily family, List<Vector3> anchors)
    {
        if (sceneTotems == null || configuredNames == null)
        {
            return;
        }

        foreach (string configuredName in configuredNames)
        {
            if (string.IsNullOrWhiteSpace(configuredName))
            {
                continue;
            }

            TotemController match = FindNamedSceneTotem(sceneTotems, family, configuredName);
            if (match != null)
            {
                anchors.Add(match.transform.position);
            }
        }
    }

    private TotemController FindNamedSceneTotem(TotemController[] sceneTotems, TotemFamily family, string configuredName)
    {
        foreach (TotemController totem in sceneTotems)
        {
            if (totem == null || GetFamily(totem) != family)
            {
                continue;
            }

            if (string.Equals(totem.gameObject.name.Trim(), configuredName.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                return totem;
            }
        }

        return null;
    }

    private string[] GetConfiguredNames(string[] configuredNames, string[] fallbackNames)
    {
        if (configuredNames != null && configuredNames.Length > 0)
        {
            return configuredNames;
        }

        return fallbackNames;
    }

    private void EnsureRequiredTotemsPresent(TotemController[] existingTotems)
    {
        TotemController owlTemplate = FindTemplate(existingTotems, owlTotemData);
        TotemController ghostTemplate = FindTemplate(existingTotems, ghostTotemData);

        EnsureTotem(existingTotems, owlTotemData, true, owlTrueSpawn, owlTemplate);
        EnsureTotem(existingTotems, owlTotemData, false, owlFalseSpawn, owlTemplate);
        EnsureTotem(existingTotems, ghostTotemData, true, ghostTrueSpawn, ghostTemplate);
        EnsureTotem(existingTotems, ghostTotemData, false, ghostFalseSpawn, ghostTemplate);
    }

    private bool HasCompleteSceneTotemPool(TotemController[] sceneTotems)
    {
        bool owlHasTrue = false;
        bool owlHasFalse = false;
        bool ghostHasTrue = false;
        bool ghostHasFalse = false;

        foreach (TotemController totem in sceneTotems)
        {
            switch (GetFamily(totem))
            {
                case TotemFamily.Owl:
                    if (totem.IsTrueInWorldState) owlHasTrue = true;
                    else owlHasFalse = true;
                    break;
                case TotemFamily.Ghost:
                    if (totem.IsTrueInWorldState) ghostHasTrue = true;
                    else ghostHasFalse = true;
                    break;
            }
        }

        return owlHasTrue && owlHasFalse && ghostHasTrue && ghostHasFalse;
    }

    private void NormalizeScenePlacedTotemStates(TotemController[] sceneTotems)
    {
        if (sceneTotems == null || !preferScenePlacedTotems)
        {
            return;
        }

        NormalizeFamilyStates(sceneTotems, TotemFamily.Owl);
        NormalizeFamilyStates(sceneTotems, TotemFamily.Ghost);
    }

    private void NormalizeFamilyStates(TotemController[] sceneTotems, TotemFamily family)
    {
        List<TotemController> familyTotems = new List<TotemController>();
        foreach (TotemController totem in sceneTotems)
        {
            if (totem != null && GetFamily(totem) == family)
            {
                familyTotems.Add(totem);
            }
        }

        if (familyTotems.Count < 2)
        {
            return;
        }

        bool hasTrue = false;
        bool hasFalse = false;
        foreach (TotemController totem in familyTotems)
        {
            if (totem.IsTrueInWorldState) hasTrue = true;
            else hasFalse = true;
        }

        if (hasTrue && hasFalse)
        {
            return;
        }

        familyTotems.Sort((a, b) => a.transform.position.x.CompareTo(b.transform.position.x));

        for (int i = 0; i < familyTotems.Count; i++)
        {
            bool desiredState = i == 0;
            familyTotems[i].ConfigureRuntime(family == TotemFamily.Owl ? owlTotemData : ghostTotemData, desiredState, familyTotems[i].RequiresExplicitInteraction);
        }
    }

    private void EnsureTotem(TotemController[] existingTotems, TotemData data, bool state, Vector3 spawnPosition, TotemController template)
    {
        if (data == null || FindMatchingTotem(existingTotems, data, state) != null)
        {
            return;
        }

        TotemController createdTotem = SpawnTotemFromTemplate(template, data, state);
        createdTotem.RestoreToWorld(spawnPosition);
    }

    private TotemController SpawnTotemFromTemplate(TotemController template, TotemData data, bool state)
    {
        if (template != null)
        {
            GameObject clone = Instantiate(template.gameObject, template.transform.parent);
            TotemController controller = clone.GetComponent<TotemController>();
            controller.transform.localScale = template.transform.localScale;
            controller.ConfigureRuntime(data, state, template.RequiresExplicitInteraction);
            return controller;
        }

        GameObject go = new GameObject("RuntimeTotem");
        go.layer = LayerMask.NameToLayer("Default");
        SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
        renderer.sortingOrder = 10;
        CircleCollider2D collider = go.AddComponent<CircleCollider2D>();
        collider.isTrigger = true;

        TotemController runtimeController = go.AddComponent<TotemController>();
        runtimeController.ConfigureRuntime(data, state, false);
        return runtimeController;
    }

    private void RebuildRegistry()
    {
        managedTotems.Clear();

        TotemController[] sceneTotems = FindAllSceneTotems();
        foreach (TotemController totem in sceneTotems)
        {
            if (totem == null || totem.TotemDefinition == null)
            {
                continue;
            }

            managedTotems.Add(new ManagedTotem
            {
                controller = totem,
                family = GetFamily(totem),
                originalPosition = totem.transform.position,
                originalRotation = totem.transform.rotation,
                originalScale = totem.transform.localScale
            });
        }
    }

    private void EnsureRespawnAnchors()
    {
        EnsureFamilyRespawnAnchors(TotemFamily.Owl, owlRespawnAnchors);
        EnsureFamilyRespawnAnchors(TotemFamily.Ghost, ghostRespawnAnchors);
    }

    private void EnsureFamilyRespawnAnchors(TotemFamily family, List<Vector3> anchors)
    {
        if (anchors.Count > 0)
        {
            return;
        }

        List<ManagedTotem> familyTotems = new List<ManagedTotem>();
        foreach (ManagedTotem managedTotem in managedTotems)
        {
            if (managedTotem.family == family)
            {
                familyTotems.Add(managedTotem);
            }
        }

        familyTotems.Sort((a, b) => a.originalPosition.x.CompareTo(b.originalPosition.x));

        foreach (ManagedTotem familyTotem in familyTotems)
        {
            anchors.Add(familyTotem.originalPosition);
        }
    }

    private TotemController FindTemplate(TotemController[] totems, TotemData data)
    {
        if (totems == null || data == null)
        {
            return null;
        }

        foreach (TotemController totem in totems)
        {
            if (totem != null && totem.TotemDefinition == data)
            {
                return totem;
            }
        }

        return null;
    }

    private TotemController FindMatchingTotem(TotemController[] totems, TotemData data, bool state)
    {
        if (totems == null || data == null)
        {
            return null;
        }

        foreach (TotemController totem in totems)
        {
            if (totem != null &&
                totem.TotemDefinition == data &&
                totem.IsTrueInWorldState == state)
            {
                return totem;
            }
        }

        return null;
    }

    private TotemController[] FindAllSceneTotems()
    {
        return FindObjectsByType<TotemController>(FindObjectsInactive.Include, FindObjectsSortMode.None);
    }

    private List<InventoryEntry> ExtractTotemEntries(IReadOnlyList<InventoryEntry?> submittedItems)
    {
        List<InventoryEntry> validEntries = new List<InventoryEntry>();
        foreach (InventoryEntry? entryOpt in submittedItems)
        {
            if (!entryOpt.HasValue)
            {
                continue;
            }

            InventoryEntry entry = entryOpt.Value;
            if (entry.itemDefinition is TotemData && entry.totem_IsTrue.HasValue)
            {
                validEntries.Add(entry);
            }
        }

        return validEntries;
    }

    private bool TryGetInactiveMatch(InventoryEntry entry, out ManagedTotem result)
    {
        foreach (ManagedTotem managedTotem in managedTotems)
        {
            if (managedTotem.controller == null ||
                managedTotem.controller.gameObject.activeSelf)
            {
                continue;
            }

            if (managedTotem.controller.TotemDefinition == entry.itemDefinition &&
                managedTotem.controller.IsTrueInWorldState == entry.totem_IsTrue.Value)
            {
                result = managedTotem;
                return true;
            }
        }

        TotemFamily desiredFamily = GetFamily(entry.itemDefinition as TotemData);
        foreach (ManagedTotem managedTotem in managedTotems)
        {
            if (managedTotem.controller == null ||
                managedTotem.controller.gameObject.activeSelf ||
                managedTotem.family != desiredFamily)
            {
                continue;
            }

            TotemData totemData = entry.itemDefinition as TotemData;
            if (totemData == null || !entry.totem_IsTrue.HasValue)
            {
                continue;
            }

            managedTotem.controller.ConfigureRuntime(totemData, entry.totem_IsTrue.Value, managedTotem.controller.RequiresExplicitInteraction);
            result = managedTotem;
            return true;
        }

        result = null;
        return false;
    }

    private void AdvanceRespawnRotation()
    {
        if (owlRespawnAnchors.Count > 1)
        {
            owlRotationOffset = (owlRotationOffset + 1) % owlRespawnAnchors.Count;
        }

        if (ghostRespawnAnchors.Count > 1)
        {
            ghostRotationOffset = (ghostRotationOffset + 1) % ghostRespawnAnchors.Count;
        }
    }

    private void RealignActiveSceneTotems(List<TotemController> excludedControllers)
    {
        HashSet<TotemController> excluded = excludedControllers != null
            ? new HashSet<TotemController>(excludedControllers)
            : null;

        RealignFamily(TotemFamily.Owl, owlRespawnAnchors, owlRotationOffset, excluded);
        RealignFamily(TotemFamily.Ghost, ghostRespawnAnchors, ghostRotationOffset, excluded);
    }

    private void RealignFamily(TotemFamily family, List<Vector3> anchors, int rotationOffset, HashSet<TotemController> excludedControllers)
    {
        if (anchors == null || anchors.Count == 0)
        {
            return;
        }

        List<ManagedTotem> activeFamilyTotems = new List<ManagedTotem>();
        foreach (ManagedTotem managedTotem in managedTotems)
        {
            if (managedTotem.controller == null ||
                managedTotem.family != family ||
                !managedTotem.controller.gameObject.activeSelf)
            {
                continue;
            }

            if (excludedControllers != null && excludedControllers.Contains(managedTotem.controller))
            {
                continue;
            }

            activeFamilyTotems.Add(managedTotem);
        }

        if (activeFamilyTotems.Count == 0)
        {
            return;
        }

        activeFamilyTotems.Sort((a, b) =>
        {
            int stateComparison = a.controller.IsTrueInWorldState.CompareTo(b.controller.IsTrueInWorldState);
            if (stateComparison != 0)
            {
                return stateComparison;
            }

            return a.originalPosition.x.CompareTo(b.originalPosition.x);
        });

        List<Vector3> orderedAnchors = BuildRotatedAnchorList(anchors, rotationOffset);
        for (int i = 0; i < activeFamilyTotems.Count; i++)
        {
            ManagedTotem managedTotem = activeFamilyTotems[i];
            Vector3 targetPosition = orderedAnchors[i % orderedAnchors.Count];

            managedTotem.controller.transform.rotation = managedTotem.originalRotation;
            managedTotem.controller.transform.localScale = managedTotem.originalScale;
            managedTotem.controller.transform.position = targetPosition;
        }
    }

    private List<Vector3> BuildRotatedAnchorList(List<Vector3> anchors, int rotationOffset)
    {
        List<Vector3> orderedAnchors = new List<Vector3>(anchors.Count);
        for (int i = 0; i < anchors.Count; i++)
        {
            int anchorIndex = (rotationOffset + i) % anchors.Count;
            orderedAnchors.Add(anchors[anchorIndex]);
        }

        return orderedAnchors;
    }

    private TotemFamily GetFamily(TotemController controller)
    {
        if (controller == null || controller.TotemDefinition == null)
        {
            return TotemFamily.Unknown;
        }

        return GetFamily(controller.TotemDefinition);
    }

    private TotemFamily GetFamily(TotemData totemData)
    {
        if (totemData == null)
        {
            return TotemFamily.Unknown;
        }

        if (totemData == owlTotemData)
        {
            return TotemFamily.Owl;
        }

        if (totemData == ghostTotemData)
        {
            return TotemFamily.Ghost;
        }

        return TotemFamily.Unknown;
    }

    private void RestoreManagedTotem(ManagedTotem managedTotem, Vector3 targetPosition)
    {
        if (managedTotem?.controller == null)
        {
            return;
        }

        managedTotem.controller.RestoreToWorld(targetPosition);
    }
}
