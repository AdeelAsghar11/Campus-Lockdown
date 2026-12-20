# Testing

## How to run
`pwsh Tools/agent.ps1 test` compiles and runs every EditMode and PlayMode test in the open editor.
Core tests sit in `Tests/{EditMode,PlayMode}`, World tests in their `World/` subfolders.

### The built game
After `pwsh Tools/agent.ps1 player core`, run these one after the other. Each starts the game, which plays by itself,
writes `PASS` or `FAIL` and screenshots next to the report, and closes. The mouse is left alone.

```
Builds\Windows\CampusLockdown.exe -autotest C:\temp\run1.txt
Builds\Windows\CampusLockdown.exe -autotest C:\temp\run2.txt -expect-saved
```

The first plays the whole story (guard off) and saves a changed look and volume; the second checks they survived
the restart and puts the previous ones back.

## Coverage plan

| Area | Method | Lane |
|---|---|---|
| Humanoid avatar, cosmetic catalog, save/load | EditMode | Core |
| Rules: timer, chances, hints, penalty, inventory, checkpoint | EditMode | Core |
| Movement, collision, interaction | PlayMode | Core |
| Environment markers and colliders, audio clips | EditMode | World |
| Guard detection and hiding | PlayMode | World |
| Scene wiring, full playthrough | EditMode, PlayMode | Core (C4) |
| Built game: playthrough and persistence across launches | `-autotest` run of the exe | Core (C5) |
| Feel: keyboard/mouse, camera, difficulty, audio | Manual | Owner |

## Results
World-lane runs are listed in `lanes/world.md`.

| Date | Milestone | EditMode | PlayMode | Notes |
|---|---|---|---|---|
| 2026-12-21 | Final (W9, C9) | 47/47 pass | 47/47 pass | The owner tested the game by hand and reported it finished. Automated counts are from the last run (2026-12-20); no game code has changed since. |
| 2026-12-20 | Menu and love themes | 47/47 pass | 47/47 pass | Themes checked for length, loudness, clipping and loop seam; built game self-test passed twice. Nobody has listened to them in the game. |
| 2026-12-19 | C8 | 45/45 pass | 46/46 pass | Six levels walked from the menu to the ending; the built game did the same twice with all five photos (guard and camera off). Both new levels safe to stand at the start for 30 s. Renders reviewed; not played by hand. |
| 2026-12-19 | C7 | 39/39 pass | 38/38 pass | Built game played menu to ending twice with this run's codes and all photos (guard off). Memory scene checked by test and render, not seen in play. Not played by hand. |
| 2026-12-19 | W6 | 38/38 pass | 34/34 pass | Win and both loss paths in the Windows build (see `lanes/world.md`) |
| 2026-12-19 | C5 | 38/38 pass | 32/32 pass | Windows build: story menu to ending (guard off), look and volume kept over a restart, screenshots reviewed. Sound not listened to; not played by hand |
| 2026-12-19 | C4 | 34/34 pass | 29/29 pass | Full playthrough on foot from the menu (guard off), guard wiring per level, level screenshots. Not played by hand |
| 2026-12-19 | C3 | 17/17 pass | 25/25 pass | Checkpoint, hints, pause, win, timeout, caught, restart; screenshots reviewed. Not played by hand |
| 2026-12-19 | C2 | 14/14 pass | 17/17 pass | Run rules, every puzzle in the sandbox, number and inventory keys; screenshots reviewed. Not played by hand |
| 2026-12-19 | M1 | 3/3 pass | 5/5 pass | Screenshots of character and in-game camera reviewed |

M1 covered: valid Humanoid avatar, skinned default outfit, attachment points; walk vs run, walls stop player and
camera, interaction range and prompt, idle arm pose, W key drives movement with swinging legs.

The owner tested the game by hand (reported 2026-12-21). Earlier rows above record what had and had not been
checked on their dates.

Known defects: none recorded.
