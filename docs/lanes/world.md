# World lane (Codex)

Only Codex edits this file.

## Status
**W1–W9 complete.** W9: the owner tested the game by hand (recorded by Claude Code at the owner's request).

## For the Core lane
Items Claude Code must handle at its next Reconcile step, numbered `W-1`, `W-2`, ...

No open items.

## Resolved items from the Core lane
- C-1: the complete story playthrough and all environment tests passed after W5. The rebuild retained every marker and opening-part transform and corresponding asset ID.
- C-2: repeated both Windows self-test launches in order. The first slot displayed Torn note in the corridor, lab, ground and ending captures. The earlier missing label did not reproduce.
- C-3: Ground now uses the pale stone academic block, signed red brick building and long white block from the campus references. The Library uses pale timber, reading colours, cream window frames and square ceiling lights.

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

- W3: `GuardAI` follows the supplied ordered waypoint loop at a constant speed, including the last-to-first segment, with one loop per `cycleSeconds`. It resets to the first waypoint and clears alert and the caught-event latch.
- Detection uses an 8 m range, an 80-degree horizontal field of view, player chest visibility from the guard's eye, `ThirdPersonCamera.SolidMask` and `PlayerController.Hidden`. Alert increases 0.25/s when visible and decreases 0.10/s otherwise. `Caught` fires once per reset.
- Build World generates `Prefabs/Guard/Guard.prefab` with the shared Character prefab nested without overrides, procedural walking animation and a shadow-casting spotlight torch that follows the right hand.
- C4 integration: instantiate Guard, assign the player and ordered `Patrol_1..n` markers, set cycleSeconds to 20/16/12 for Corridor/Lab/Ground respectively, call `ResetPatrol` after any late assignment, read `Alert` for HUD and subscribe `Caught` to the game flow. Core applies the guard uniform using cosmetic data.
- EditMode verifies the nested prefab, torch and unobstructed patrol loops in Corridor, Lab and Ground. PlayMode exercises cycle timing, reset, alert rates, occlusion, field of view, range, hiding, single caught events and the instantiated prefab's walking and torch tracking.

- W4: `Sfx.Play(name)` provides all nine synthesized effects: click, pickup, unlock, beep, wrong, footstep, caught, victory and gameover.
- `Sfx.Music("ambient")` plays a seamless night ambience loop; `"ending"` plays a one-shot resolving tune; `"none"` stops music and tension layers. Repeating the same music call preserves the current track.
- `Sfx.Tension` (0..1) controls the level of a suspense drone and a double-pulse heartbeat during ambient music. Heartbeat rate increases with tension. Music and effects use persistent 2D AudioSources, generated clips are cached on demand, and the existing `Preferences.Volume`/AudioListener master volume controls all output.
- C5 wiring: call ambient when entering gameplay, ending on victory, none when stopping background music; call Play for corresponding events and assign Tension from the guard alert (reset to zero on entry/restart). No scene audio manager setup is required.
- EditMode tests check every generated clip for audible, unclipped samples and verify loop boundaries. PlayMode tests check actual playback, persistent host, music modes, clamped tension and master volume changes. Gameplay event wiring and Windows playback are scheduled for C5.

- W5: deterministic mipmapped plaster, terrazzo, timber, masonry and keyboard textures, cooler night ambient light, warm path lights, directional ceiling pools with a limited number of shadowed fixtures, and subtle bloom.
- Classroom received a clock, stationery, contrast under the note, bag details and an exit sign. Corridor received the lab direction plate, notice pins, locker detail and consistent service-bay markings. Lab received keyboard and power details, colored USB rests and a cabinet port panel. Ground received paving edges and joints, benches, a lit security window, a key tray and wayfinding.
- The environment generator now preserves the existing root, markers and moving-part identities when rebuilding. Compared all 59 recorded anchor IDs and poses before/after: identical. New EditMode cases verify Core's existing scene bindings and textured floors. The complete walking playthrough confirms the added props do not obstruct puzzle routes.
- Reviewed 1280 x 720 captures from each assembled level in PlayMode, including close-ups of the note, keypad, USB monitor, gate and key sill. Editor PlayMode at 1100 x 501 sampled 90 frames per level: median 2.2–2.6 ms, p95 2.5–3.2 ms (editor timing, not standalone GPU benchmarking).
- Retained the verified W5 visual settings after a subsequent optional contrast adjustment could not acquire the Unity lock during Core's Windows build. The optional source adjustments were withdrawn and the one-off screenshot/timing test removed. The last full suite ran against the delivered visuals; the extra retest was blocked by Core's pending player build.

- W6 started from Core commit `7161ced` and its 130 MB Windows build. Independently ran the story and two-launch persistence self-tests. Both returned PASS, and the ending showed YOU ESCAPED with the laptop and Hamza.
- Fixed (World, visual): finish the story and look beyond Hamza in the win screen. The road ended directly behind him against the sky. Added scenery beyond the playable street edge to carry the road, sidewalk and distant boundary through that view.
- Fixed (World, visual): enter the corridor and face the notice board by the entrance. The heading overlapped the papers. Adjusted the heading and paper layout while preserving the notice-board interaction position.
- Added story-scene tests for both loss paths. The active corridor guard took all three chances, the first capture rolled back inventory while the clock kept running, and Restart returned to the classroom. In a separate run, the classroom timer reached zero with all three chances remaining and Main Menu worked. Both cases passed in the editor and a Windows test player built from the story scenes.
- Regenerated World and rebuilt the Windows standalone with 0 build errors. The Windows story and persistence launches both passed again. The post-fix corridor and ending captures confirm the visual fixes. All 59 recorded scene anchor IDs and poses matched W5.
- The standalone victory test follows the full route with guard patrol disabled. The Windows loss tests exercise the actual guard and advance the clock to just before expiry to test the real timeout transition. A full hand-playthrough with the guard active and a listening review of the audio mix remain for C6.

- W7 adds the 24 × 9 m Offices and 16 × 12 m Library environment prefabs. Offices has seven faculty name plates, Dr Jamal’s enterable office, key board, timetable and desk drawer. Library has four numbered shelves, a loan counter and the window-side memory table. Corridor signs now point to the faculty block and retain the existing scene bindings.
- For C8, rotate the named door leaves by +90 degrees local yaw. Translate the root `Drawer` part 0.35 m along the `Markers/Drawer` forward vector. Use the `Course Code` TextMesh for the run’s timetable value. The Library’s `MemoryGirl` marker is on the floor beneath the chair facing the table. The seat top is 0.46 m above the marker.
- For C8, use each room’s four ordered patrol markers. Assign the player and guard on the `SecurityCamera` prefab and instantiate it at the Offices `Camera_1` position and rotation. The camera plays `camera` on a new sighting and raises `Spotted`. Its spotlight sweeps with the camera head. It pauses when its guard is disabled.
- Guard follows visible players from 0.4 alert, hears running within 7 m, investigates after three seconds without sight and returns to its route. Guard movement and sight check solid colliders. `Sfx.Music("memory")` plays the warm loop.
- Reviewed Unity previews of the faculty plates, office, timetable, library and memory table. All 59 existing scene anchor IDs and poses matched the prior snapshot. Automated checks cover exact contract names, capsule access and door openings, running, chase escape, guard reset and catch, camera occlusion and audio. Six-level scene assembly is C8.

- W8 used the owner’s campus photographs to model the academic block’s grey entrance portal and glazed top floor, the red brick Computer Science block’s stepped roof, cream frames and COMSATS Wah Campus sign, and the long white block’s window bands east of the playable boundary. The security booth uses the red brick and cream trim.
- The Library received pale timber shelving, coloured reading tables, square light panels and a tiled ceiling. Ground facades were merged by material and all four shelves share their book-spine mesh. Ground renderer count fell from 294 to 189 and Library from 247 to 172.
- Reviewed 1280 × 720 Unity previews of all three exteriors, the Library and the memory table. The pre- and post-W8 snapshots matched all 94 environment anchor IDs and poses and 386 collider placements across the six prefabs. EditMode checks cover facade collision and shared shelf meshes.
- Paired editor render timing used 130 samples per version and view at 1280 × 720 with a GPU readback after each render. Across five views, median deltas ranged from 0.36 ms faster to 0.22 ms slower. The largest p95 increase was 0.25 ms. These measurements cover prefab renders in the editor. Core has the scene rebuild scheduled for C9.

## Test results

| Date | Milestone | EditMode | PlayMode | Notes |
|---|---|---|---|---|
| 2026-12-19 | W1 reconcile | 3/3 | 5/5 | Baseline passed |
| 2026-12-19 | W1 | 9/9 | 9/9 | Includes concurrent C1 tests and both World environment cases |
| 2026-12-19 | W2 reconcile | 9/9 | 9/9 | W1 and C1 baseline passed |
| 2026-12-19 | W2 | 14/14 | 17/17 | Includes committed C2 tests and all four World environment cases |
| 2026-12-19 | W3 reconcile | 14/14 | 17/17 | W2 and C2 baseline passed |
| 2026-12-19 | W3 | 17/17 | 25/25 | Includes C3 and new guard tests |
| 2026-12-19 | W4 reconcile | 17/17 | 25/25 | W3 and C3 baseline passed |
| 2026-12-19 | W4 | 34/34 | 29/29 | Audio tests and concurrent C4 tests |
| 2026-12-19 | W5 reconcile | 34/34 | 29/29 | W4 and committed C4 baseline passed |
| 2026-12-19 | W5 | 38/38 | 33/33 | Includes temporary capture/timing case and concurrent C5 sound tests; complete walking playthrough passed |
| 2026-12-19 | W6 reconcile | 38/38 | 32/32 | Committed C5 baseline; independent Windows story and persistence both passed |
| 2026-12-19 | W6 | 38/38 | 34/34 | Both new loss tests passed in a Windows test player. Rebuilt standalone story and persistence passed. |
| 2026-12-19 | W7 reconcile | 39/39 | 38/38 | Committed C7 baseline passed |
| 2026-12-19 | W7 | 45/45 | 43/43 | Includes the existing four-level story and the new environment, stealth and audio tests |
| 2026-12-19 | W8 reconcile | 45/45 | 46/46 | Retry passed with the concurrent C8 scenes and tests |
| 2026-12-19 | W8 | 46/46 | 46/46 | Six-level playthrough, route and collider checks passed |

## Assets added

| Asset | Source | Licence | Notes |
|---|---|---|---|
| Classroom and Corridor geometry, props and materials | Procedural Unity builder | Project-owned | Unity cube mesh and built-in LegacyRuntime font; no downloaded assets |
| CampusLighting profile | Project-generated URP settings | Project-owned | Shared by both environments |
| Lab and Ground geometry, props and materials | Procedural Unity builder | Project-owned | Unity cube, cylinder and sphere primitives |
| NightSky and WorldText | Project-generated sky material and shader | Project-owned | Built-in procedural sky shader and font atlas |
| Guard prefab and torch | Shared character rig and procedural Unity builder | Project-owned | Uses existing World materials |
| Synthesized sound effects, ambient, ending, suspense and heartbeat | Procedural C# synthesis | Project-owned | Generated at runtime; no imported audio |
| Surface textures, detail props and revised light profile | Procedural Unity editor builder | Project-owned | No external textures or photographs |
| Offices, Library and SecurityCamera | Procedural Unity builder | Project-owned | Uses the shared environment materials and primitives |
| Memory music and camera sound | Procedural C# synthesis | Project-owned | Generated at runtime |
| Campus facades, Library shelving and finishes | Procedural Unity builder | Project-owned | Modelled from ignored local references |
