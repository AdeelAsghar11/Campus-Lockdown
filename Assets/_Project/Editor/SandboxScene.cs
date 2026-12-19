using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace CampusLockdown.EditorTools
{
    /// <summary>A plain test room for movement and every kind of interaction. Not part of the story.</summary>
    public static class SandboxScene
    {
        public static void Build(GameObject playerPrefab, GameObject visitorPrefab)
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var floor = AssetStore.Material("SandboxFloor", AssetStore.Hex("3C4250"));
            var wall = AssetStore.Material("SandboxWall", AssetStore.Hex("7D8294"));
            var accent = AssetStore.Material("SandboxAccent", AssetStore.Hex("C7651D"));

            GameObject Box(string name, Vector3 centre, Vector3 size, Material material)
            {
                var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
                box.name = name;
                box.transform.position = centre;
                box.transform.localScale = size;
                box.GetComponent<Renderer>().sharedMaterial = material;
                return box;
            }

            Box("Floor", new Vector3(0, -0.1f, 0), new Vector3(12, 0.2f, 12), floor);
            Box("WallNorth", new Vector3(0, 1.6f, 6), new Vector3(12, 3.2f, 0.3f), wall);
            Box("WallSouth", new Vector3(0, 1.6f, -6), new Vector3(12, 3.2f, 0.3f), wall);
            Box("WallEast", new Vector3(6, 1.6f, 0), new Vector3(0.3f, 3.2f, 12), wall);
            Box("WallWest", new Vector3(-6, 1.6f, 0), new Vector3(0.3f, 3.2f, 12), wall);
            var crate = Box("Crate", new Vector3(2.5f, 0.4f, 1f), Vector3.one * 0.8f, accent).AddComponent<Inspectable>();
            crate.line = "Just a crate. My laptop is definitely not in here.";

            Puzzles(Box, wall, accent);
            Box("Alarm", new Vector3(-2.5f, 0.5f, -3.8f), new Vector3(0.2f, 1f, 0.2f),
                AssetStore.Material("SandboxRed", AssetStore.Hex("C0392B"), 0.5f)).AddComponent<TestAlarm>();
            Steps();

            // the memory: her table behind the start, without the book it needs in the story
            var table = Box("HerTable", new Vector3(2f, 0.74f, -4.3f), new Vector3(1.2f, 0.06f, 0.7f), accent);
            Box("HerSeat", new Vector3(2f, 0.43f, -5f), new Vector3(0.45f, 0.06f, 0.45f), wall);
            var visitor = (GameObject)PrefabUtility.InstantiatePrefab(visitorPrefab);
            visitor.transform.position = new Vector3(2f, 0f, -5f);
            table.AddComponent<Memory>().visitor = visitor;

            var sun = new GameObject("Moonlight").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = AssetStore.Hex("C9D4FF");
            sun.intensity = 1.1f;
            sun.shadows = LightShadows.Soft;
            sun.transform.rotation = Quaternion.Euler(48, -30, 0);
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = AssetStore.Hex("565C70");

            ProjectBuilder.AddPlayer(playerPrefab, new Vector3(0, 0.02f, -2f), 0f);
            ProjectBuilder.SaveScene("Sandbox");
        }

        // Every interactable once: a key door on the right, a card, keypad, drives and cabinet on the left.
        // The strip straight ahead of the start stays clear.
        static void Puzzles(System.Func<string, Vector3, Vector3, Material, GameObject> box, Material wall, Material accent)
        {
            ItemDefinition Item(string id) =>
                AssetDatabase.LoadAssetAtPath<ItemDefinition>($"{AssetStore.Root}/Resources/Items/{id}.asset");
            var paper = AssetStore.Material("SandboxPaper", AssetStore.Hex("E8E2C8"));
            var dark = AssetStore.Material("SandboxDark", AssetStore.Hex("20242E"), 0.4f);

            T Add<T>(GameObject go) where T : Component => go.AddComponent<T>();
            Pickup Loose(string id, Vector3 at, Vector3 size, Material material)
            {
                var go = box(id, at, size, material);
                var pickup = Add<Pickup>(go);
                pickup.item = Item(id);
                pickup.visual = go;
                return pickup;
            }
            // A doorway in a wall across z = 3: hinge on the left, reach area around the opening.
            Door Doorway(string name, float left, float from, float to)
            {
                float right = left + 1.2f;
                box(name + "WallLeft", new Vector3((from + left) / 2f, 1.6f, 3f), new Vector3(left - from, 3.2f, 0.2f), wall);
                box(name + "WallRight", new Vector3((right + to) / 2f, 1.6f, 3f), new Vector3(to - right, 3.2f, 0.2f), wall);
                var root = new GameObject(name);
                root.transform.position = new Vector3(left + 0.6f, 0f, 3f);
                var reach = Add<BoxCollider>(root);
                reach.isTrigger = true;
                reach.center = new Vector3(0f, 1.1f, 0f);
                reach.size = new Vector3(1.2f, 2.2f, 0.3f);
                var hinge = new GameObject("Hinge").transform;
                hinge.SetParent(root.transform);
                hinge.position = new Vector3(left, 0f, 3f);
                box("Leaf", new Vector3(left + 0.6f, 1.2f, 3f), new Vector3(1.18f, 2.4f, 0.08f), accent).transform.SetParent(hinge);
                var door = Add<Door>(root);
                door.leaf = hinge;
                door.openFlag = name;
                return door;
            }

            // Right: note and key, then the locked room with the exit.
            Loose("TornNote", new Vector3(3.6f, 0.02f, -2.5f), new Vector3(0.3f, 0.02f, 0.22f), paper);
            var bag = box("Bag", new Vector3(4.5f, 0.2f, -0.8f), new Vector3(0.5f, 0.4f, 0.3f), dark);
            var search = Add<Pickup>(bag);
            search.item = Item("ClassroomKey");
            search.label = "Search the bag";
            box("KeyRoomSide", new Vector3(2f, 1.6f, 4.5f), new Vector3(0.2f, 3.2f, 3f), wall);
            Doorway("KeyDoor", 3.4f, 2f, 5.85f).key = Item("ClassroomKey");
            var exit = new GameObject("Exit");
            exit.transform.position = new Vector3(4.2f, 1f, 5.3f);
            var area = Add<BoxCollider>(exit);
            area.isTrigger = true;
            area.size = new Vector3(2f, 2f, 0.8f);
            Add<ExitZone>(exit).required = Item("Laptop");

            // Left: card and keypad, then the lab corner.
            Loose("IdCard", new Vector3(-4.6f, 0.02f, -1.5f), new Vector3(0.18f, 0.02f, 0.12f), paper);
            var lab = Doorway("LabDoor", -4.4f, -5.85f, -2f);
            lab.requiresFlag = "lab_unlocked";
            lab.lockedLine = "Locked. The keypad beside it controls this door.";
            box("LabSide", new Vector3(-2f, 1.6f, 4.5f), new Vector3(0.2f, 3.2f, 3f), wall);
            var pad = Add<Keypad>(box("Keypad", new Vector3(-2.7f, 1.3f, 2.86f), new Vector3(0.25f, 0.35f, 0.08f), dark));
            pad.code = "4179";
            pad.card = Item("IdCard");
            pad.unlockFlag = "lab_unlocked";

            Loose("UsbRed", new Vector3(-5.2f, 0.04f, 4f), new Vector3(0.16f, 0.06f, 0.08f),
                AssetStore.Material("SandboxRed", AssetStore.Hex("C0392B"), 0.5f));
            Loose("UsbGreen", new Vector3(-5.2f, 0.04f, 5.2f), new Vector3(0.16f, 0.06f, 0.08f),
                AssetStore.Material("SandboxGreen", AssetStore.Hex("27AE60"), 0.5f));
            Loose("UsbBlue", new Vector3(-4f, 0.04f, 5.4f), new Vector3(0.16f, 0.06f, 0.08f),
                AssetStore.Material("SandboxBlue", AssetStore.Hex("2E86DE"), 0.5f));
            var monitor = Add<Inspectable>(box("Monitor", new Vector3(-3f, 1.2f, 5.7f), new Vector3(0.7f, 0.45f, 0.08f), dark));
            monitor.label = "Read the monitor";
            monitor.details = "PLUG-IN ORDER\n\nBlue  >  Red  >  Green";

            var cabinet = box("Cabinet", new Vector3(-2.4f, 0.6f, 4.2f), new Vector3(0.5f, 1.2f, 0.9f), dark);
            var front = new GameObject("CabinetHinge").transform;
            front.position = new Vector3(-2.68f, 0f, 3.75f);
            box("CabinetDoor", new Vector3(-2.68f, 0.6f, 4.2f), new Vector3(0.05f, 1.15f, 0.88f), accent).transform.SetParent(front);
            var usb = Add<UsbCabinet>(cabinet);
            usb.order = new[] { Item("UsbBlue"), Item("UsbRed"), Item("UsbGreen") };
            usb.leaf = front;
            usb.openAngle = -110f;   // outwards
            var laptop = new GameObject("LaptopSearch");
            laptop.transform.position = new Vector3(-2.75f, 0f, 4.2f);
            var take = Add<Pickup>(laptop);
            take.item = Item("Laptop");
            take.requiresFlag = "cabinet_open";
        }

        static void Steps()
        {
            LevelInfo.Step Step(string flag, string objective, string hint) =>
                new() { flag = flag, objective = objective, hint = hint };
            var info = new GameObject("Level").AddComponent<LevelInfo>();
            info.title = "Test room";
            info.steps = new[]
            {
                Step("took:TornNote", "Look around for a clue.", "Something pale is lying on the floor to the right."),
                Step("took:ClassroomKey", "Find the key to the locked room.", "Search the bag on the right."),
                Step("KeyDoor", "Open the door on the right.", "Select the key, then use the door."),
                Step("took:IdCard", "Find an ID card.", "It is on the floor to the left."),
                Step("lab_unlocked", "Unlock the keypad.", "Hold the ID card at the keypad. The code is 4179."),
                Step("LabDoor", "Open the lab door.", "The keypad has released it."),
                Step("took:UsbRed", "Find the three USB drives.", "The red one is by the far wall of the lab."),
                Step("took:UsbGreen", "Find the three USB drives.", "The green one is in the back corner."),
                Step("took:UsbBlue", "Find the three USB drives.", "The blue one is near the monitor."),
                Step("cabinet_open", "Open the cabinet.", "The monitor shows the order to plug them in."),
                Step("took:Laptop", "Take the laptop.", "Look inside the open cabinet."),
                Step("", "Leave through the door on the right.", "Go back to the room you unlocked with the key."),
            };
        }
    }
}
