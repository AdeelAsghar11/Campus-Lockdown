# Testing

## How to run
Window > General > Test Runner: run EditMode and PlayMode.

## Coverage plan

| Area | Method |
|---|---|
| Rules: timer, chances, hints, penalty, inventory, checkpoint | EditMode |
| Cosmetic catalog, save/load, humanoid avatar | EditMode |
| Scene wiring and progression order | EditMode |
| Movement, collision, interaction, detection, hiding, full playthrough | PlayMode |
| Built game: playthrough and persistence across launches | `-autotest` run of the exe |
| Feel: keyboard/mouse, camera, difficulty, audio | Manual |

## Results

| Date | Milestone | EditMode | PlayMode | Notes |
|---|---|---|---|---|
| 2026-12-19 | M1 | 3/3 pass | 5/5 pass | Screenshots of character and in-game camera reviewed |

Covered: valid Humanoid avatar, skinned default outfit, attachment points; walk vs run, walls stop player and
camera, interaction range and prompt, idle arm pose, W key drives movement with swinging legs.

Not yet verified: mouse look and feel with a real mouse (needs a manual play session).

## Known defects
- Minor clipping where the waistcoat meets the sleeves at the shoulders.
