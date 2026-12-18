# Roadmap

Two agents work at the same time, each in its own clone and each only on its own files (see `AGENTS.md`).

- **Core lane (Claude Code):** character, menus, game rules, puzzles, UI, assembly and build.
- **World lane (Codex):** environments, guard AI, audio, visual polish.

```
M0 ─ M1 ─┬─ Core:  C1 ── C2 ── C3 ───────────┐
         │                                   ├─ J1 ── J2 ── J3
         └─ World: W1 ── W2 ── W3 ── W4 ─────┘
```

`C` and `W` milestones never wait for the other lane. `J` milestones are sync points.
If your next milestone is blocked, say so and stop; do not start the other lane's work.

Every milestone ends with: compile, all tests, documentation, commit, push to `main`, verify, stop.

| ID | Milestone | Owner | Needs | Was |
|---|---|---|---|---|
| C1 | Customization and main menu | Claude Code | M1 | M2 |
| C2 | Core gameplay systems | Claude Code | C1 | M3 |
| C3 | Game state and UI | Claude Code | C2 | M7 |
| W1 | Classroom and corridor | Codex | M1 | M4 |
| W2 | Computer lab, ground and gate | Codex | W1 | M4 |
| W3 | Guard AI and stealth | Codex | M1 | M5 |
| W4 | Audio | Codex | M1 | M8 |
| J1 | Level assembly and puzzle progression | Claude Code | C3, W1–W4 | M6 |
| J2 | Atmosphere and visual polish | Codex | J1 | M8 |
| J3 | QA and Windows build | Claude Code, verified by Codex | J2 | M9 |

---

## M0 — Project initialization
- **Objective:** working repository and documented plan.
- **Tasks:**
  - [x] Inspect environment, Git, packages
  - [x] Repository-local Git identity, ignore rules, LFS attributes
  - [x] Project documentation
- **Dependencies:** none.
- **Deliverables:** documentation set, first commit on GitHub.
- **Acceptance:** push succeeds; no private files tracked.
- **Testing:** `git status`, remote check.
- **Status:** Done

## M1 — Character and player controller
- **Objective:** a humanoid Majid walks around with a third-person camera and can interact.
- **Tasks:**
  - [x] Generated skinned humanoid with Humanoid avatar
  - [x] WASD movement, run, camera-relative rotation, collision
  - [x] Orbit camera with collision
  - [x] Idle, walk, run, interact, crouch animation
  - [x] Interaction targeting and prompt
- **Dependencies:** M0.
- **Deliverables:** character prefab, player prefab, controller scripts.
- **Acceptance:** avatar is a valid humanoid; player moves, stops at walls, camera stays inside rooms.
- **Testing:** 3 EditMode and 5 PlayMode tests, screenshot review.
- **Status:** Done (likeness still generic until reference photos arrive)

---

# Core lane (Claude Code)

## C1 — Character customization and main menu
- **Objective:** data-driven cosmetics, main menu, saved appearance.
- **Tasks:**
  - [ ] Cosmetic definitions (hair, hair colour, beard, eyewear, outfit, colours, waistcoat, headwear, watch)
  - [ ] Main menu (Play, Customize, How to Play, Settings, Quit)
  - [ ] Customization screen: preview, rotate, previous/next, apply and save, reset, back
  - [ ] Saved appearance applied wherever the player appears
- **Dependencies:** M1.
- **Deliverables:** `MainMenu` scene, `Resources/Cosmetics`, `CharacterCustomizationManager`.
- **Acceptance:** at least two working options per category; choice survives a restart; no dead buttons.
- **Testing:** EditMode catalog and save/load tests; PlayMode preview test.
- **Status:** Not started

## C2 — Core gameplay systems
- **Objective:** rules, inventory and every interactable the levels need, proven in the sandbox.
- **Tasks:**
  - [ ] `RunState`, `Game`, `GameSettings`
  - [ ] Six-slot inventory and item data
  - [ ] Inspect, pickup, locked door, keypad, USB cabinet, exit zone
  - [ ] Inspect, keypad and USB panels; 5 s wrong-answer penalty
- **Dependencies:** C1.
- **Deliverables:** `Scripts/Core`, `Scripts/Gameplay`, item assets.
- **Acceptance:** seventh item refused; wrong answer costs 5 s; right answer unlocks.
- **Testing:** EditMode run-state tests; PlayMode interaction tests.
- **Status:** Not started

## C3 — Game state and UI
- **Objective:** timer, chances, hints, checkpoints and every screen.
- **Tasks:**
  - [ ] HUD: timer, chances, inventory, alert meter, objective
  - [ ] Three hints at 20 s each
  - [ ] Pause, victory and game-over screens, restart, checkpoints
- **Dependencies:** C2.
- **Acceptance:** every win and lose path reachable and restartable.
- **Testing:** EditMode rules tests; PlayMode timeout, caught and restart tests.
- **Status:** Not started

---

# World lane (Codex)

Contracts (prefab names, markers, class signatures) are in `ARCHITECTURE.md` > "Contracts between lanes".

## W1 — Classroom and corridor
- **Objective:** two explorable 3D environments with night lighting.
- **Tasks:**
  - [ ] `Campus Lockdown > Build World` menu with modular props and materials
  - [ ] `Classroom` and `Corridor` environment prefabs with all their markers
  - [ ] Clue text on whiteboard, room plate, poster, locker and keypad label
  - [ ] Atmosphere component (fog, ambient), lights and post-processing volume
- **Dependencies:** M1.
- **Deliverables:** `Editor/World`, `Art/World`, `Prefabs/Environments/{Classroom,Corridor}.prefab`.
- **Acceptance:** the player prefab can walk to every marker; walls block player and camera; rooms are readable.
- **Testing:** EditMode marker and collider tests; screenshot review.
- **Status:** Not started

## W2 — Computer lab, ground and gate
- **Objective:** the other two environments.
- **Tasks:**
  - [ ] `Lab` with desks, monitors, sequence screen and cabinet with a movable door
  - [ ] `Ground` with buildings, paths, parking, trees, guard room and a movable main gate
- **Dependencies:** W1.
- **Deliverables:** `Prefabs/Environments/{Lab,Ground}.prefab`.
- **Acceptance:** as W1; the ground has two usable hiding places.
- **Testing:** as W1.
- **Status:** Not started

## W3 — Guard AI and stealth
- **Objective:** a patrolling guard that sees fairly.
- **Tasks:**
  - [ ] `GuardAI` waypoint patrol with cycle time
  - [ ] Field of view, line of sight, alert meter value, `Caught` event
  - [ ] Guard prefab with torch light
- **Dependencies:** M1.
- **Deliverables:** `Scripts/Guard`, `Prefabs/Guard/Guard.prefab`.
- **Acceptance:** seen player fills the meter; hidden, occluded or behind-the-guard player does not.
- **Testing:** PlayMode detection tests.
- **Status:** Not started

## W4 — Audio
- **Objective:** all sound synthesized in code, no external files.
- **Tasks:**
  - [ ] `Sfx.Play` effects (see contract)
  - [ ] Ambient loop, ending tune, tension and heartbeat
- **Dependencies:** M1.
- **Deliverables:** `Scripts/Audio`.
- **Acceptance:** every contract name produces a sound; respects master volume.
- **Testing:** EditMode test that each name yields a non-silent clip.
- **Status:** Not started

---

# Sync milestones

## J1 — Level assembly and puzzle progression (Claude Code)
- **Objective:** the whole chain is playable from note to gate.
- **Tasks:**
  - [ ] Build the four level scenes from environment prefabs, markers and Core interactables
  - [ ] Guard per level (cycle 20, 16, 12 s) with uniform; Hamza at the ending
  - [ ] Sounds wired to events
- **Dependencies:** C3, W1–W4.
- **Acceptance:** automated playthrough reaches victory.
- **Testing:** PlayMode end-to-end test.
- **Status:** Not started

## J2 — Atmosphere and visual polish (Codex)
- **Objective:** a coherent night campus.
- **Tasks:**
  - [ ] Lighting, materials, props and readable interaction cues
  - [ ] Screenshot review of every level
- **Dependencies:** J1.
- **Acceptance:** rooms readable, interactables findable, frame rate steady.
- **Testing:** all tests still pass; screenshot review.
- **Status:** Not started

## J3 — QA and Windows build (Claude Code, verified by Codex)
- **Objective:** shippable Windows build and final documentation.
- **Tasks:**
  - [ ] Full test run and fixes (each agent fixes its own files)
  - [ ] Windows standalone build
  - [ ] Automated playthrough inside the built game; persistence across two launches
  - [ ] Codex: independent play-through of the build and defect report
  - [ ] Final documents
- **Dependencies:** J2.
- **Acceptance:** built game completes the automated playthrough without errors.
- **Testing:** as above, plus a manual playthrough by the owner.
- **Status:** Not started
