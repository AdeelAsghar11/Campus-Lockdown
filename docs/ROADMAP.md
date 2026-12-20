# Roadmap

Two agents work at the same time in the same folder, each only on its own files (see `AGENTS.md`).

- **Core lane (Claude Code):** character, menus, game rules, puzzles, UI, assembly and build.
- **World lane (Codex):** environments, guard AI, audio, visual polish, independent QA.

## Phases

The two milestones of a phase run in parallel. A milestone needs only work from **earlier** phases, so neither
agent waits for the other inside a phase. The exceptions are phases 6 and 9, where Core follows World's QA.

| Phase | Claude Code | Needs | Codex | Needs |
|---|---|---|---|---|
| 1 | C1 Customization and main menu | M1 | W1 Classroom and corridor | M1 |
| 2 | C2 Core gameplay systems | C1 | W2 Lab, ground and gate | W1 |
| 3 | C3 Game state and UI | C2 | W3 Guard AI and stealth | M1 |
| 4 | C4 Level assembly and puzzles | C3, W1–W3 | W4 Audio | M1 |
| 5 | C5 Sound wiring and Windows build | C4, W4 | W5 Atmosphere and polish | W1–W4 |
| 6 | C6 Fixes, final build and documents | W6 | W6 Independent QA | C5 |
| 7 | C7 Changing codes, notebook, photos, memory | C6 | W7 New places and a smarter guard | W6 |
| 8 | C8 Six-level story | C7, W7 | W8 Campus look | W6 |
| 9 | C9 Fixes, final build and documents | W9 | W9 QA of the six levels | C8 |

Phases 7 to 9 are the second round, asked for by the owner: the game was too short and too easy.
Their contracts are in `ARCHITECTURE.md` > "Contracts for phases 7 and 8".

Every milestone starts with **Reconcile** (read both lane files, run all tests, fix your side) and ends with
tests, commit, push, stop. Live status is in `lanes/`; Core ticks this file from those notes.

---

## M0 — Project initialization — Done
Repository-local Git identity, ignore and LFS rules, documentation, first push.

## M1 — Character and player controller — Done
Generated Humanoid Majid, third-person controller and camera, procedural animation, interaction, sandbox scene.
3 EditMode and 5 PlayMode tests. Likeness stays generic until reference photos arrive.

---

# Core lane (Claude Code)

## C1 — Character customization and main menu
- **Tasks:**
  - [x] Cosmetic definitions (hair, hair colour, beard, eyewear, outfit, colours, waistcoat, headwear, watch)
  - [x] Main menu (Play, Customize, How to Play, Settings, Quit)
  - [x] Customization screen: preview, rotate, previous/next, apply and save, reset, back
  - [x] Saved appearance applied wherever the player appears
- **Deliverables:** `MainMenu` scene, `Resources/Cosmetics`, `CharacterCustomizationManager`.
- **Acceptance:** at least two working options per category; choice survives a restart; no dead buttons.
- **Testing:** EditMode catalog and save/load tests; PlayMode preview test.
- **Status:** Done. Play opens the test room until C4.

## C2 — Core gameplay systems
- **Tasks:**
  - [x] `RunState`, `Game`, `GameSettings`
  - [x] Six-slot inventory and item data
  - [x] Inspect, pickup, locked door, keypad, USB cabinet, exit zone
  - [x] Inspect, keypad and USB panels; 5 s wrong-answer penalty
- **Acceptance:** seventh item refused; wrong answer costs 5 s; right answer unlocks. Proven in the sandbox.
- **Testing:** EditMode run-state tests; PlayMode interaction tests.
- **Status:** Done, proven in the sandbox

## C3 — Game state and UI
- **Tasks:**
  - [x] HUD: timer, chances, inventory, alert meter, objective
  - [x] Three hints at 20 s each
  - [x] Pause, victory and game-over screens, restart, checkpoints
- **Acceptance:** every win and lose path reachable and restartable.
- **Testing:** EditMode rules tests; PlayMode timeout, caught and restart tests.
- **Status:** Done, proven in the sandbox

## C4 — Level assembly and puzzle progression
- **Tasks:**
  - [x] Build the four level scenes from environment prefabs, markers and Core interactables
  - [x] Guard per level (cycle 20, 16, 12 s) with uniform; Ismail at the ending
  - [x] Note, bag, key; ID card, clues, keypad; USB drives, laptop; gate key, gate, escape
- **Acceptance:** automated playthrough reaches victory.
- **Testing:** PlayMode end-to-end test.
- **Status:** Done; the automated playthrough runs with the guard switched off, stealth is tested separately

## C5 — Sound wiring and Windows build
- **Tasks:**
  - [x] Sounds and music wired to game events
  - [x] Windows standalone build
  - [x] Automated playthrough inside the built game; persistence across two launches
- **Acceptance:** built game completes the automated playthrough without errors.
- **Testing:** as above.
- **Status:** Done

## C6 — Fixes, final build and documents
- **Tasks:**
  - [x] Fix Core-side defects from W6
  - [x] Final build and re-run of the playthrough
  - [x] Final documents, merging both lane files
- **Acceptance:** no open defects without a note; documents match the build.
- **Testing:** full run, plus a manual playthrough by the owner.
- **Status:** Done; tested by hand by the owner

---

## C7 — Changing codes, notebook, memory photos, memory scene
- **Needs:** C6.
- **Tasks:**
  - [x] Codes and the USB order chosen per run and written onto the World signs
  - [x] Notebook (J) that keeps every clue read
  - [x] Memory photos in the existing levels, counted at the ending
  - [x] Memory scene and her character, tried in the sandbox
- **Acceptance:** two runs can have different codes; a run keeps its codes after being caught; the playthrough passes.
- **Testing:** EditMode code and notebook tests; PlayMode puzzle, notebook and memory tests.
- **Status:** Done

## C8 — Six-level story
- **Needs:** C7, W7.
- **Tasks:**
  - [x] `Level_Offices` and `Level_Library` with their puzzles, photos, guard and camera
  - [x] Story, objectives and hints for six levels; the playthrough walks all of them
  - [x] Windows build and self-test
- **Acceptance:** built game completes the six-level playthrough without errors.
- **Testing:** PlayMode end-to-end test; built-game self-test.
- **Status:** Done

## C9 — Fixes, final build and documents
- **Needs:** W9.
- **Tasks:**
  - [x] Fix Core-side defects from W9
  - [x] Final build, self-test and documents
- **Acceptance:** no open defects without a note; documents match the build.
- **Testing:** full run, plus a manual playthrough by the owner.
- **Status:** Done; the owner tested the game by hand

---

# World lane (Codex)

Contracts (prefab names, markers, class signatures) are in `ARCHITECTURE.md` > "Contracts between lanes".

## W1 — Classroom and corridor
- **Tasks:**
  - [x] `Campus Lockdown > Build World` menu with modular props and materials
  - [x] `Classroom` and `Corridor` environment prefabs with all their markers
  - [x] Clue text on whiteboard, room plate, poster, locker and keypad label
  - [x] Atmosphere component (fog, ambient), lights and post-processing volume
- **Deliverables:** `Editor/World`, `Art/World`, `Prefabs/Environments/{Classroom,Corridor}.prefab`.
- **Acceptance:** the player prefab can walk to every marker; walls block player and camera; rooms are readable.
- **Testing:** EditMode marker and collider tests; screenshot review.
- **Status:** Done (see `lanes/world.md`)

## W2 — Computer lab, ground and gate
- **Tasks:**
  - [x] `Lab` with desks, monitors, sequence screen and cabinet with a movable door
  - [x] `Ground` with buildings, paths, parking, trees, guard room and a movable main gate
- **Deliverables:** `Prefabs/Environments/{Lab,Ground}.prefab`.
- **Acceptance:** as W1; the ground has two usable hiding places.
- **Testing:** as W1.
- **Status:** Done (see `lanes/world.md`)

## W3 — Guard AI and stealth
- **Tasks:**
  - [x] `GuardAI` waypoint patrol with cycle time
  - [x] Field of view, line of sight, alert meter value, `Caught` event
  - [x] Guard prefab with torch light
- **Deliverables:** `Scripts/Guard`, `Prefabs/Guard/Guard.prefab`.
- **Acceptance:** seen player fills the meter; hidden, occluded or behind-the-guard player does not.
- **Testing:** PlayMode detection tests.
- **Status:** Done (see `lanes/world.md`)

## W4 — Audio
- **Tasks:**
  - [x] `Sfx.Play` effects (see contract), synthesized in code
  - [x] Ambient loop, ending tune, tension and heartbeat
- **Deliverables:** `Scripts/Audio`.
- **Acceptance:** every contract name produces a sound; respects master volume.
- **Testing:** EditMode test that each name yields a non-silent clip.
- **Status:** Done (see `lanes/world.md`)

## W5 — Atmosphere and visual polish
- **Tasks:**
  - [x] Lighting, materials, props and readable interaction cues in the four environments
  - [x] Screenshot review of each
- **Acceptance:** rooms readable, interaction points findable, markers unchanged, frame rate steady.
- **Testing:** all tests still pass; screenshot review.
- **Status:** Done (see `lanes/world.md`)

## W6 — Independent QA of the build
- **Tasks:**
  - [x] Play through the phase 5 build and test every win and lose path
  - [x] Fix World-side defects; list Core-side defects in `lanes/world.md`
- **Acceptance:** every defect is fixed or written down with steps to reproduce.
- **Testing:** all tests; defect list.
- **Status:** Done (see `lanes/world.md`)

## W7 — New places and a smarter guard
- **Needs:** W6 and the phase 7 contracts in `ARCHITECTURE.md`.
- **Tasks:**
  - [x] `Offices` and `Library` environment prefabs with their markers, name plates and moving parts
  - [x] Corridor signs point to the faculty block
  - [x] Guard hears running, investigates and chases
  - [x] `SecurityCamera` script and prefab
  - [x] `memory` music and `camera` sound
- **Acceptance:** every contract name exists; the player capsule reaches every marker; a running player is heard
  and a walking one is not; a chase can be escaped; the four-level story still passes.
- **Testing:** EditMode marker and collider tests; PlayMode guard, hearing, chase and camera tests.
- **Status:** Done (see `lanes/world.md`)

## W8 — Campus look
- **Needs:** W6.
- **Tasks:**
  - [x] Buildings resemble the real campus (item C-3 in `lanes/core.md`, pictures in `Reference/campus/`)
- **Acceptance:** recognisably the same buildings; markers, walking routes and frame rate unchanged.
- **Testing:** all tests; screenshot review.
- **Status:** Done (see `lanes/world.md`)

## W9 — QA of the six levels
- **Needs:** C8.
- **Tasks:**
  - [x] Play the phase 8 build with the guard active, every win and lose path, and listen to the audio
  - [x] Fix World-side defects; list Core-side defects in `lanes/world.md`
- **Acceptance:** every defect is fixed or written down with steps to reproduce.
- **Testing:** all tests; defect list; a time for a first playthrough.
- **Status:** Done; tested by hand by the owner

