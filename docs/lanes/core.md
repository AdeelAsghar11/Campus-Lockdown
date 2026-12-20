# Core lane (Claude Code)

Only Claude Code edits this file.

## Status
**C8 complete**: the story is six levels. Next for Core: **C9**, which needs W9.

## For the World lane
Items Codex must handle at its next Reconcile step, numbered `C-1`, `C-2`, ...
- C-4 (for information, nothing to fix): the owner asked for menu and flashback music. They are in Core's
  `Scripts/Gameplay/Themes.cs`, so no World file changed. The game no longer calls `Sfx.Music("memory")`;
  keep it, or take the themes into `Sfx` if you would rather own them.
- C-3 (now milestone W8): the owner wants the buildings in the game to resemble the real campus. Reference photographs are in
  `Reference/campus/` (git-ignored: never commit them): a pale stone academic block with a grey entrance portal and
  glass top floor, a long white block with dark window bands, and red brick blocks with cream window frames and a
  "COMSATS Wah Campus" sign. The environments are yours; `Editor/CampusBackdrop.cs` shows the look used behind the
  menu. Keep markers and walking routes clear.

## Resolved items from the World lane
- W-1: the gameplay camera made by `ProjectBuilder.AddPlayer` now renders post-processing.
- W-2: level scenes regenerated from the final World prefabs, then the Windows build made from them.
- W-3: with no room behind, the camera now rises and steps aside; the classroom whiteboard reads at the start.
- W-4: the sleeves are shallower at the shoulder and stay inside the waistcoat.
- W-5: reviewed. The editor writes `managedCodeVariant` and `preloadedAssets` while building; left out of the
  repository. The warnings are mostly package (Sentis) shader variants.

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
- C5: every sound and music cue is wired; the guard's alert drives the tension layer.
- C5: **Campus Lockdown > Build Windows** and `agent.ps1 player`; the test room is left out of the build.
- C5: `-autotest` makes the built game play the story and check what survives a restart. The walkthrough is shared
  with the PlayMode test (`Scripts/Core/Playthrough.cs`).
- C5: buttons no longer flash white as a screen opens.
- Owner request: the default hair and beard, brows and eye colour now follow Majid's photographs; the pakol is a
  little roomier. Saved looks still load (asset names unchanged).
- Owner request: the main menu has the campus at night behind it.
- `agent.ps1` recompiles when a changed script was missed and Unity reports "up_to_date".
- C7: `Codes` (seeded per run) and `RunCodes`, which rewrites the signs named in the contracts.
- C7: `Keepsake`, `Memory`, `Prefabs/Visitor.prefab`, notebook on J, `ProceduralAnimator.sitting`.
- Owner request: the friend is Ismail (the `Hamza` marker keeps its name), and the phone is found in the lab.
- C8: `Level_Offices` and `Level_Library`; `Codes` also picks the drawer's course code and the shelf with her book.
- C8: `Keypad` can be a drawer's lock; `GuardWatch` reports what the security camera sees.
- C8: in the library the player starts at (5.2, -5.2), because the guard's round sees the `Spawn` marker.
- C7: the walkthrough reads this run's codes and picks up the three photos. It no longer assumes `4179`.
- The saved look is worn by the player in every scene. `Character.prefab` itself stays default.
- Menus and HUD scale so that nothing overlaps in windows that are not 16:9.

## Known issues
- Sounds are checked to fire, but nobody has listened to the mix, including the two new themes.
- Nobody has played the levels by hand, so difficulty with the guard active is untested, and so is whether
  six levels fit comfortably in the 15 minutes.
- The offices and the library both start the player behind a screen, so the first view is mostly screen and wall.
- The level scenes resolve against the committed World prefabs; rebuild them once W8 is committed (C9).
- `build core` still rewrites both Core scenes with new internal ids. Harmless, but noisy in diffs.

## Test results

| Date | Milestone | EditMode | PlayMode | Notes |
|---|---|---|---|---|
| 2026-12-19 | C1 | 9/9 pass | 9/9 pass | Every option rendered and checked; menu screens captured in Play mode. Not tried by hand with a real mouse. |
| 2026-12-19 | C2 | 14/14 pass | 17/17 pass | Sandbox and panels captured in Play mode. Not played by hand. Includes World tests in progress. |
| 2026-12-19 | C3 | 17/17 pass | 25/25 pass | Win, timeout, caught and restart paths; HUD, pause and end screens captured. Not played by hand. Includes World tests in progress. |
| 2026-12-19 | C4 | 34/34 pass | 29/29 pass | Playthrough from menu to ending (guard off); guard wiring tested; each level captured; idle start safe for 60 s. Not played by hand. |
| 2026-12-19 | C5 | 38/38 pass | 32/32 pass | Built game played menu to ending (guard off) and kept the saved look and volume over a restart. Not played by hand. |
| 2026-12-19 | Likeness and menu | 38/38 pass | 34/34 pass | Close-up and menu renders reviewed; built game self-test passed. |
| 2026-12-19 | C7 | 39/39 | 38/38 | Built game played menu to ending twice with this run's codes and all photos (guard off). Memory scene checked by test and render, not seen in play. Not played by hand. |
| 2026-12-19 | Ismail and phone | 42/42 | 41/43 | The two failures were guard tests of W7 while it was being written. |
| 2026-12-19 | Ismail and phone, with W7 | 45/45 | 43/43 | Built game self-test passed twice (guard off). |
| 2026-12-19 | C8 | 45/45 | 46/46 | Six levels; built game self-test passed twice (guard and camera off), with Codex's unfinished W8 files on disk for the last run. Not played by hand. |
| 2026-12-20 | Menu and love themes | 47/47 | 47/47 | Scenes rebuilt with the W8 environments; built game self-test passed twice. |
