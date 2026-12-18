# Architecture

## Scenes

`MainMenu` (menu and customization) → `Level1_Classroom` → `Level2_Corridor` → `Level3_Lab` → `Level4_Gate`.
Victory and game over are overlays. A level scene holds geometry, lights, a player, a `LevelInfo` and its
interactables; no managers need wiring.

`Sandbox` is a test room for movement, camera and interaction; it is not part of the story. The scenes above
are built in milestones M2 and M4.

## State

- `RunState` — plain C#: time, chances, hints, inventory, flags, checkpoint snapshot. No Unity dependency, so it
  is unit-tested directly.
- `Game` — created before the first scene, survives loads; ticks the timer, loads levels, handles caught, win and lose.
- `LevelInfo` — per scene: title and ordered steps (flag, objective, hint).

Flags (strings such as `read_note`, `lab_unlocked`) are the only link between puzzles, hints and doors.

## Gameplay components

`Interactable` (prompt + `Interact`) and its subclasses: `Inspectable`, `Pickup`, `Door`, `Keypad`,
`UsbCabinet`, `HidingSpot`. `ExitZone` is a trigger. `GuardAI` patrols waypoints and reports to `Game`.
A new interaction type is one new subclass.

## UI and audio

`UI` helpers build uGUI in code. `Hud` draws gameplay UI and panels; `MainMenu` and `CustomizationScreen` draw the
menus. `Sfx` synthesizes all sounds at runtime.

## Character and customization

- One skeleton. Skinned renderers per slot: `Skin, Face, Hair, Beard, Top, Bottom, Jeans, Waistcoat, Shoes`.
- Attachment points: `Attach_Head`, `Attach_Face`, `Attach_Wrist`.
- `CosmeticDefinition` (ScriptableObject in `Resources/Cosmetics`): category, order, default flag, slot meshes,
  accessory prefab and attach point, tint colour and tinted slots.
- `CharacterCustomizationManager` loads the catalog, saves the choice as JSON in PlayerPrefs, applies it to any
  `CharacterRig`.
- Guard and Hamza are the same rig with different cosmetics.

**Add a cosmetic:** create a `CosmeticDefinition` asset in `Resources/Cosmetics` (Create > Campus Lockdown >
Cosmetic). A new category name adds a new row to the menu. No code changes.

**Replace the character model:** import a humanoid model, add `CharacterRig`, give it renderers named after the
slots and the three attachment points, and point the player prefab at it. Animation is procedural
(`ProceduralAnimator`, bone names); for a model with its own clips, swap that component for an
`AnimatorController`.

## Data persistence

PlayerPrefs: `appearance` (JSON), `volume`, `sensitivity`, `invertY`. A run is not saved between sessions.

## Folders

`Assets/_Project/{Scripts, Editor, Tests, Scenes, Art, Prefabs, Resources}`. Assemblies: `CampusLockdown`,
`CampusLockdown.Editor`, `CampusLockdown.Tests.EditMode`, `CampusLockdown.Tests.PlayMode`.

## Extensibility

New level: add a builder method and append the scene name to `Game.Levels`. New item: add an `ItemDefinition`.
New cosmetic: an asset. New puzzle: an `Interactable` that sets a flag.
