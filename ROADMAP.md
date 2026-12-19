# Roadmap

Two agents work at the same time in the same folder, each only on its own files (see `AGENTS.md`).

- **Core lane (Claude Code):** character, menus, game rules, puzzles, UI, assembly and build.
- **World lane (Codex):** environments, guard AI, audio, visual polish, independent QA.

## Phases

The two milestones of a phase run in parallel. A milestone needs only work from **earlier** phases, so neither
agent waits for the other inside a phase. The one exception is phase 6, where C6 follows W6.

| Phase | Claude Code | Needs | Codex | Needs |
|---|---|---|---|---|
| 1 | C1 Customization and main menu | M1 | W1 Classroom and corridor | M1 |
| 2 | C2 Core gameplay systems | C1 | W2 Lab, ground and gate | W1 |
| 3 | C3 Game state and UI | C2 | W3 Guard AI and stealth | M1 |
| 4 | C4 Level assembly and puzzles | C3, W1–W3 | W4 Audio | M1 |
| 5 | C5 Sound wiring and Windows build | C4, W4 | W5 Atmosphere and polish | W1–W4 |
| 6 | C6 Fixes, final build and documents | W6 | W6 Independent QA | C5 |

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
  - [x] Guard per level (cycle 20, 16, 12 s) with uniform; Hamza at the ending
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
  - [ ] Fix Core-side defects from W6
  - [ ] Final build and re-run of the playthrough
  - [ ] Final documents, merging both lane files
- **Acceptance:** no open defects without a note; documents match the build.
- **Testing:** full run, plus a manual playthrough by the owner.
- **Status:** Not started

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
  - [ ] Play through the phase 5 build and test every win and lose path
  - [ ] Fix World-side defects; list Core-side defects in `lanes/world.md`
- **Acceptance:** every defect is fixed or written down with steps to reproduce.
- **Testing:** all tests; defect list.
- **Status:** Not started
