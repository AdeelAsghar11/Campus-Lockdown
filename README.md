# Campus Lockdown

A third-person 3D mystery, puzzle and stealth escape game set on a university campus at night.
Majid wakes up in a dark classroom, his laptop is gone, and the gate is locked.

## Technology

| | |
|---|---|
| Engine | Unity **6000.7.1f1** (Universal Render Pipeline) |
| Language | C# |
| Target | Windows PC (standalone) |
| Packages | Input System, uGUI, URP, Unity Test Framework |

## Setup

1. Install Git and [Git LFS](https://git-lfs.com), then `git clone` this repository.
2. Add the folder in Unity Hub and open it with Unity 6000.7.1f1.
3. Open `Assets/_Project/Scenes/MainMenu.unity` and press Play.

## Controls

| Input | Action |
|---|---|
| W A S D | Move |
| Mouse | Look |
| Shift | Run |
| E or left click | Interact |
| 1–6 or mouse wheel | Select an inventory item |
| F | Examine the selected item |
| H | Hint (costs 20 seconds) |
| Right click | Close a panel / deselect |
| Esc | Pause |

## Build

In the editor: **Campus Lockdown > Build Windows**. The player is written to `Builds/Windows/CampusLockdown.exe`
(not committed).

## Regenerating content

Scenes, prefabs, cosmetics, materials and meshes are produced by editor scripts:
**Campus Lockdown > Rebuild All**. Rebuilding overwrites manual edits to generated assets, so change the builder
in `Assets/_Project/Editor` or save your variant under a new name.

## Repository layout

```
Assets/_Project/
  Scripts/    runtime code (Core, Player, Character, Gameplay, Guard, UI, Audio)
  Editor/     content builders and the build command
  Tests/      EditMode and PlayMode tests
  Scenes/     MainMenu and the four levels        (generated)
  Art/        materials, meshes, textures          (generated)
  Resources/  settings, items and cosmetics data   (generated)
Packages/  ProjectSettings/
```

## Documentation

[AGENTS](AGENTS.md) · [PLAN](PLAN.md) · [ROADMAP](ROADMAP.md) · [GDD](GDD.md) · [ARCHITECTURE](ARCHITECTURE.md) ·
[PROGRESS](PROGRESS.md) · [TESTING](TESTING.md) · [CHANGELOG](CHANGELOG.md) · [ASSETS](ASSETS.md) ·
[CONTRIBUTING](CONTRIBUTING.md) · [BACKLOG](BACKLOG.md)

Coursework for CSC335 Game Design (Group 10).
