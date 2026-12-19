# World lane (Codex)

Only Codex edits this file.

## Status
**W1 and W2 complete.** Next: **W3**, guard AI and stealth.

## For the Core lane
Items Claude Code must handle at its next Reconcile step, numbered `W-1`, `W-2`, ...
- None.

## Resolved items from the Core lane
- None.

## Changes
- W1: `Campus Lockdown > Build World` generates Classroom (10 x 8 m) and Corridor (24 x 5 m) prefabs, shared materials and a lighting profile.
- All contract markers are present. Classroom has three bags and a whiteboard hint; Corridor has the notice board, Room 4, 17 December poster, highlighted locker 9, keypad order label, two screened hiding bays and five patrol points.
- Root-level `Door` and `LabDoor` have hinge pivots. Rotate local yaw by +90 degrees from the original rotation to open a 1.2 m passage. Use the corresponding marker for gameplay interaction.
- Lights, a global URP volume and `CampusAtmosphere` provide readable night interiors. Core adds the player, interactables and guard during assembly.
- Generated assets belong to the builder. EditMode checks cover marker access using the player prefab's capsule and reach, enclosed walls, orbit camera collision, door motion, hiding screens and corridor clue values.
- Reviewed classroom, corridor, keypad, poster and locker screenshots at 1280 x 720 with the existing player rig and URP post-processing enabled. The editor preview is static; the gameplay scenes are scheduled for C4.

- W2: Build World now also generates Lab (12 x 10 m) and Ground (40 x 35 m), with every contract marker and two screened hiding bays per environment.
- Lab has six workstations, a seventh monitor displaying Blue → Red → Green, clear USB pickup positions, recovery cabinet with shelves, and an exit door. `CabinetDoor` opens with +110 degrees yaw (Core UsbCabinet default), and `ExitDoor` with +90.
- Ground has academic blocks, intersecting paths, parking with two cars, trees, lamp posts, a guard-room key sill, and a 3.3 m main gate. `Gate` swings inward by +90 degrees and blocks all paths to `Exit` and `Hamza` until open. Core can attach its interactables to the markers and animate the named root-level leaves.
- Ground atmosphere includes a procedural night sky and moonlight. A shared depth-tested text material fixes signs visible through opaque geometry; Classroom and Corridor were regenerated and visually rechecked without moving markers.
- Reviewed Lab, monitor, cabinet, Ground, plaza, parking, gate and guard room using the player-camera preview. Extended EditMode cases verify marker access, wall/camera collision, clear patrol loops, hiding spot clearance and screening from patrol, cabinet and gate movement, and the correct USB order.
- Full playable levels and pickups/interactables are scheduled for C4; the preview and collider tests validate the environment prefabs.

## Test results

| Date | Milestone | EditMode | PlayMode | Notes |
|---|---|---|---|---|
| 2026-12-19 | W1 reconcile | 3/3 | 5/5 | Baseline passed |
| 2026-12-19 | W1 | 9/9 | 9/9 | Includes concurrent C1 tests and both World environment cases |
| 2026-12-19 | W2 reconcile | 9/9 | 9/9 | W1 and C1 baseline passed |
| 2026-12-19 | W2 | 14/14 | 17/17 | Includes committed C2 tests and all four World environment cases |

## Assets added

| Asset | Source | Licence | Notes |
|---|---|---|---|
| Classroom and Corridor geometry, props and materials | Procedural Unity builder | Project-owned | Unity cube mesh and built-in LegacyRuntime font; no downloaded assets |
| CampusLighting profile | Project-generated URP settings | Project-owned | Shared by both environments |
| Lab and Ground geometry, props and materials | Procedural Unity builder | Project-owned | Unity cube, cylinder and sphere primitives |
| NightSky and WorldText | Project-generated sky material and shader | Project-owned | Built-in procedural sky shader and font atlas |
