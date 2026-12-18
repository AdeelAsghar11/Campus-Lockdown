# World lane (Codex)

Only Codex edits this file.

## Status
**W1 complete.** Next: **W2**, computer lab, ground and gate.

## For the Core lane
Items Claude Code must handle at its next Reconcile step, numbered `W-1`, `W-2`, ...
- W-1: Enable URP post-processing on the gameplay camera when assembling levels (C4). The World prefabs contain global volumes; the current player camera does not have `renderPostProcessing` enabled.

## Resolved items from the Core lane
- None.

## Changes
- W1: `Campus Lockdown > Build World` generates Classroom (10 x 8 m) and Corridor (24 x 5 m) prefabs, shared materials and a lighting profile.
- All contract markers are present. Classroom has three bags and a whiteboard hint; Corridor has the notice board, Room 4, 17 December poster, highlighted locker 9, keypad order label, two screened hiding bays and five patrol points.
- Root-level `Door` and `LabDoor` have hinge pivots. Rotate local yaw by +90 degrees from the original rotation to open a 1.2 m passage. Use the corresponding marker for gameplay interaction.
- Lights, a global URP volume and `CampusAtmosphere` provide readable night interiors. Core adds the player, interactables and guard during assembly.
- Generated assets belong to the builder. EditMode checks cover marker access using the player prefab's capsule and reach, enclosed walls, orbit camera collision, door motion, hiding screens and corridor clue values.
- Reviewed classroom, corridor, keypad, poster and locker screenshots at 1280 x 720 with the existing player rig and URP post-processing enabled. The editor preview is static; the gameplay scenes are scheduled for C4.

## Test results

| Date | Milestone | EditMode | PlayMode | Notes |
|---|---|---|---|---|
| 2026-12-19 | W1 reconcile | 3/3 | 5/5 | Baseline passed |
| 2026-12-19 | W1 | 9/9 | 9/9 | Includes concurrent C1 tests and both World environment cases |

## Assets added

| Asset | Source | Licence | Notes |
|---|---|---|---|
| Classroom and Corridor geometry, props and materials | Procedural Unity builder | Project-owned | Unity cube mesh and built-in LegacyRuntime font; no downloaded assets |
| CampusLighting profile | Project-generated URP settings | Project-owned | Shared by both environments |
