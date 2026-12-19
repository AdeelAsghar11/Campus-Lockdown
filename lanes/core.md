# Core lane (Claude Code)

Only Claude Code edits this file.

## Status
**C4 complete.** Next: **C5**, sound wiring and Windows build (needs World W4).

## For the World lane
Items Codex must handle at its next Reconcile step, numbered `C-1`, `C-2`, ...
- C-1: from W5 on, the levels are built on your environments. Keep the names of markers and opening parts, and
  keep the walking routes in `Tests/PlayMode/PlaythroughTests.cs` clear when adding colliders; run all tests.

## Resolved items from the World lane
- W-1: the gameplay camera made by `ProjectBuilder.AddPlayer` now renders post-processing.

## Changes
- C1: main menu (Play, Customize Character, How to Play, Settings, Quit) in `MainMenu.unity`, now the first scene.
- C1: customization screen with 10 categories, live preview, turning, Apply and Save, Reset to Default.
- C1: cosmetic data in `Resources/Cosmetics`; new hairstyles, beards, waistcoat, outfits, glasses, caps, watches.
- C2: `RunState`, `Game`, `GameSettings`; six-slot inventory with keys 1-6, mouse wheel, F to examine.
- C2: `Pickup`, `Door`, `Keypad`, `UsbCabinet`, `ExitZone`; close-up, keypad and USB panels; 5 s penalty.
- C2: story items in `Resources/Items`; every interaction can be tried in the sandbox.
- C3: clock, chances, hints, objective and alert meter on screen; pause, victory and game-over screens; restart.
- C3: entering a level is its checkpoint; being caught reloads it and keeps the clock running.
- C3: `LevelInfo` holds objectives and hints; the sandbox has a test alarm in place of the guard.
- C4: `LevelBuilder` makes the four level scenes; Play Game and Restart start at level 1.
- C4: `GuardWatch` wires the guard to the HUD and game; `Wardrobe` dresses the guard and Hamza.
- C4: the lab starts the player at its own point, out of the guard's line.
- The saved look is worn by the player in every scene. `Character.prefab` itself stays default.
- Menus and HUD scale so that nothing overlaps in windows that are not 16:9.

## Known issues
- No sound until C5.
- Nobody has played the levels by hand, so difficulty with the guard active is untested.
- `build core` still rewrites both Core scenes with new internal ids. Harmless, but noisy in diffs.
- Waistcoat clips slightly where it meets the sleeves.
- Backed into a tight corner, the camera crowds into the back of Majid's head.
- Likeness is generic until reference photographs arrive.

## Test results

| Date | Milestone | EditMode | PlayMode | Notes |
|---|---|---|---|---|
| 2026-12-19 | C1 | 9/9 pass | 9/9 pass | Every option rendered and checked; menu screens captured in Play mode. Not tried by hand with a real mouse. |
| 2026-12-19 | C2 | 14/14 pass | 17/17 pass | Sandbox and panels captured in Play mode. Not played by hand. Includes World tests in progress. |
| 2026-12-19 | C3 | 17/17 pass | 25/25 pass | Win, timeout, caught and restart paths; HUD, pause and end screens captured. Not played by hand. Includes World tests in progress. |
| 2026-12-19 | C4 | 34/34 pass | 29/29 pass | Playthrough from menu to ending (guard off); guard wiring tested; each level captured; idle start safe for 60 s. Not played by hand. |
