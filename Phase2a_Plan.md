# Phase 2a – Simple Logical Formulas (Missing Proposition)  
Detailed Unity Editor Checklist

> **Goal:** Build a playable slice where the player completes nine “fill the missing proposition” puzzles using existing Insólito systems (totems, negation tunnel, logic portals). This document lists the Unity-editor work, substeps, and asset locations you will need.

---

## 0. Prerequisites & Branch Prep
- [ ] Create a working branch from the latest logic baseline (recommended: `develop` because it already contains operator-specific rules, timer, and combat hooks).  
  ```
  git checkout develop
  git pull
  git checkout -b feat/phase2a-simple-formulas
  ```
- [ ] Ensure Unity opens the project without compilation errors (Unity 2021/2022 LTS as used by the repo).
- [ ] Import any missing TextMeshPro essentials if prompted.

---

## 1. Scene Creation & Environment Frame
1. **Duplicate a Base Scene**
   - In the Project window, locate `Assets/Scenes/GaleriaDosOperadores.unity`.
   - Duplicate (`Ctrl/Cmd + D`) and rename to `Phase2a_SimpleFormulas.unity`.
   - Move the duplicate into `Assets/Scenes/Phase2/` (create the folder if it does not exist to keep scenes organized).

2. **Open and Clean Up**
   - Open `Phase2a_SimpleFormulas.unity`.
   - Remove any operator showcases or gameplay props that are not needed for Phase 2a.
   - Confirm the following baseline GameObjects remain or are added:
     - `Player` prefab (`Assets/Prefabs/Player/Player.prefab`).
     - `SceneChallengeManager` (from previous scene; if missing, add an empty GameObject called *ChallengeSystem* and attach `SceneChallengeManager`).
     - `ActiveChallengeHandler`, `EventManager`, `GameStateManager`, `PlayerInventory`, `UI` Canvas elements (copy from original scene if absent).

3. **Layout Pass**
   - Sketch the level area with enough space for nine portal stations, a negation tunnel, and totem spawn pedestals.
   - Optional: Use environment prefabs from `Assets/Prefabs/Environment/StaticStructures/` for decoration.

---

## 2. Player & Interaction Systems Verification
1. **Player Prefab Placement**
   - Drag `Assets/Prefabs/Player/Player.prefab` into the scene (if not already present).
   - Reset transform to `(0, 0, 0)` or a suitable spawn location.
   - Verify required components: `PlayerController`, `PlayerInventory`, `PlayerCombat`, `PlayerObservation`, `CallGhost` references, camera follow (Cinemachine virtual camera or main camera script).

2. **Event System**
   - Ensure `EventManager` GameObject is in the scene (`Assets/Prefabs/Managers/EventManager.prefab` if prefabs exist; otherwise copy from previous scenes).
   - Press *Play* to confirm there are no missing-script errors before continuing.

---

## 3. Totem Resource Preparation
1. **Review Existing Totem Data**
   - Browse `Assets/ScriptableObjects/TotemData/` (or the folder used in the project) for existing P/Q totem ScriptableObjects.
   - If P/Q variants do not exist:
     - Duplicate a base totem data (e.g., `TotemCoruja`), rename to `Totem_P.asset`, set appropriate sprites (`TrueSprite`, `FalseSprite`, `UiIcon_TrueState`, `UiIcon_FalseState`).
     - Repeat for `Totem_Q.asset`.
   - Ensure each `TotemData` has `Name` set to exactly `P` or `Q` (this string is referenced in UI and debug logs).

2. **World Totem Prefabs**
   - Check `Assets/Prefabs/Totens/` for reusable prefabs.
   - Create two new prefabs if needed:
     - `Totem_P_World.prefab` – assign the `TotemController` component, set `Item Data` to `Totem_P`, and set `Is True In World` toggle appropriately (True or False depending on spawn).
     - `Totem_Q_World.prefab` – same setup with `Totem_Q`.

3. **Spawn Placement**
   - In the scene, create distinct spawn areas (e.g., pedestals or shrines) for multiple copies of P and Q totems:
     - For each puzzle consider providing at least one `True` and one `False` instance so the player can fetch or negate as necessary.
     - Parent them under an empty GameObject `TotemSpawns` for organization.

---

## 4. Negation Tunnel Setup
1. **Place the Portal**
   - Drag an appropriate tunnel/portal prefab (e.g., `Assets/Prefabs/Structures/PortalDaNegacao.prefab`) into the scene.
   - Position near the central hub so the player can quickly invert totems.

2. **Configure Components**
   - Confirm the prefab includes `PortalDaNegacao.cs`. If you build the object manually:
     - Add `SpriteRenderer`/`Animator` for visuals.
     - Add `Collider2D` set to *Is Trigger*.
     - Add `PortalDaNegacao` script, set `Requires Explicit Interaction` toggle according to desired UX (on if the player must press a key, off for walk-through).

3. **Feedback**
   - Optional: Add `ParticleSystem` or `Light2D` to emphasize activation.
   - In `PortalDaNegacao.cs`, interactions rely on the currently selected inventory item, so verify the UI allows selecting a totem (inventory navigation).

---

## 5. Logical Portal Stations (One Per Formula)
1. **Create a Portal Prefab Variant**
   - Use `Assets/Prefabs/Structures/LogicPortal.prefab` (if available from previous scenes) or duplicate an existing portal setup.
   - For each puzzle, instantiate a copy and rename according to the formula (`Portal_PimpliesQ_FindPTrue`, etc.).

2. **Attach Controller**
   - Ensure each instance has `LogicPortalController.cs`.
   - Optionally place a trigger collider in front of the portal to facilitate interaction prompts.

3. **Formula Presentation**
   - Add a child `Canvas` or `World Space TextMeshPro` object anchored near the portal.
   - Display the full formula with the **missing proposition greyed out**.  
     - Example: Use TextMeshPro text: `P → Q , P ⊢ <color=#808080>Q</color>` (grey the missing piece).
   - For more immersive signage, consider using `FormulaDisplaySequence` (see Step 6).

4. **Grouping**
   - Parent each portal, signage, and optional lighting under an empty object `Puzzle_##_{ShortName}` to keep the Hierarchy tidy.

---

## 6. Challenge Data (ScriptableObjects)
1. **Create Phase Folder**
   - In Project window: `Assets/ScriptableObjects/Challenges/Phase2a/`.

2. **Solution Rules**
   - For simple state checks (slot expects a specific totem & truth value), reuse `OrderedExactMatchSolution.asset` located in `Assets/ScriptableObjects/Challenges/Rules/`.
   - **If on `develop` branch:** you may also leverage specialized rules (e.g., `ConditionalSolution.asset`, `DisjunctionSolution.asset`, etc.) when they simplify configuration. For “find missing proposition,” `OrderedExactMatch` is usually sufficient because each puzzle expects one or two totems with explicit truth states.

3. **Create Challenge Assets**
   - Right-click → *Create > Challenges > Logical Challenge Data*.
   - Fill fields:
     - `Challenge ID`: `P02A_F##`.
     - `Challenge Name`: short description (e.g., “Find P true for Modus Ponens”).
     - `UI Description`: human-readable instructions (“Complete: P → Q, P ⊢ Q. Insert **P (True)**.”).
     - `Return Items On Fail`: enabled (lets players retry).
     - `Solution Rule`: drag in `OrderedExactMatchSolution` asset.
     - `Formula Display Sequence`: configure placeholders if using the dynamic UI.
   - **Slots (ChallengeSlotData):** configure one entry per missing proposition. Use the table below to set `expectedSpecificItem` and `expectedTotemStateIsTruly`.

   | Puzzle # | Formula & Goal | Slot Setup |
   | --- | --- | --- |
   | 1 | `P → Q, P ⊢ Q` (Missing P = True) | Slot: `expectedSpecificItem = Totem_P`, `requireSpecificTotemState = true`, `expectedTotemStateIsTruly = true`. |
   | 2 | `P → Q, Q ⊢ P` (Missing P = False) | Slot: `Totem_P`, state = false. |
   | 3 | `P ∨ Q, Q ⊢ P` (Missing Q = True) | Slot: `Totem_Q`, state = true. |
   | 4 | `P → Q, Q ⊢ P` (Missing Q = False) | Confirm duplicate of puzzle 2? If intended, use `Totem_Q`, state = false. |
   | 5 | `P ∨ Q, P ⊢ Q` (Missing P = False) | `Totem_P`, state = false. |
   | 6 | `P ↔ Q, P ⊢ Q` (Missing P = True) | `Totem_P`, state = true. |
   | 7 | `P → Q, Q ⊢ P` (duplicate of #4) | If this is intentional, configure another portal requiring `Totem_Q` false; otherwise replace with a new formula (e.g., `¬P → Q, ¬P ⊢ Q`). |
   | 8 | `(P ∧ Q) ⊢ P ∨ Q` (Two slots: one must be True, the other False) | Use **two** slots: `Slot 0` -> `Totem_P`, state true; `Slot 1` -> `Totem_Q`, state false. (Or vice-versa; clarify design.) |
   | 9 | `P ∧ Q ⊢ (P ∨ Q)` (Two slots: both False?) | Logical comment: `F ∧ F` is false, so the premise fails; double-check design. If objective is “both False,” configure both slots with `expectedTotemStateIsTruly = false`. |

   > **Design sanity check:** Items 4 & 7 repeat the same formula/goal. Decide whether this is deliberate (reinforcement) or replace one with a unique case (e.g., `P ∧ Q, ¬P ⊢ ¬Q`). Update the table before implementing.

4. **Linking to Scene**
   - Back in the scene, select each portal and assign the relevant `LogicalChallengeData` to whichever script is responsible for referencing it (commonly via `ChallengeTrigger`, `PortalChallengeLoader`, or by listing them in `SceneChallengeManager.challengeSequence`).
   - In `SceneChallengeManager`, populate `challengeSequence` with the Phase 2a assets in the intended solving order.

---

## 7. Formula Display (Optional but Recommended)
1. **Using FormulaDisplaySequence**
   - For richer UI, edit each `LogicalChallengeData` → `Formula Display Sequence`.
   - Add elements in order:
     - `FixedItemIcon`: for known literals/operators (use sprites under `Assets/Sprites/Operadores/NEW/`).
     - `PlayerInputSlot`: for the missing proposition; set `playerSlotDataIndex` for the corresponding slot, and the UI will render grey slot placeholders via `ChallengeUI`.
   - Confirm the Challenge UI prefab (check `Assets/Prefabs/UI/ChallengePanel.prefab`) reads this data. If not, you may rely on manual TextMeshPro signage created in Step 5.

2. **World Text Fallback**
   - If the UI pipeline is not ready, manually edit the TextMeshPro component near each portal to match the table in Step 6.

---

## 8. Interaction Feedback & Progression
1. **Success/Failure Messaging**
   - Locate the UI script responsible for challenge feedback (likely `ChallengeUIManager`, `InventoryUI`, or `NotificationSystem`).
   - Ensure the success/failure events from `ActiveChallengeHandler` are connected (ChallengeAttemptResultEvent). If not:
     - Add listeners via a simple MonoBehaviour that subscribes to events and triggers TextMeshPro popups.
     - Alternatively, reuse existing on-screen message system from earlier phases.

2. **Progress Gate**
   - Decide how success triggers progression (e.g., unlocking a final barrier):
     - Add a door/portal object controlled by listening to `ChallengeCompletedEvent`.
     - Example: `Phase2aGate.cs` listens for completion of all nine puzzles before enabling exit portal.

3. **Respawn / Retry Support**
   - Verify `returnItemsOnFail` is checked in each challenge so failed attempts return totems.
   - If the scene includes limited totem spawns, consider adding a totem dispenser or respawn script to avoid softlocks.

---

## 9. Playtest Checklist
1. **Flow Pass**
   - Enter Play mode; ensure `SceneChallengeManager` loads first challenge automatically.
   - Confirm the formula signage matches the active challenge.
   - Pick up a totem, test the negation tunnel, confirm the totem state flips (Inventory UI should reflect new color/icon).

2. **Portal Validation**
   - For each puzzle:
     - Attempt incorrect totems first to validate failure path (items returned, message displayed).
     - Place correct totem(s); confirm success feedback and progression to next challenge.

3. **Edge Cases**
   - Try depositing without selecting a totem (portal should prompt appropriately).
   - Ensure the player cannot deposit more totems than slots.
   - Confirm inventory selection works after multiple negations and returns.

4. **Ghost & Analytics**
   - Stand near puzzle objects to verify `PlayerObservation` events still fire (check Console logs).
   - Solicit ghost hint (if backend available) to ensure new events don’t break existing flows.

5. **Performance & Polish**
   - Adjust lighting and post-processing to match the monochromatic theme.  
   - Add audio cues for portal activation and negation tunnel usage if time allows.

---

## 10. Documentation & Handoff
- [ ] Update `Agent.md` (or create `Docs/Phase2a.md`) summarising:
  - Puzzle order and objectives.
  - Asset paths for challenges, totems, and portals.
  - Known issues or TODOs (e.g., duplicate formulas to revisit).
- [ ] Commit scene, ScriptableObjects, and ancillary prefabs with a clear message.
- [ ] Prepare a short demo script for showcasing Phase 2a (inputs, expected player reasoning).

---

### Reference Paths (Quick Lookup)
- Player Prefab: `Assets/Prefabs/Player/Player.prefab`
- Totem Prefabs: `Assets/Prefabs/Totens/`
- Totem Data: `Assets/ScriptableObjects/TotemData/`
- Challenge Data: `Assets/ScriptableObjects/Challenges/`
- Solution Rules: `Assets/ScriptableObjects/Challenges/Rules/`
- Portal Scripts: `Assets/Scripts/Structures/DynamicStructures/`
- Challenge Systems: `Assets/Scripts/Challenges/`
- UI Prefabs/Scripts: `Assets/Prefabs/UI/`, `Assets/Scripts/UI/`

Use this checklist as your operational plan while working inside Unity; tick off each box as you implement Phase 2a.
