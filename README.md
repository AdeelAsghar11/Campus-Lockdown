# Campus Lockdown

A third-person 3D mystery, puzzle and stealth game set on a university campus at night. Windows, Unity.

![Main menu, with the campus at night behind it](docs/images/menu.png)

**Status: complete.** All milestones are done. The automated tests pass, and the game has been tested by hand.

## The story

It is the night before the final project submission. Majid, a final-year student, dozes off in a classroom and
wakes at 9:40 PM. The building is dark, the gate is locked, and his phone and laptop, with the only copy of his
project, are gone. A torn note says: *"Your laptop is safe where code opens the way."*

## Features

- **Six levels:** classroom, corridor, faculty offices, library, computer lab and main gate.
- **Puzzles:** keys, codes, a drive order and a book to find. Codes and hiding places change every run.
- **Stealth:** a night guard who sees you, hears you running and gives chase, a security camera, and hiding spots.
- **Pressure:** a 15-minute clock, three chances and three hints.
- **A memory:** a flashback in the library, with its own love theme.
- **Extras:** a notebook that keeps your clues, five hidden photographs, and character customization.
- **Made by code:** the levels, characters, textures, sounds and music are generated; no art or audio is downloaded.

## Screenshots

| Classroom | Corridor |
|---|---|
| ![Majid wakes in the dark classroom](docs/images/classroom.png) | ![The night guard walking the corridor](docs/images/corridor.png) |

![The path to the main gate, between the campus buildings](docs/images/gate.png)

## Controls

| Input | Action |
|---|---|
| W A S D | Move |
| Mouse | Look |
| Shift | Run (the guard can hear you) |
| E or left click | Interact |
| 1–6 or mouse wheel | Select an inventory item |
| F | Examine the selected item |
| J | Notebook: the clues read so far |
| H | Hint (costs 20 seconds) |
| Right click | Close a panel / deselect |
| Esc | Close a panel, or pause |
| Alt+Enter | Full screen or window (also under Settings) |

On the customization screen, drag the character to turn it.

## Run from source

You need [Unity **6000.7.1f1**](https://unity.com/releases/editor/archive) and [Git LFS](https://git-lfs.com).

```bash
git lfs install
git clone https://github.com/AdeelAsghar11/Campus-Lockdown-2026-12-18_21-04-49.git
```

Add the folder in Unity Hub, open `Assets/_Project/Scenes/MainMenu.unity`, press Play and choose **Play Game**.
Click to capture the mouse.

### Build the game

**Campus Lockdown > Build Windows** (or `pwsh Tools/agent.ps1 player core`) writes
`Builds/Windows/CampusLockdown.exe`. To hand the game over, copy the whole `Builds/Windows` folder, except
`CampusLockdown_BackUpThisFolder_ButDontShipItWithYourGame`.

### Build the installer

With [Inno Setup 6](https://jrsoftware.org/isinfo.php), build the game first, then compile `Tools/installer.iss`.
It writes `Builds/Installer/CampusLockdown-Setup.exe`, which installs for the current user without administrator
rights and can be uninstalled. It is not code-signed, so Windows may warn about it the first time.

### Regenerate content

Scenes, prefabs, cosmetics, materials and meshes are produced by editor scripts: **Campus Lockdown > Rebuild All**.
Rebuilding overwrites manual edits to generated assets, so change the builder in `Assets/_Project/Editor` or save
your variant under a new name.

## Project layout

```
Assets/_Project/
  Scripts/    runtime code (Core, Player, Character, Gameplay, Guard, World, UI, Audio)
  Editor/     content builders and the build command
  Tests/      EditMode and PlayMode tests
  Scenes/     menu, six levels and a test room     (generated)
  Art/        materials, meshes, textures          (generated)
  Resources/  settings, items and cosmetics data   (generated)
docs/         design, architecture, roadmap, testing and progress
Tools/        test, build and commit helper; installer script
```

## Documentation

| | |
|---|---|
| Design | [Game design](docs/GDD.md) · [Plan](docs/PLAN.md) · [Backlog](docs/BACKLOG.md) |
| Engineering | [Architecture](docs/ARCHITECTURE.md) · [Testing](docs/TESTING.md) · [Contributing](docs/CONTRIBUTING.md) · [Assets](docs/ASSETS.md) |
| Status | [Roadmap](docs/ROADMAP.md) · [Progress](docs/PROGRESS.md) · [Changelog](docs/CHANGELOG.md) |

The game was built with two coding agents working in parallel; their rules are in [AGENTS.md](AGENTS.md).

## Credits

Coursework for CSC335 Game Design (Group 10), COMSATS University Islamabad, Wah Campus.
