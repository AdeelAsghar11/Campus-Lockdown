using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace CampusLockdown.EditorTools
{
    /// <summary>
    /// The six story levels: a World environment plus everything that makes it a level, placed at its markers.
    /// Rebuild after the environments change.
    /// </summary>
    public static class LevelBuilder
    {
        public static readonly string[] Scenes =
            { "Level1_Classroom", "Level2_Corridor", "Level_Offices", "Level_Library", "Level3_Lab", "Level4_Gate" };

        static GameObject player, visitor;
        static Transform environment;

        public static void Build(GameObject playerPrefab, GameObject visitorPrefab)
        {
            player = playerPrefab;
            visitor = visitorPrefab;
            Classroom();
            Corridor();
            Offices();
            Library();
            Lab();
            Gate();
        }

        static void Classroom()
        {
            Open("Classroom", out var spawned);
            Info("Level 1: The classroom",
                "9:40 PM. Did I fall asleep? The building is dark... and where are my laptop and my phone?",
                Step("took:TornNote", "Find out what happened to your laptop.", "Something is lying on the teacher's desk."),
                Step("took:ClassroomKey", "Find the key to the classroom door.", "My own bag. It's the blue one."),
                Step("ClassroomDoor", "Unlock the door and get out.", "Select the key with its number, then use the door."),
                Step("", "Step out into the corridor.", "Walk through the open door."));

            var note = Prop("TornNote", Marker("Note").position, new Vector3(0.26f, 0.012f, 0.18f), Paint("Paper", "F4ECD0"));
            var torn = Take(note, "TornNote", note);
            torn.takenLine = "\"Your laptop is safe where code opens the way.\" Who took it?";
            torn.note = "Torn note: \"Your laptop is safe where code opens the way.\"";

            Look("LunchBag", "Bag_1", "Search the bag", "A lunch box and a charger. No key.");
            Take(Empty("MyBag", Marker("Bag_2").position), "ClassroomKey").label = "Search the bag";
            Look("BookBag", "Bag_3", "Search the bag", "Only someone's notebooks.");
            Photo("Photo_Classroom", new Vector3(-2.45f, 0.82f, -1.5f), 20f,
                "Orientation day. I could not even find my own classroom.");

            var door = Doorway("ClassroomDoor", "Door", new Vector3(5f, 0f, 1.42f), 90f, 1.2f);
            door.key = Item("ClassroomKey");
            door.lockedLine = "Locked. The key has to be somewhere in here.";
            Exit(new Vector3(5.15f, 1f, 1.42f), new Vector3(0.3f, 2f, 1.2f), Scenes[1]);
            Save(Scenes[0]);
        }

        static void Corridor()
        {
            Open("Corridor", out var spawned);
            Info("Level 2: The corridor",
                "A torch. The night guard is doing his rounds. I should stay out of his sight.",
                Step("took:IdCard", "Find a way into the faculty block.",
                    "The keypad wants a staff ID card. Look behind the notice board."),
                Step("lab_unlocked", "Unlock the keypad by the faculty door.",
                    "Hold the card at the keypad. ROOM, DATE, LOCKER: the door plate, the poster, the marked locker."),
                Step("LabDoor", "Open the faculty door.", "The keypad has released it."),
                Step("", "Go into the faculty block.", "Walk through the open door."));

            Take(Empty("NoticeBoard", Marker("NoticeBoard").position), "IdCard").label = "Look behind the notice board";
            var codes = new GameObject("Codes").AddComponent<RunCodes>();
            codes.poster = Look("Poster", "Poster", "Read the poster", "");   // the lines are this run's
            codes.locker = Look("Locker", "Locker", "Look at the locker", "");

            var pad = Empty("Keypad", Marker("Keypad").position).AddComponent<Keypad>();
            codes.keypad = pad;
            pad.card = Item("IdCard");
            pad.unlockFlag = "lab_unlocked";

            var door = Doorway("LabDoor", "LabDoor", new Vector3(8.4f, 0f, -2.5f), 0f, 1.2f);
            door.requiresFlag = "lab_unlocked";
            codes.door = door;
            Photo("Photo_Corridor", new Vector3(-7.6f, 1.35f, 2.385f), 0f,
                "Sports gala. Ismail still says that he won.", pinned: true);
            Exit(new Vector3(8.4f, 1f, -2.65f), new Vector3(1.2f, 2f, 0.3f), Scenes[2]);

            Hiding();
            Guard(20f, 5, spawned);
            Save(Scenes[1]);
        }

        static void Offices()
        {
            Open("Offices", out var spawned);
            Info("Level 3: The faculty offices",
                "The faculty offices. Ismail would hide a clue where I'd be afraid to look: Dr Jamal's office.",
                Step("took:OfficeKey", "Find a way into Dr Jamal Hussain Shah's office.",
                    "The office keys hang on the key board in the corridor. Watch the camera."),
                Step("OfficeDoor", "Open Dr Jamal's office.", "Select the office key, then use the door."),
                Step("drawer_open", "Open the desk drawer.", "It wants a course code. Read the timetable in the corridor."),
                Step("took:LibraryKey", "Look in the drawer.", "The drawer of the desk is open."),
                Step("LibraryDoor", "Unlock the library.", "The door at the far end of the corridor."),
                Step("", "Go into the library.", "Walk through the open door."));
            var codes = new GameObject("Codes").AddComponent<RunCodes>();

            var hanging = Prop("OfficeKey", Marker("OfficeKey").position + Vector3.down * 0.05f,
                new Vector3(0.05f, 0.15f, 0.02f), Paint("Brass", "C9A227"));
            var officeKey = Take(hanging, "OfficeKey", hanging);
            officeKey.takenLine = "The office key. I'll put it back. Probably.";

            codes.timetable = Look("Timetable", "Timetable", "Read the timetable", "");

            var office = DoorAt("OfficeDoor", "OfficeDoor", "OfficeDoor", 1.52f);
            office.key = Item("OfficeKey");
            office.lockedLine = "Dr Jamal Hussain Shah. Locked, of course.";

            var lockPad = Empty("Drawer", Marker("Drawer").position).AddComponent<Keypad>();
            lockPad.label = "Open the drawer";
            lockPad.title = "DRAWER: COURSE CODE";
            lockPad.unlockFlag = "drawer_open";
            lockPad.note = "The desk drawer wants a course code.";
            lockPad.drawer = Part("Drawer");
            lockPad.slide = Marker("Drawer").forward * 0.35f;
            codes.drawer = lockPad;

            // the key lies in the tray and comes out with it
            var tag = Prop("DrawerKey", Vector3.zero, new Vector3(0.16f, 0.02f, 0.05f), Paint("Brass", "C9A227"));
            tag.transform.SetParent(Part("Drawer"), false);
            tag.transform.localPosition = new Vector3(0f, -0.033f, 0.2f);   // far enough back to be seen
            var inside = Take(Empty("DrawerSearch", Marker("Drawer").position + Marker("Drawer").forward * 0.3f),
                "LibraryKey", tag);
            inside.label = "Search the drawer";
            inside.requiresFlag = "drawer_open";
            inside.takenLine = "A library key, and a note in Ismail's handwriting.";
            inside.screen = "\"Remember where you first saw her?\nPut the blue book she was reading back on her table.\"\n\n- Ismail";
            inside.note = "Ismail: put her blue book back on the table where I first saw her.";

            var door = DoorAt("LibraryDoor", "LibraryDoor", "LibraryDoor", 1.52f);
            door.key = Item("LibraryKey");
            door.lockedLine = "The library is locked.";
            Exit(Marker("LibraryDoor").position + new Vector3(0.15f, 1f, 0f), new Vector3(0.3f, 2f, 1.5f), Scenes[3]);
            Photo("Photo_Offices", Marker("Photo").position + Vector3.up * 0.01f, 10f,
                "My first presentation. My hands would not stop shaking.");

            Hiding();
            var guard = Guard(18f, 4, spawned);
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(AssetStore.Root + "/Prefabs/Guard/SecurityCamera.prefab");
            var eye = ((GameObject)PrefabUtility.InstantiatePrefab(asset)).GetComponent<SecurityCamera>();
            eye.transform.SetPositionAndRotation(Marker("Camera_1").position, Marker("Camera_1").rotation);
            eye.player = spawned;
            eye.guard = guard;
            guard.GetComponent<GuardWatch>().securityCamera = eye;
            Save(Scenes[2]);
        }

        static void Library()
        {
            Open("Library", out var spawned);
            Info("Level 4: The library",
                "The library. I have not been able to sit in here since that afternoon.",
                Step("took:Book", "Find the book she was reading.", "A blue book, on one of the four shelves."),
                Step("memory", "Put it back on her table.", "The table by the window. Hold the book there."),
                Step("took:LabKey", "Take what was left on her table.", "Something is lying where the book is."),
                Step("LabEntry", "Open the lab door.", "Select the lab key, then use the door marked COMPUTER LAB."),
                Step("", "Go into the lab.", "Walk through the open door."));
            var codes = new GameObject("Codes").AddComponent<RunCodes>();

            codes.shelves = Enumerable.Range(1, 4).Select(i =>
                Look("Shelf_" + i, "Shelf_" + i, "Search the shelf", "Textbooks and old theses. Not the one.")).ToArray();
            codes.book = Take(Empty("BookSearch", Marker("Shelf_1").position), "Book");
            codes.book.label = "Search the shelf";   // the same words as the others, so as not to give it away
            codes.book.takenLine = "The blue one. This is the book she was reading.";

            var table = Marker("MemoryTable").position;
            var book = Prop("BookOnTable", table + Vector3.up * 0.025f, new Vector3(0.24f, 0.045f, 0.17f), Paint("Book", "2E5E9E"));
            var labKey = Prop("LabKey", table + new Vector3(-0.4f, 0.02f, 0.12f), new Vector3(0.18f, 0.025f, 0.06f),
                Paint("Brass", "C9A227"));
            var take = Take(labKey, "LabKey", labKey);
            take.requiresFlag = "memory";
            take.takenLine = "A key, left where she sat: COMPUTER LAB.";

            var her = (GameObject)PrefabUtility.InstantiatePrefab(visitor);
            her.transform.SetPositionAndRotation(Marker("MemoryGirl").position, Marker("MemoryGirl").rotation);
            var memory = Empty("Memory", table).AddComponent<Memory>();
            memory.item = Item("Book");
            memory.book = book;
            memory.visitor = her;
            memory.reveal = labKey;

            var door = DoorAt("LabEntry", "LabDoor", "LabDoor", 1.52f);
            door.key = Item("LabKey");
            door.lockedLine = "The lab is locked.";
            Exit(Marker("LabDoor").position + new Vector3(0.15f, 1f, 0f), new Vector3(0.3f, 2f, 1.5f), Scenes[4]);
            Photo("Photo_Library", Marker("Photo").position + Vector3.up * 0.01f, -25f,
                "The library, last spring. Someone is sitting by the window.");

            // Not the environment's Spawn: the guard's round sees it, and a player standing there is caught.
            spawned.transform.SetPositionAndRotation(new Vector3(5.2f, 0.02f, -5.2f), Quaternion.Euler(0f, -90f, 0f));
            spawned.view.yaw = -90f;
            spawned.view.Place();

            Hiding();
            Guard(18f, 4, spawned);
            Save(Scenes[3]);
        }

        static void Lab()
        {
            Open("Lab", out var spawned);
            Info("Level 5: The computer lab",
                "The lab. My laptop must be in here somewhere.",
                Step("took:UsbRed", "Find the three USB drives.", "The red drive is on a desk on the left, near the front."),
                Step("took:UsbGreen", "Find the three USB drives.", "The green drive is on a desk on the right."),
                Step("took:UsbBlue", "Find the three USB drives.", "The blue drive is on a desk on the left, at the back."),
                Step("cabinet_open", "Open the recovery cabinet.", "The big monitor shows the order to plug them in."),
                Step("took:Laptop", "Take back your laptop.", "Look inside the open cabinet."),
                Step("took:Phone", "Find your phone.", "It is on a desk at the back, on the right."),
                Step("ExitDoor", "Leave by the exit door.", "The door marked EXIT, on the left."),
                Step("", "Get outside.", "Walk through the open door."));

            var drives = new[] { ("UsbRed", "Usb_Red", "C0392B"), ("UsbGreen", "Usb_Green", "27AE60"), ("UsbBlue", "Usb_Blue", "2E86DE") };
            foreach (var (id, marker, colour) in drives)
            {
                var drive = Prop(id, Marker(marker).position + Vector3.up * 0.03f, new Vector3(0.16f, 0.06f, 0.08f), Paint(id, colour));
                Take(drive, id, drive);
            }

            var codes = new GameObject("Codes").AddComponent<RunCodes>();
            codes.monitor = Look("Monitor", "Monitor", "Read the monitor", "");

            var cabinet = Empty("Cabinet", Marker("Cabinet").position).AddComponent<UsbCabinet>();
            cabinet.order = new[] { Item("UsbBlue"), Item("UsbRed"), Item("UsbGreen") };
            cabinet.leaf = Part("CabinetDoor");
            codes.cabinet = cabinet;
            Photo("Photo_Lab", new Vector3(2.55f, 0.82f, -1.85f), -15f,
                "The first program that ran. We celebrated with chai.");
            var laptop = Prop("Laptop", new Vector3(5.34f, 0.84f, 3.25f), new Vector3(0.34f, 0.05f, 0.46f), Paint("Laptop", "9AA3AE"));
            var take = Take(laptop, "Laptop", laptop);
            take.requiresFlag = "cabinet_open";
            take.takenLine = "My laptop! The project is still on it. Now to get out of here.";

            var phone = Empty("Phone", new Vector3(3.95f, 0.82f, 2.45f));
            phone.transform.rotation = Quaternion.Euler(0f, 25f, 0f);
            void Slab(Vector3 size, float lift, Material material)
            {
                var slab = Prop("Body", Vector3.zero, size, material);
                slab.transform.SetParent(phone.transform, false);
                slab.transform.localPosition = new Vector3(0f, lift, 0f);
            }
            Slab(new Vector3(0.09f, 0.012f, 0.17f), 0f, Paint("Phone", "15181F"));
            Slab(new Vector3(0.076f, 0.012f, 0.145f), 0.002f, Paint("PhoneScreen", "9FD8FF"));
            var found = Take(phone, "Phone", phone);
            found.takenLine = "My phone! Ismail has sent a message.";
            found.screen = "New message from Ismail\n\n\"I'm waiting for you outside the main gate. " +
                           "Be quick! The guard does his final round at ten.\"";
            found.note = "Ismail is waiting outside the main gate. Be quick.";

            var door = Doorway("ExitDoor", "ExitDoor", new Vector3(-6f, 0f, 2.84f), 90f, 1.2f);
            door.requiresFlag = "took:Laptop,took:Phone";
            door.lockedLine = "I'm not leaving without my laptop and my phone.";
            Exit(new Vector3(-6.15f, 1f, 2.84f), new Vector3(0.3f, 2f, 1.2f), Scenes[5]).required = Item("Laptop");

            // Not the environment's Spawn: that is in the guard's line, and a player standing there was caught in 12 s.
            spawned.transform.position = new Vector3(-2.8f, 0.02f, -3.9f);
            spawned.view.Place();

            Hiding();
            Guard(16f, 4, spawned);
            Save(Scenes[4]);
        }

        static void Gate()
        {
            Open("Ground", out var spawned);
            var info = Info("Level 6: The main gate",
                "Outside at last. Only the main gate left, and the guard is in a hurry.",
                Step("took:GateKey", "Find the key to the main gate.", "Look on the window sill of the security room."),
                Step("Gate", "Open the main gate.", "Select the gate key, then use the gate."),
                Step("", "Walk out.", "Through the gate and into the street."));
            info.ending = "Ismail is waiting outside. \"I moved them to the lab to charge. The clues were so you'd " +
                          "learn to keep a backup!\"";

            var key = Prop("GateKey", Marker("GateKey").position + Vector3.up * 0.02f, new Vector3(0.22f, 0.04f, 0.09f),
                Paint("Brass", "C9A227"));
            Take(key, "GateKey", key).takenLine = "The gate key, left on the sill.";

            var gate = Doorway("Gate", "Gate", new Vector3(0f, 0f, 14f), 0f, 3.3f);
            gate.key = Item("GateKey");
            gate.lockedLine = "The main gate is locked. The security room might have the key.";
            Exit(new Vector3(0f, 1f, 16f), new Vector3(6f, 2f, 1f), "").required = Item("Laptop");

            var ismail = (GameObject)PrefabUtility.InstantiatePrefab(
                AssetDatabase.LoadAssetAtPath<GameObject>(AssetStore.Root + "/Prefabs/Character.prefab"));
            ismail.name = "Ismail";
            ismail.transform.SetPositionAndRotation(Marker("Hamza").position, Marker("Hamza").rotation);
            Dress(ismail, "Outfit_Kurtaandjeans", "OutfitColour_Maroon", "Waistcoat_None", "Hair_Curly",
                "Beard_Cleanshaven", "Eyewear_Squareglasses");

            Hiding();
            Guard(12f, 4, spawned);
            Save(Scenes[5]);
        }

        // ---- shared pieces ----

        static void Open(string prefab, out PlayerController spawned)
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>($"{AssetStore.Root}/Prefabs/Environments/{prefab}.prefab");
            environment = ((GameObject)PrefabUtility.InstantiatePrefab(asset)).transform;
            var spawn = Marker("Spawn");
            spawned = ProjectBuilder.AddPlayer(player, spawn.position, spawn.eulerAngles.y);
        }

        static void Save(string scene) => ProjectBuilder.SaveScene(scene);

        static Transform Part(string name) =>
            environment.Find(name) ?? throw new System.InvalidOperationException($"{environment.name} has no '{name}'.");

        static Transform Marker(string name) => Part("Markers/" + name);

        static ItemDefinition Item(string id) =>
            AssetDatabase.LoadAssetAtPath<ItemDefinition>($"{AssetStore.Root}/Resources/Items/{id}.asset");

        static Material Paint(string name, string hex) => AssetStore.Material("Level" + name, AssetStore.Hex(hex), 0.4f);

        static GameObject Empty(string name, Vector3 position)
        {
            var go = new GameObject(name);
            go.transform.position = position;
            return go;
        }

        // A small object to pick up. No collider: it never gets in anyone's way.
        static GameObject Prop(string name, Vector3 position, Vector3 size, Material material)
        {
            var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.transform.position = position;
            box.transform.localScale = size;
            box.GetComponent<Renderer>().sharedMaterial = material;
            Object.DestroyImmediate(box.GetComponent<Collider>());
            return box;
        }

        // A small print: a white card with a warm picture. Lying on a desk, or pinned to a wall.
        static void Photo(string name, Vector3 position, float turn, string line, bool pinned = false)
        {
            var root = Empty(name, position);
            root.transform.rotation = pinned ? Quaternion.Euler(-90f, turn, 0f) : Quaternion.Euler(0f, turn, 0f);
            void Card(Vector3 size, float lift, Material material)
            {
                var card = Prop("Print", Vector3.zero, size, material);
                card.transform.SetParent(root.transform, false);
                card.transform.localPosition = new Vector3(0f, lift, 0f);
            }
            Card(new Vector3(0.2f, 0.008f, 0.15f), 0f, Paint("Paper", "F4ECD0"));
            Card(new Vector3(0.17f, 0.008f, 0.11f), 0.002f, Paint("Photograph", "C98A4B"));
            root.AddComponent<Keepsake>().line = line;
        }

        static Pickup Take(GameObject on, string item, GameObject visual = null)
        {
            var pickup = on.AddComponent<Pickup>();
            pickup.item = Item(item);
            pickup.visual = visual;
            return pickup;
        }

        static Inspectable Look(string name, string marker, string label, string line)
        {
            var look = Empty(name, Marker(marker).position).AddComponent<Inspectable>();
            look.label = label;
            look.line = line;
            return look;
        }

        static LevelInfo.Step Step(string flag, string objective, string hint) =>
            new() { flag = flag, objective = objective, hint = hint };

        static LevelInfo Info(string title, string intro, params LevelInfo.Step[] steps)
        {
            var info = new GameObject("Level").AddComponent<LevelInfo>();
            info.title = title;
            info.intro = intro;
            info.steps = steps;
            return info;
        }

        // The environment has the leaf; this adds the lock and the area from which it can be used.
        static Door Doorway(string name, string leaf, Vector3 position, float yaw, float width)
        {
            var root = Empty(name + " Lock", position);
            root.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            var reach = root.AddComponent<BoxCollider>();
            reach.isTrigger = true;
            reach.center = new Vector3(0f, 1.1f, 0f);
            reach.size = new Vector3(width, 2.2f, 0.3f);
            var door = root.AddComponent<Door>();
            door.leaf = Part(leaf);
            door.openFlag = name;
            return door;
        }

        static ExitZone Exit(Vector3 position, Vector3 size, string next)
        {
            var root = Empty("Exit", position);
            var area = root.AddComponent<BoxCollider>();
            area.isTrigger = true;
            area.size = size;
            var exit = root.AddComponent<ExitZone>();
            exit.nextScene = next;
            return exit;
        }

        static void Hiding()
        {
            foreach (var marker in new[] { "Hide_1", "Hide_2" })
            {
                var spot = Empty(marker, Marker(marker).position).AddComponent<HidingSpot>();
                spot.hidePoint = Marker(marker);
                spot.label = "Hide behind the screen";
            }
        }

        static GuardAI Guard(float cycleSeconds, int points, PlayerController target)
        {
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(AssetStore.Root + "/Prefabs/Guard/Guard.prefab");
            var guard = ((GameObject)PrefabUtility.InstantiatePrefab(asset)).GetComponent<GuardAI>();
            guard.waypoints = Enumerable.Range(1, points).Select(i => Marker("Patrol_" + i)).ToArray();
            guard.cycleSeconds = cycleSeconds;
            guard.player = target;
            guard.transform.SetPositionAndRotation(guard.waypoints[0].position, guard.waypoints[0].rotation);
            guard.gameObject.AddComponent<GuardWatch>().guard = guard;
            Dress(guard.gameObject, "Outfit_Shirtandjeans", "OutfitColour_Olive", "Waistcoat_None", "Hair_Shortcrop",
                "Beard_Moustache", "Headwear_Pakol");
            return guard;
        }

        // A doorway whose marker is the centre of the opening.
        static Door DoorAt(string name, string leaf, string marker, float width) =>
            Doorway(name, leaf, Marker(marker).position, Marker(marker).eulerAngles.y, width);

        // The default look with the named choices swapped in.
        static void Dress(GameObject character, params string[] choices) =>
            character.AddComponent<Wardrobe>().look = CharacterCustomizationManager.Categories.Select(category =>
            {
                var options = CharacterCustomizationManager.Options(category);
                return options.FirstOrDefault(o => choices.Contains(o.name)) ?? options[0];
            }).ToArray();
    }
}
