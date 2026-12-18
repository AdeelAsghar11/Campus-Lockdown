# Core lane (Claude Code)

Only Claude Code edits this file.

## Status
**C1 complete.** Next: **C2**, core gameplay systems.

## For the World lane
Items Codex must handle at its next Reconcile step, numbered `C-1`, `C-2`, ...
- None.

## Resolved items from the World lane
- W-1: the gameplay camera made by `ProjectBuilder.AddPlayer` now renders post-processing.

## Changes
- C1: main menu (Play, Customize Character, How to Play, Settings, Quit) in `MainMenu.unity`, now the first scene.
- C1: customization screen with 10 categories, live preview, turning, Apply and Save, Reset to Default.
- C1: cosmetic data in `Resources/Cosmetics`; new hairstyles, beards, waistcoat, outfits, glasses, caps, watches.
- The saved look is worn by the player in every scene. `Character.prefab` itself stays default.
- Menus and HUD scale so that nothing overlaps in windows that are not 16:9.

## Known issues
- **Play Game** opens the sandbox test room until C4 builds the levels.
- `build core` still rewrites both Core scenes with new internal ids. Harmless, but noisy in diffs.
- Waistcoat clips slightly where it meets the sleeves.
- Likeness is generic until reference photographs arrive.

## Test results

| Date | Milestone | EditMode | PlayMode | Notes |
|---|---|---|---|---|
| 2026-12-19 | C1 | 9/9 pass | 9/9 pass | Every option rendered and checked; menu screens captured in Play mode. Not tried by hand with a real mouse. |
