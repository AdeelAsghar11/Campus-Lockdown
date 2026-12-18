# Roadmap

Each milestone ends with compile, tests, documentation update, commit and verified push.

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

## M2 — Character customization
- **Objective:** data-driven cosmetics, menu screen, persistence.
- **Tasks:**
  - [ ] Cosmetic definitions (hair, colours, eyewear, outfit, waistcoat, headwear, watch, beard)
  - [ ] Main menu, How to Play, Settings
  - [ ] Customization screen: preview, rotate, previous/next, save, reset, back
  - [ ] Saved appearance applied in every scene
- **Dependencies:** M1.
- **Acceptance:** at least two working options per category; choice survives a restart.
- **Testing:** EditMode catalog and save/load tests.
- **Status:** Not started

## M3 — Core gameplay systems
- **Objective:** inventory, pickups, inspection, doors, puzzle logic.
- **Tasks:**
  - [ ] Six-slot inventory and item data
  - [ ] Pickup, inspect, locked door
  - [ ] Keypad and USB sequence puzzles with penalty
  - [ ] Puzzle and inspect panels
- **Dependencies:** M1.
- **Acceptance:** seventh item refused; wrong answer costs 5 s; right answer unlocks.
- **Testing:** EditMode run-state tests.
- **Status:** Not started

## M4 — Level environments
- **Objective:** classroom, corridor, computer lab, ground and gate, linked in order.
- **Tasks:**
  - [ ] Modular props and materials
  - [ ] Night lighting and atmosphere
  - [ ] Scene builder and build settings
- **Dependencies:** M3.
- **Acceptance:** all four levels load and connect.
- **Testing:** EditMode scene wiring tests.
- **Status:** Not started

## M5 — Stealth and guard AI
- **Objective:** patrolling guard, detection, hiding, checkpoints.
- **Tasks:**
  - [ ] Waypoint patrol with level cycle times
  - [ ] Field of view and line of sight, alert meter, torch
  - [ ] Hiding spots
  - [ ] Caught → lose a chance → restart level
- **Dependencies:** M4.
- **Acceptance:** seen player fills the meter; hidden or occluded player does not.
- **Testing:** PlayMode detection tests.
- **Status:** Not started

## M6 — Complete puzzle progression
- **Objective:** the whole chain is playable from note to gate.
- **Tasks:**
  - [ ] Classroom note, bag, key
  - [ ] Corridor ID card, three clues, keypad
  - [ ] Lab USB drives, sequence, laptop
  - [ ] Ground gate key, gate, escape
- **Dependencies:** M3–M5.
- **Acceptance:** automated playthrough reaches victory.
- **Testing:** PlayMode end-to-end test.
- **Status:** Not started

## M7 — Game state and UI
- **Objective:** timer, chances, hints, pause, HUD, endings, restart.
- **Tasks:**
  - [ ] HUD, objective line, hint system
  - [ ] Pause menu, victory and game-over screens, restart
- **Dependencies:** M6.
- **Acceptance:** every win and lose path reachable and restartable.
- **Testing:** EditMode rules tests; PlayMode timeout, caught and restart tests.
- **Status:** Not started

## M8 — Visual and audio polish
- **Objective:** coherent night atmosphere and sound.
- **Tasks:**
  - [ ] Lighting, post-processing, materials
  - [ ] Synthesized effects, ambience, tension and ending music
  - [ ] Screenshot review and fixes
- **Dependencies:** M7.
- **Acceptance:** rooms readable, interactables findable, sounds respond to events.
- **Testing:** screenshot review; manual listening.
- **Status:** Not started

## M9 — Testing and final build
- **Objective:** Windows build and final documentation.
- **Tasks:**
  - [ ] Full test run
  - [ ] Windows standalone build
  - [ ] Automated playthrough inside the built game, persistence across two launches
  - [ ] Final documents
- **Dependencies:** M8.
- **Acceptance:** built game completes the automated playthrough without errors.
- **Testing:** as above, plus a manual playthrough by the owner.
- **Status:** Not started
