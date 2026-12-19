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
3. Open `Assets/_Project/Scenes/MainMenu.unity`, press Play and choose **Play Game**. Click to capture the mouse,
   Esc pauses.

## Controls

On the customization screen, drag the character to turn it.

| Input | Action |
|---|---|
| W A S D | Move |
| Mouse | Look |
| Shift | Run |
| E or left click | Interact |
| 1–6 or mouse wheel | Select an inventory item |
| F | Examine the selected item |
| H | Hint (costs 20 seconds) |
| J | Notebook: the clues read so far |
| Right click | Close a panel / deselect |
| Esc | Close a panel, or pause |
| Alt+Enter | Full screen or window (also under Settings) |

Six levels: classroom, corridor, faculty offices, library, computer lab and main gate. The codes, the drive order
and the shelf with her book are different in every run. Five old photographs are hidden in the levels; the ending
counts the ones found.

## Build

**Campus Lockdown > Build Windows** (or `pwsh Tools/agent.ps1 player core`) writes
`Builds/Windows/CampusLockdown.exe`. Builds are not committed; to hand the game over, copy the whole
`Builds/Windows` folder, except `CampusLockdown_BackUpThisFolder_ButDontShipItWithYourGame`.

### Installer

With [Inno Setup 6](https://jrsoftware.org/isinfo.php) installed, build the game first, then compile
`Tools/installer.iss` (open it and press **Compile**, or run `ISCC.exe Tools\installer.iss`). It writes
`Builds/Installer/CampusLockdown-Setup.exe`, a single file that installs for the current user without
administrator rights, with Start menu and desktop shortcuts and an uninstaller. It is not code-signed, so
Windows may warn about it the first time.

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
  Scenes/     menu, six levels and a test room     (generated)
  Art/        materials, meshes, textures          (generated)
  Resources/  settings, items and cosmetics data   (generated)
Packages/  ProjectSettings/
```

## Working with two agents

Claude Code (Core lane) and Codex (World lane) work at the same time in this folder. Rules are in
[AGENTS](AGENTS.md), phases in [ROADMAP](ROADMAP.md), shared interfaces in [ARCHITECTURE](ARCHITECTURE.md), live
status in [lanes](lanes). `Tools/agent.ps1` keeps them from using Unity or Git at the same moment.

## Documentation

[AGENTS](AGENTS.md) · [PLAN](PLAN.md) · [ROADMAP](ROADMAP.md) · [GDD](GDD.md) · [ARCHITECTURE](ARCHITECTURE.md) ·
[PROGRESS](PROGRESS.md) · [TESTING](TESTING.md) · [CHANGELOG](CHANGELOG.md) · [ASSETS](ASSETS.md) ·
[CONTRIBUTING](CONTRIBUTING.md) · [BACKLOG](BACKLOG.md)

Coursework for CSC335 Game Design (Group 10).
