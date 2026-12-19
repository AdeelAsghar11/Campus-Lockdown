# Game Design Document (3D)

Third-person 3D mystery, puzzle and stealth escape. Single player, 10–15 minutes, rated for everyone
(no violence). Setting inspired by COMSATS University, Wah Campus, at night.

Levels 3 and 4, and everything under "Added in the second round", are planned (`ROADMAP.md` phases 7 to 9) and
not in the build yet.

## Story

It is the night before the final project submission. Majid, a final-year student, dozes off in a classroom and
wakes at 9:40 PM. The building is dark, the gate is locked, and his phone and the laptop with the only copy of the
project are gone. A torn note says: *"Your laptop is safe where code opens the way."*

The trail leads to the faculty block. In the drawer of Dr Jamal Hussain Shah's office is a second note:
*"Remember where you first saw her? Put the book she was reading back on her table."* In the library Majid finds
the book, sits the night out for a moment in an afternoon he remembers, and finds the lab key where she sat.
In the lab he recovers the laptop and finds his phone, with a message from Ismail: he is waiting outside the gate,
be quick. Majid gets out before the guard's final round at 10:00 PM.

**Twist:** his friend Ismail moved the laptop and phone to the lab to charge and left the clues as a prank, to teach
him to keep backups.

## Characters

| Character | Role |
|---|---|
| Majid | Player. Worried but resourceful; speaks short inner lines. Shalwar kameez and waistcoat by default |
| Night guard (chowkidar) | Patrols with a torch. Doing his job; never harms anyone |
| Her | Seen only in the library memory. Unnamed, with an invented face |
| Ismail | His friend: messages him, and waits at the gate in the ending |

Faculty name plates (names only; no faculty member appears, speaks or does anything): Dr Jamal Hussain Shah,
Dr Faisal Azam, Dr Saeed Ur Rehman, Ms. Maha Rasheed, Dr Huma Farooq, Mr Ikram Ul Haq, Mr Amjad Usman.

## Camera and controls

Third-person orbit camera with collision. Controls are listed in `README.md`.

## Levels and puzzles

| # | Place | New element | Chain | Guard cycle |
|---|---|---|---|---|
| 1 | Classroom | Move, inspect, collect | Read the note → search the right bag → classroom key → unlock the door | none |
| 2 | Corridor | Guard, hiding | ID card behind the notice board → swipe at the keypad → code from three clues | 20 s |
| 3 | Faculty offices | Security camera, chase | Office key from the key board → Dr Jamal's door → drawer code from the timetable → note and library key | 18 s |
| 4 | Library | Memory | Find her book on one of four shelves → put it on her table → the memory → lab key | 18 s, stops during the memory |
| 5 | Computer lab | Logical ordering | Three coloured USB drives → order shown on a monitor → cabinet → laptop → phone and Ismail's message | 16 s |
| 6 | Ground and gate | Faster guard | Gate key at the guard-room window → open the gate → walk out | 12 s |

**Corridor code:** the keypad label reads ROOM · DATE · LOCKER. Today: Room **4**, **17** December, locker **9**,
so **4179**. In the second round all three change every run.

**Lab sequence:** today **Blue → Red → Green**. In the second round it changes every run.

## Added in the second round

- **Codes change every run.** Corridor code, drawer code, the shelf with the book and the USB order are chosen at
  the start of a run and stay the same until it ends, including after being caught.
- **Notebook (J).** Every clue read is written down, since clues and locks are now in different places.
- **Memory photos.** Five optional photographs, one in each of levels 1 to 5. The ending counts them.
- **The memory.** Placing the book turns the light warm, the music soft and brings her to the table for a few
  seconds. The guard stands still until it is over.
- **Hearing.** The guard comes to look when he hears running nearby. Walking is silent.
- **Chase.** A guard who has had a good look follows; breaking sight for a few seconds shakes him off. He is
  slower than a running Majid.
- **Security camera.** Sweeps the faculty corridor and calls the guard to whoever it sees.

## Mechanics

- **Interact:** the closest object in front of the player shows a prompt.
- **Inventory:** six slots. Keys, cards, drives and the book must be selected before being used.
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

- **Win:** with the laptop (the phone is needed to leave the lab), open the main gate and walk out before 00:00.
- **Lose:** timer reaches 00:00, or caught three times.
- After either: restart or return to the menu.
