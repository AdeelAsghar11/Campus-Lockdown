# Progress log

Live status of each lane: [lanes/core.md](lanes/core.md) and [lanes/world.md](lanes/world.md).

## History
- 2026-12-19 · M0: environment inspected, Git configured, documentation written.
- 2026-12-19 · M1: generated humanoid Majid (shalwar kameez, waistcoat, short beard), third-person controller and
  camera, procedural idle/walk/run/reach/crouch, interaction prompt, `Sandbox` test room.
- 2026-12-19 · Work split into two lanes that share one folder, with `Tools/agent.ps1` serializing Unity and Git.
- 2026-12-19 · C1: main menu and data-driven character customization. W1: classroom and corridor.
- 2026-12-19 · C2, C3: inventory and puzzles, then clock, chances, hints, pause, end screens and checkpoints.
  W2: computer lab and ground. W3: guard patrol and stealth.
- 2026-12-19 · C4: the four levels assembled; the story can be played from the menu to the ending.
- 2026-12-19 · C5, W4, W5: sound, visual polish and the Windows build, which plays itself through without errors.
- 2026-12-19 · W6 passed. Majid reshaped from reference photographs; campus backdrop added to the main menu.

- 2026-12-19 · Second round planned (phases 7 to 9): two new places, harder stealth and puzzles.

- 2026-12-19 · C6, C7: Codex's findings fixed; changing codes, notebook, photos and the memory scene.
- 2026-12-19 · W7, C8: the faculty offices and the library built and joined into the story, now six levels.
- 2026-12-20 · W8: the campus buildings modelled on the real ones. Menu and love themes, a full screen switch and
  a Windows installer added.

## Decisions
- The owner asked for real faculty names on office name plates. Names only: no likeness, words or actions.
- Generated stylized humanoid and generated geometry/audio: no external assets.
- Commits use the GitHub noreply address of the owner's account.
- `com.unity.ai.assistant` updated to 2.23.0-pre.2 because 2.9.0-pre.2 did not compile.
- `com.unity.test-framework` is a direct dependency.

## Waiting on the owner
- A look at Majid, the menu and the new features.
- A playthrough with the guard active.
