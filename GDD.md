# Game Design Document (3D)

Third-person 3D mystery, puzzle and stealth escape. Single player, 10–15 minutes, rated for everyone
(no violence). Setting inspired by COMSATS University, Wah Campus, at night.

## Story

It is the night before the final project submission. Majid, a final-year student, dozes off in a classroom and
wakes at 9:40 PM. The building is dark, the gate is locked and the laptop with the only copy of the project is
gone. A torn note says: *"Your laptop is safe where code opens the way."* He has to follow the clues, dodge the
night guard, recover the laptop and get out before the guard's final round at 10:00 PM.

**Twist:** his friend Hamza moved the laptop to the lab to charge it and left the clues as a prank, to teach him
to keep backups.

## Characters

| Character | Role |
|---|---|
| Majid | Player. Worried but resourceful; speaks short inner lines. Shalwar kameez and waistcoat by default |
| Night guard (chowkidar) | Patrols with a torch. Doing his job; never harms anyone |
| Hamza | Appears at the gate in the ending |

## Camera and controls

Third-person orbit camera with collision. Controls are listed in `README.md`.

## Levels and puzzles

| # | Place | New element | Chain | Guard cycle |
|---|---|---|---|---|
| 1 | Classroom | Move, inspect, collect | Read the note → search the right bag → classroom key → unlock the door | none |
| 2 | Corridor | Guard, hiding | ID card behind the notice board → swipe at the keypad → code from three clues | 20 s |
| 3 | Computer lab | Logical ordering | Three coloured USB drives → order shown on a monitor → cabinet → laptop | 16 s |
| 4 | Ground and gate | Faster guard | Gate key at the guard-room window → open the gate → walk out | 12 s |

**Corridor code:** the keypad label reads ROOM · DATE · LOCKER. Lab door plate: Room **4**. Submission poster:
**17** December. Marked locker: **9**. Code **4179**.

**Lab sequence:** **Blue → Red → Green**.

## Mechanics

- **Interact:** the closest object in front of the player shows a prompt.
- **Inventory:** six slots. Keys, cards and drives must be selected before being used.
- **Alert meter:** +25 %/s while the guard can see you, −10 %/s otherwise. Full means caught.
- **Hiding:** at a hiding spot the player crouches and cannot be seen.
- **Hints:** three per run, 20 s each, pointing at the next unsolved step.
- **Wrong answer:** −5 s.
- **Checkpoints:** each level. Being caught restores the inventory and progress from level entry; the clock keeps running.

## Customization

Hairstyle, hair colour, beard, eyewear, outfit, clothing colour, waistcoat style, waistcoat colour, headwear,
watch. Cosmetic only; no effect on stealth.

## Difficulty

15:00 timer, 3 chances. One new idea per level. All numbers live in `GameSettings`.

## Win and lose

- **Win:** with the laptop, open the main gate and walk out before 00:00.
- **Lose:** timer reaches 00:00, or caught three times.
- After either: restart or return to the menu.
