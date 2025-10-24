# Insólito Repository Notes

## Project Structure At A Glance
- `Assets/Scripts/Challenges/` – load, track, and score puzzle attempts (`ActiveChallengeHandler`, UI syncing, rewards).
- `Assets/ScriptableObjects/Challenges/` – configurable challenge data (`LogicalChallengeData`, slot definitions, solution rules).
- `Assets/Scripts/Structures/DynamicStructures/` – world interactables that manipulate or validate logic (`LogicPortalController`, `PortalDaNegacao`, pressure plates).
- `Assets/Scripts/Inventory/` & `Assets/ScriptableObjects/TotemData.cs` – consistent handling for totems/items, including stateful true/false metadata.
- `Assets/Scripts/Ghost/` & `Assets/Scripts/Player/PlayerObservation.cs` – telemetry sent to the mentoring ghost based on player context.
- `Assets/Prefabs` & `Assets/Scenes` – level pieces; `GaleriaDosOperadores` and (in feature branches) `GaleriaDasFormulas` assemble specific logic showcases.

## Core Logic Flow (main branch)
1. **Totem definition & spawning**  
   - `Assets/ScriptableObjects/TotemData.cs`: stores sprites/icons for true/false states used by UI and world visuals.  
   - `Assets/Scripts/Items/Totem/TotemController.cs`: spawns totems with a baked truth value, surfacing `IsTrueInWorldState`.

2. **Inventory state**  
   - `Assets/Scripts/Inventory/PlayerInventory.cs`: adds/removes totems, preserves the assigned truth value, supports negation via `InvertSelectedTotemValue`.
   - `Assets/Scripts/Inventory/InventoryEntry.cs`: lightweight struct that transports item definition + truth assignment.

3. **Challenge orchestration**  
   - `Assets/Scripts/Challenges/ActiveChallengeHandler.cs`: receives slot submissions, calls `solutionRule.Evaluate`, broadcasts success/failure events, optionally returns items.
   - `Assets/ScriptableObjects/Challenges/LogicalSolutionRule.cs`: abstract evaluator contract; `OrderedExactMatchSolution.cs` enforces per-slot type/state checks (baseline puzzle validation).

4. **In-world validators**  
   - `Assets/Scripts/Structures/DynamicStructures/LogicPortalController.cs`: collects selected inventory entries into the active challenge slots, returns items on failure, logs analytics.
   - `Assets/Scripts/Structures/DynamicStructures/PortalDaNegacao.cs`: toggles selected totem state, illustrating logical negation.
   - `Assets/Scripts/Structures/DynamicStructures/PressurePlate/GroundOfTruth.cs`: generates random true/false plates and resolves AND/OR/IMPLIES/IFF/NOT puzzles through direct boolean evaluation.

5. **Feedback loop**  
   - `Assets/Scripts/Ghost/CallGhost.cs` & telemetry captured by `Assets/Scripts/Player/PlayerObservation.cs`: feed the ghost mentor with structured events (observations, attempts, success/failure) so hints align with player progress.

## Branch-by-Branch Highlights

### main
- Baseline playable slice with inventory, portals, negation, and pressure-plate operator practice (`GroundOfTruth`).
- Challenge validation relies on `OrderedExactMatchSolution` + slot metadata; no operator-specific rule assets yet.
- Ghost interaction uses `CallGhost` but relies on generic observation payloads.

### develop
- Introduces per-operator evaluators (`ConjunctionSolutionRule`, `DisjunctionSolutionRule`, `ConditionalSolutionRule`, `BiconditionalSolutionRule`) and matching ScriptableObject assets, enabling formula-specific grading.
- `LogicalChallengeData` gains `timePenaltyOnFail`; `ActiveChallengeHandler` now emits `ChallengeFailedEvent` consumed by the new `GameTime` countdown system.
- Scene `GaleriaDosOperadores` updated to showcase AND/OR/IMPLIES/IFF portals using new sprites/UI.
- Adds foundational combat systems (enemy prefab, `PlayerCombat`, `EnemyMovement/Combat/Health`) and ghost locomotion (`GhostMovement`), preparing blended logic/combat gameplay.

### feat/combate
- Branch focused exclusively on combat loop: player attack animation, enemy AI, environmental props.
- Logic stack mirrors `main` (no operator-specific solution rules, no time penalties). Use this branch for pure combat testing without new logic content.

### feat/modusponens
- Builds on develop: keeps operator evaluators, timer, combat, ghost updates.
- Adds `ModusPonensSolutionRule` plus `GaleriaDasFormulas/Desafio1.asset` to teach inference (submitting Q after seeing “P → Q” and “P”).  
- Includes helper asset `Rules/ModusPonensSolution.asset` for plugging into `LogicalChallengeData`.
- Scene `GaleriaDasFormulas/Cena1.unity` demonstrates sequential reasoning challenges integrating the inference rule.
- `GaleriaDasFormulas/Cena1 1.unity` currently loads only `Desafio1`, whose single slot expects `TotemCorujaData` marked true; the `ModusPonensSolutionRule` just validates that one true Coruja totem reaches the portal.

### feature/cenafinal
- Branch tailored to final scene polish: narrative-driven version of `GaleriaDosOperadores` with updated set dressing and ghost pathing, ready for capstone presentation.
- Logic stack matches develop (operator-specific evaluators, timer) but excludes the Modus Ponens content.

### fix/agent
- Focuses on stabilising the mentoring ghost:
  - Refines `PlayerObservation` to emit richer `observacao/analise` events with totem truth metadata.
  - Adds config asset `PortalDaNegacaoData.asset` to parameterise negation portal behaviours.
  - Keeps develop’s operator rules and timer, ensuring logical telemetry stays in sync with ghost suggestions.

## Locating Logic & Inference Scripts Quickly
| Purpose | Path | Notes |
| --- | --- | --- |
| Base evaluation (all branches) | `Assets/ScriptableObjects/Challenges/LogicalSolutionRule.cs` | Abstract contract for every puzzle rule. |
| Slot-by-slot validation | `Assets/ScriptableObjects/Challenges/OrderedExactMatchSolution.cs` | Ensures correct totem type & truth value per slot. |
| Operator practice portals | `Assets/Scripts/Structures/DynamicStructures/PressurePlate/GroundOfTruth.cs` | Runtime AND/OR/IMPLIES/IFF/NOT resolution with plates. |
| Negation portal | `Assets/Scripts/Structures/DynamicStructures/PortalDaNegacao.cs` | Flips selected totem’s stored truth value. |
| Challenge runtime | `Assets/Scripts/Challenges/ActiveChallengeHandler.cs` | Loads challenges, invokes rule ScriptableObjects, triggers success/failure events. |
| Operator-specific rules (develop+ branches) | `Assets/ScriptableObjects/Challenges/{Conjunction,Disjunction,Conditional,Biconditional}SolutionRule.cs` | Evaluate truth tables for each binary operator. |
| Modus Ponens (feat/modusponens) | `Assets/ScriptableObjects/Challenges/ModusPonensSolutionRule.cs` | Validates inference by checking submitted conclusion. |

## Extending the Logic System
- Create new puzzle types by subclassing `LogicalSolutionRule`, then reference the asset in `LogicalChallengeData.solutionRule`.
- Use `ChallengeSlotData` within each challenge asset to require specific totem types, truth states, or other items.
- Update `formulaDisplaySequence` in `LogicalChallengeData` to present operators, fixed literals, and interactive slots coherently.
- To enrich ghost feedback, ensure new interactions raise structured events through `GameStateManager.STRUCTURED_GAME_EVENT` (see current usage in `ActiveChallengeHandler`, `LogicalPortalController`, `PlayerObservation`).

## Gameplay Loop Recap
1. Player scouts environment; `PlayerObservation` broadcasts what they notice, allowing the ghost to queue hints.
2. Totems collected via `TotemController` enter `PlayerInventory` with their world-state truth values.
3. Player deposits totems into a logic portal; `ActiveChallengeHandler` captures the snapshot and asks the configured solution rule to judge it.
4. Success rewards trigger `ChallengeCompletedEvent` while failures can refund totems, subtract time (develop forward), and inform the ghost for tailored advice.
5. Negation portals and pressure plates let players manipulate truth assignments and rehearse operator semantics before tackling scripted challenges.

Use this guide as the entry point for locating logic-specific code paths and understanding how each branch shapes the learning experience.
