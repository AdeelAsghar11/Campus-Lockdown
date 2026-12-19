# Architecture

## Scenes

`MainMenu` (menu and customization) → `Level1_Classroom` → `Level2_Corridor` → `Level3_Lab` → `Level4_Gate`.
Phase 8 adds `Level_Offices` and `Level_Library` between the corridor and the lab (the older
scene names stay). Victory and game over are overlays. A level scene holds geometry, lights, a player, a `LevelInfo` and its
interactables; no managers need wiring.

`Sandbox` is a test room for movement, camera and interaction; it is not part of the story. The scenes above
are all generated: `MenuScene`, and
`LevelBuilder`, which puts a World environment in an empty scene and adds the rest at its markers. Run
`build core` again after the environments or the guard prefab change.

## State

- `RunState` — plain C#: clock, six-slot inventory (item ids), selection and progress flags. No Unity dependency,
  so it is unit-tested directly. Also chances, hints and the level checkpoint.
- `Game` — created before the first scene, survives loads; ticks the clock, applies the wrong-answer penalty,
  handles `Caught()` (lose a chance, reload the level) and raises `Finished(won)`. A gameplay scene starts a run if none is running; the main menu stops it.
- `GameSettings` — `Resources/GameSettings.asset`, the tunable numbers.
- `LevelInfo` — one per level: title, arrival and ending lines, and ordered steps (flag, objective, hint). Its
  `Start` takes the checkpoint.

Flags are the only link between puzzles and doors. Interactables read them on `Start`, so restoring flags and
reloading a scene restores it.

## Gameplay components

`Interactable` (prompt + `Interact`; its own collider is the reach area) and its subclasses: `Inspectable`,
`Pickup`, `Door`, `Keypad`, `UsbCabinet`, `HidingSpot`. `ExitZone` is a trigger that loads `nextScene`, or wins
when that is empty. `GuardAI` (World) patrols waypoints; `GuardWatch` feeds its `Alert` to the HUD and its
`Caught` to `Game`. A new interaction type is one new subclass.

Items are `ItemDefinition` assets in `Resources/Items`; the asset name is the id.

## UI and audio

`UiKit` builds uGUI in code. `Hud` draws the clock, chances, hints, objective, alert meter (`Hud.Alert`, fed by
the guard), prompt and inventory bar; `GamePanels` draws the close-up, keypad, USB, pause and end panels;
`MainMenu` and `CustomizationScreen` draw the menus. `Sfx` (World) synthesizes all sounds; Core calls it where
things happen (`UiKit` buttons, interactables, `Game`, `Hud` for music and guard tension, footsteps in
`PlayerController`).

`Playthrough` walks the whole story for the tests; `Autotest` runs it in the built game when started with
`-autotest`.

## Character and customization

- One skeleton. Skinned renderers per slot: `Skin, Face, Hair, Beard, Top, Bottom, Jeans, Waistcoat, Shoes`.
- Attachment points: `Attach_Head`, `Attach_Face`, `Attach_Wrist`.
- `CosmeticDefinition` (ScriptableObject in `Resources/Cosmetics`): category, title, order (lowest is the
  default), slot meshes, or an accessory prefab and attach point, or a material and the colour to give it.
- `CharacterCustomizationManager` loads the catalog, saves the chosen asset names as JSON in PlayerPrefs, and
  applies a look to any `CharacterRig`. `PlayerController` applies the saved one; other characters stay default.
- Guard and Ismail are the same rig with different cosmetics, listed in a `Wardrobe` component.

**Add a cosmetic:** create an asset in `Resources/Cosmetics` (Create > Campus Lockdown > Cosmetic). No code
changes, and Rebuild All leaves it alone. A new *category* needs an enum entry and a row title in
`CustomizationScreen`.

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

New level: add a builder method and point the previous `ExitZone.nextScene` at it. New item: add an `ItemDefinition`.
New cosmetic: an asset. New puzzle: an `Interactable` that sets a flag.

## Contracts between lanes

The only surface the two lanes share. Only Core edits this section; World asks for changes in `lanes/world.md`.
Namespace `CampusLockdown`.

### Core provides (already on `main`)
- `PlayerController.Hidden`, `ProceduralAnimator.speed`, `ThirdPersonCamera.SolidMask` (line-of-sight mask),
  `ThirdPersonCamera.CharacterLayer` (layer 2, reserved for characters).
- `Prefabs/Character.prefab`, `Prefabs/Player.prefab`, `HidingSpot`.
- Editor helpers, read-only for World: `MeshBuilder`, `AssetStore.Save`, `ProjectBuilder.AddPlayer`.
  World saves its assets under `Art/World` and must not call `ProjectBuilder.SaveScene` (it edits build settings).

### World provides: environment prefabs
`Prefabs/Environments/{Classroom,Corridor,Lab,Ground}.prefab`, origin at the floor centre.
- Contain geometry, colliders (default layer), lights, post-processing volume and an atmosphere component that
  applies fog and ambient light when enabled.
- Contain no player, camera, UI, guard, interactable or pickup item. Core adds those in C4.
- Passages at least 1.0 m wide (player: 1.75 m tall, 0.28 m radius, reach 1.6 m).
- A child named `Markers` holds empty transforms: position = where the thing is, +Z = the way it faces into the room.
- Parts that open are separate children pivoted at the hinge: `Door`, `LabDoor`, `CabinetDoor`, `ExitDoor`, `Gate`.

| Prefab | Approx. size | Markers |
|---|---|---|
| Classroom | 10 x 8 m | `Spawn, Note, Bag_1, Bag_2, Bag_3, Door` |
| Corridor | 24 x 5 m | `Spawn, NoticeBoard, RoomPlate, Poster, Locker, Keypad, LabDoor, Hide_1, Hide_2, Patrol_1..n` |
| Lab | 12 x 10 m | `Spawn, Monitor, Usb_Red, Usb_Green, Usb_Blue, Cabinet, ExitDoor, Hide_1, Hide_2, Patrol_1..n` |
| Ground | 40 x 35 m | `Spawn, GateKey, Gate, Exit, Hamza` (where Ismail stands)`, Hide_1, Hide_2, Patrol_1..n` |

The props at markers (bags, notice board, keypad body, monitor, cabinet, guard-room window) and the clue text are
part of the environment; the text values are in `GDD.md`. `Hide_n` is where the crouching player stands, screened
from the patrol.

### World provides: guard
`Prefabs/Guard/Guard.prefab`, nesting `Prefabs/Character.prefab` (no overrides inside the nested prefab).

```csharp
public class GuardAI : MonoBehaviour
{
    public Transform[] waypoints;      // patrol loop
    public float cycleSeconds = 20f;   // one full loop
    public PlayerController player;
    public float Alert { get; }        // 0..1: +0.25/s while the player is seen, -0.10/s otherwise
    public event System.Action Caught; // raised once when Alert reaches 1
    public void ResetPatrol();         // first waypoint, Alert 0
}
```

Core reads `Alert` for the HUD, handles `Caught` and dresses the guard.

### World provides: audio

```csharp
public static class Sfx
{
    public static void Play(string name);    // click pickup unlock beep wrong footstep caught victory gameover
    public static void Music(string name);   // ambient ending none
    public static float Tension { set; }     // 0..1: suspense layer and heartbeat
}
```

## Contracts for phases 7 and 8

Agreed before either side builds. Same rules as above; names are exact.

### Core provides
- `PlayerController.Running` (on `main`): true while the player actually moves at running speed. For hearing.

### World provides: two environment prefabs
`Prefabs/Environments/{Offices,Library}.prefab`, built like the other four (origin, colliders, lights, atmosphere,
`Markers`, no gameplay objects). Marker +Z points towards the side the player approaches from. A doorway marker is
the centre of the opening at floor level; its moving part has the same name, is a root child pivoted at the hinge
and opens with +90 degrees local yaw to at least 1.2 m.

**Offices** (about 24 x 9 m): a faculty corridor of office doors with these name plates, spelled exactly: Dr Jamal
Hussain Shah, Dr Faisal Azam, Dr Saeed Ur Rehman, Ms. Maha Rasheed, Dr Huma Farooq, Mr Ikram Ul Haq, Mr Amjad
Usman. Only Dr Jamal's office can be entered (about 5 x 4 m, with a desk, a drawer and shelves); no people, photos
or personal details of any of them.

| Marker | What is there |
|---|---|
| `Spawn` | Entrance from the corridor, out of the guard's line |
| `OfficeKey` | Key board on the corridor wall, well away from Dr Jamal's door, in view of the patrol |
| `Timetable` | Timetable pinned on the corridor wall, with a `TextMesh` child of the prefab named `Course Code` showing `CSC 000` |
| `OfficeDoor` | Dr Jamal's doorway. Moving part `OfficeDoor` |
| `Drawer` | Front of the desk drawer. Moving part `Drawer`; Core slides it 0.35 m along the marker's +Z |
| `LibraryDoor` | Doorway at the far end. Moving part `LibraryDoor` |
| `Photo` | A shelf or table at reach height, for a small photograph |
| `Camera_1` | On a wall 2.4 m up, +Z the middle of what the camera watches: the stretch before Dr Jamal's door |
| `Hide_1`, `Hide_2`, `Patrol_1..n` | As in the other places; at least four patrol points |

**Library** (about 16 x 12 m): bookshelves, reading tables, a counter, and one table by a window that is clearly
hers.

| Marker | What is there |
|---|---|
| `Spawn` | Entrance from the offices |
| `Shelf_1` … `Shelf_4` | Front of four different bookshelves, reach height, spread around the room |
| `MemoryTable` | Top of her table, at the near edge, where a book is put down |
| `MemoryGirl` | Floor under her chair's seat (seat 0.46 m high), +Z the way she faces, across the table. 0.6 m free around |
| `LabDoor` | Doorway to the lab. Moving part `LabDoor` |
| `Photo`, `Hide_1`, `Hide_2`, `Patrol_1..n` | As above |

### World provides: text that Core rewrites
Codes change every run, so Core rewrites these `TextMesh` objects at runtime. Keep their names and keep one of
each (three for `Sequence Color`, left to right): Corridor `Room Number` (ends with the room digit), `Poster Date`
(day, newline, month), `Locker 7` … `Locker 10` each with a child `Number`; Lab `Sequence Color` x3; Offices
`Course Code`.

The corridor's `LabDoor` now leads to the faculty block: change its signs to say so (`FACULTY  |  ROOM 4`, the
direction plate, the notice). Marker and part names stay `LabDoor`.

### World provides: a smarter guard and a camera

```csharp
public class GuardAI : MonoBehaviour   // existing members unchanged, plus:
{
    public float chaseSpeed = 3.6f;    // below the player's run speed (4.6)
    public float hearingRange = 7f;    // hears player.Running within this
    public bool Chasing { get; }
    public void Investigate(Vector3 point);   // walk there, look about, rejoin the patrol
}

public class SecurityCamera : MonoBehaviour
{
    public PlayerController player;
    public GuardAI guard;              // sent to investigate whoever the camera sees
    public event System.Action Spotted;
}
```

Guard: once `Alert` reaches 0.4 he follows the player; after 3 s without sight he investigates the last place and
resumes. `Caught` is still raised once, when `Alert` reaches 1 or he is within 0.9 m while chasing. He never passes
through solid colliders. `ResetPatrol` also ends a chase. `Prefabs/Guard/SecurityCamera.prefab` sweeps slowly,
shows where it is looking, and does nothing while its `guard` is disabled.

### World provides: audio

`Sfx.Music("memory")`: a soft, warm loop. `Sfx.Play("camera")`: the camera noticing someone.

