using System.Linq;
using UnityEditor;
using UnityEngine;

namespace CampusLockdown.EditorTools
{
    public static partial class WorldBuilder
    {
        static GameObject Offices()
        {
            var root = Room("Offices", 24, 9);
            var markers = root.Find("Markers");
            Wall(root, "North Wall", 0, 4.5f, 24, 0);
            Wall(root, "South Wall", 0, -4.5f, 24, 0);
            Wall(root, "West Wall", -12, 0, 9, 90);
            Wall(root, "East Wall South", 12, -3.56f, 1.88f, 90);
            Wall(root, "East Wall North", 12, 1.76f, 5.48f, 90);
            Door(root, "LibraryDoor", 12, -1.82f, -90, 1.52f);
            var librarySign = Group(root, "Library Wayfinding", new Vector3(11.82f, 2.47f, -1.82f), 90);
            Box(librarySign, "Plate", Vector3.zero, new Vector3(1.43f, 0.32f, 0.07f), exitGreen, false);
            SignText(librarySign, "Library Label", "LIBRARY", new Vector3(0, 0, -0.044f), 0, 0.028f, Color.white);

            const float officeX = 3.6f;
            const float officeWall = 0.35f;
            Wall(root, "Office Front West", -4.64f, officeWall, 14.72f, 0);
            Wall(root, "Office Front East", 8.24f, officeWall, 7.52f, 0);
            Wall(root, "Office Left Wall", 1.10f, 2.425f, 4.15f, 90);
            Wall(root, "Office Right Wall", 6.10f, 2.425f, 4.15f, 90);
            Door(root, "OfficeDoor", officeX, officeWall, 180, 1.52f);

            var faculty = new[] {
                (-9.3f, "Dr Faisal Azam"), (-6.65f, "Dr Saeed Ur Rehman"),
                (-3.95f, "Ms. Maha Rasheed"), (-1.25f, "Dr Huma Farooq"),
                (officeX, "Dr Jamal Hussain Shah"), (7.25f, "Mr Ikram Ul Haq"), (10.15f, "Mr Amjad Usman")
            };
            foreach (var (x, name) in faculty)
            {
                if (x != officeX)
                {
                    Box(root, "Closed Office Frame", new Vector3(x, 1.13f, 0.22f), new Vector3(1.31f, 2.25f, 0.10f), trim, false);
                    Box(root, "Closed Office Door", new Vector3(x, 1.10f, 0.155f), new Vector3(1.16f, 2.18f, 0.07f), wood, false);
                    Box(root, "Office Handle", new Vector3(x + 0.43f, 1.06f, 0.105f), new Vector3(0.12f, 0.044f, 0.08f), metal, false);
                }
                Box(root, "Faculty Name Plate", new Vector3(x, 2.46f, 0.18f), new Vector3(2.36f, 0.31f, 0.06f), trim, false);
                SignText(root, "Faculty Name", name, new Vector3(x, 2.46f, 0.14f), 0, 0.024f, Color.white);
            }

            var keys = Group(root, "Key Board", new Vector3(-2.5f, 1.48f, -4.35f), 180);
            Box(keys, "Mount", Vector3.zero, new Vector3(1.8f, 0.77f, 0.09f), wood, false);
            Box(keys, "Header", new Vector3(0, 0.21f, -0.055f), new Vector3(1.62f, 0.23f, 0.025f), trim, false);
            SignText(keys, "Key Board Label", "KEY BOARD", new Vector3(0, 0.21f, -0.073f), 0, 0.026f, Color.white);
            foreach (float x in new[] { -0.54f, -0.27f, 0f, 0.27f, 0.54f })
                Box(keys, "Key Hook", new Vector3(x, -0.09f, -0.077f), new Vector3(0.055f, 0.052f, 0.09f), metal, false);

            Box(root, "Timetable Frame", new Vector3(-5.30f, 1.64f, -4.35f), new Vector3(1.55f, 1.05f, 0.075f), trim, false);
            Box(root, "Timetable Sheet", new Vector3(-5.30f, 1.64f, -4.301f), new Vector3(1.44f, 0.95f, 0.022f), paper, false);
            SignText(root, "Timetable Heading", "FACULTY TIMETABLE", new Vector3(-5.30f, 1.92f, -4.286f), 180, 0.020f, Color.black);
            SignText(root, "Course Code", "CSC 000", new Vector3(-5.30f, 1.59f, -4.286f), 180, 0.037f, Color.black);
            Box(root, "Timetable Rule", new Vector3(-5.30f, 1.76f, -4.286f), new Vector3(1.17f, 0.014f, 0.008f), metal, false);

            Table(root, 3.65f, 3.52f, 1.92f, 0.77f, false);
            var drawer = Group(root, "Drawer", new Vector3(3.91f, 0.64f, 3.15f));
            Box(drawer, "Drawer Front", Vector3.zero, new Vector3(0.65f, 0.18f, 0.065f), wood, false);
            Box(drawer, "Drawer Pull", new Vector3(0, 0.015f, -0.059f), new Vector3(0.25f, 0.036f, 0.06f), metal, false);
            Box(drawer, "Drawer Tray", new Vector3(0, -0.064f, 0.16f), new Vector3(0.63f, 0.041f, 0.32f), deskMat, false);
            Box(root, "Desk Blotter", new Vector3(3.31f, 0.806f, 3.52f), new Vector3(0.48f, 0.012f, 0.34f), deskMat, false);
            Bookcase(root, "Office Shelves", new Vector3(5.58f, 0, 3.61f), -90, 1.42f);
            Table(root, 1.82f, 3.93f, 0.78f, 0.62f, false);
            Window(root, 3.60f, 4.37f, 180);

            ScreenedBay(root, markers, "Hide_1", new Vector3(-9.60f, 0, -2.90f), 180);
            ScreenedBay(root, markers, "Hide_2", new Vector3(6.8f, 0, -2.90f), 180);
            Marker(markers, "Spawn", -10.3f, 0.02f, -3.95f, 90);
            Marker(markers, "OfficeKey", -2.50f, 1.40f, -4.21f);
            Marker(markers, "Timetable", -5.30f, 1.51f, -4.28f);
            Marker(markers, "OfficeDoor", officeX, 0f, officeWall, 180);
            Marker(markers, "Drawer", 3.91f, 0.64f, 3.06f, 180);
            Marker(markers, "LibraryDoor", 12f, 0f, -1.82f, -90);
            Marker(markers, "Photo", 1.82f, 0.82f, 3.82f, 180);
            var camera = Marker(markers, "Camera_1", 3.60f, 2.4f, -4.34f);
            camera.localRotation = Quaternion.Euler(16f, 0f, 0f);
            Marker(markers, "Patrol_1", -8.0f, 0.02f, -1.75f, 90);
            Marker(markers, "Patrol_2", 9.8f, 0.02f, -1.75f);
            Marker(markers, "Patrol_3", 9.8f, 0.02f, -0.72f, -90);
            Marker(markers, "Patrol_4", -8.0f, 0.02f, -0.72f, 180);
            for (float x = -10f; x <= 10f; x += 4f) Fixture(root, x, -1.67f, 6.6f, 3.6f);
            Fixture(root, officeX, 2.44f, 5f, 3.4f);
            return root.gameObject;
        }

        static GameObject Library()
        {
            var root = Room("Library", 16, 12);
            var markers = root.Find("Markers");
            Wall(root, "North Wall", 0, 6, 16, 0);
            Wall(root, "South Wall", 0, -6, 16, 0);
            Wall(root, "West Wall", -8, 0, 12, 90);
            Wall(root, "East Wall South", 8, -2.765f, 6.47f, 90);
            Wall(root, "East Wall North", 8, 4.115f, 3.77f, 90);
            root.Find("Ceiling").GetComponent<Renderer>().sharedMaterial = libraryCeiling;
            foreach (Transform section in root)
            {
                var plaster = section.Find("Plaster");
                if (plaster == null) continue;
                plaster.GetComponent<Renderer>().sharedMaterial = libraryPlaster;
                section.Find("Painted Dado").GetComponent<Renderer>().sharedMaterial = libraryPlaster;
            }
            Door(root, "LabDoor", 8, 1.35f, -90, 1.52f);
            var labSign = Group(root, "Lab Wayfinding", new Vector3(7.82f, 2.47f, 1.35f), 90);
            Box(labSign, "Plate", Vector3.zero, new Vector3(1.46f, 0.32f, 0.07f), exitGreen, false);
            SignText(labSign, "Lab Label", "COMPUTER LAB", new Vector3(0, 0, -0.044f), 0, 0.022f, Color.white);

            var shelfPlaces = new[] {
                (new Vector3(-6.72f, 0, -2.48f), 90f), (new Vector3(-6.72f, 0, 2.42f), 90f),
                (new Vector3(2.18f, 0, -2.88f), 0f), (new Vector3(-1.85f, 0, 3.65f), 180f)
            };
            MeshRenderer bookBatch = null;
            for (int i = 0; i < shelfPlaces.Length; i++)
            {
                var (position, yaw) = shelfPlaces[i];
                string name = $"Shelf_{i + 1}";
                var shelf = Bookcase(root, $"Bookshelf {i + 1}", position, yaw, 1.85f, libraryTimber);
                var spines = shelf.Cast<Transform>().Where(t => t.name == "Book Spine").Select(t => t.GetComponent<MeshFilter>()).ToArray();
                bookBatch = BatchDetails(shelf, "LibraryBooks", spines, bookBatch);
                SignText(shelf, "Shelf Number", $"SHELF {i + 1}", new Vector3(0, 1.86f, 0.29f), 180, 0.022f, Color.white);
                Group(markers, name, shelf.TransformPoint(new Vector3(0, 1.12f, 0.34f)), yaw);
            }

            var counter = Group(root, "Loan Counter", new Vector3(-1.68f, 0, -4.58f));
            Box(counter, "Base", new Vector3(0, 0.49f, 0), new Vector3(2.55f, 0.98f, 0.63f), dado);
            Box(counter, "Counter Top", new Vector3(0, 1.01f, 0), new Vector3(2.67f, 0.09f, 0.76f), libraryTimber);
            Box(counter, "Counter Label Plate", new Vector3(0, 0.75f, 0.324f), new Vector3(1.22f, 0.22f, 0.026f), trim, false);
            SignText(counter, "Counter Label", "LOANS", new Vector3(0, 0.75f, 0.343f), 180, 0.028f, Color.white);
            Marker(markers, "Photo", -1.2f, 1.07f, -4.40f);

            Table(root, 3.35f, 0.94f, 1.65f, 0.86f, true, safety);
            Table(root, -0.36f, 4.84f, 1.55f, 0.68f, true, bagAlt);
            const float memoryX = 4.85f;
            Table(root, memoryX, 3.83f, 1.66f, 0.96f, false, libraryTimber);
            Window(root, memoryX, 5.87f, 180, creamFrame);
            Window(root, -0.7f, 5.87f, 180, creamFrame);
            Box(root, "Blue Reading Mat", new Vector3(memoryX, 0.807f, 3.61f), new Vector3(0.63f, 0.014f, 0.39f), bagAlt, false);
            Box(root, "Bookmark", new Vector3(memoryX + 0.35f, 0.818f, 3.65f), new Vector3(0.043f, 0.008f, 0.21f), safety, false);
            var chair = Group(root, "Window Chair", new Vector3(memoryX, 0, 5.10f), 180);
            Box(chair, "Seat", new Vector3(0, 0.425f, 0), new Vector3(0.47f, 0.07f, 0.46f), libraryTimber, false);
            Box(chair, "Back", new Vector3(0, 0.77f, -0.21f), new Vector3(0.47f, 0.33f, 0.065f), libraryTimber, false);
            foreach (float x in new[] { -0.18f, 0.18f })
                Box(chair, "Back Support", new Vector3(x, 0.55f, -0.21f), new Vector3(0.045f, 0.34f, 0.045f), metal, false);
            foreach (float x in new[] { -0.18f, 0.18f })
                foreach (float z in new[] { -0.17f, 0.17f })
                    Box(chair, "Leg", new Vector3(x, 0.21f, z), new Vector3(0.045f, 0.42f, 0.045f), metal, false);
            Marker(markers, "MemoryTable", memoryX, 0.82f, 3.43f, 180);
            Marker(markers, "MemoryGirl", memoryX, 0f, 5.10f, 180);

            ScreenedBay(root, markers, "Hide_1", new Vector3(-5.0f, 0, 4.03f), 0);
            ScreenedBay(root, markers, "Hide_2", new Vector3(5.02f, 0, -4.28f), 180);
            Marker(markers, "Spawn", -6.62f, 0.02f, -4.82f, 45);
            Marker(markers, "LabDoor", 8f, 0f, 1.35f, -90);
            Marker(markers, "Patrol_1", -4.50f, 0.02f, -2.6f);
            Marker(markers, "Patrol_2", -4.50f, 0.02f, 1.6f, 90);
            Marker(markers, "Patrol_3", 0.22f, 0.02f, 1.6f, 180);
            Marker(markers, "Patrol_4", 0.22f, 0.02f, -2.6f, -90);
            foreach (float x in new[] { -5f, 0f, 5f })
                foreach (float z in new[] { -2.9f, 3.5f })
                    Fixture(root, x, z, 6.4f, 3.4f, panel: true);
            return root.gameObject;
        }

        static Transform Bookcase(Transform parent, string name, Vector3 position, float yaw, float width, Material timber = null)
        {
            var shelf = Group(parent, name, position, yaw);
            Box(shelf, "Back", new Vector3(0, 0.96f, -0.24f), new Vector3(width, 1.92f, 0.09f), timber ?? dado);
            foreach (float x in new[] { -width / 2 + 0.055f, width / 2 - 0.055f })
                Box(shelf, "Upright", new Vector3(x, 0.96f, 0), new Vector3(0.11f, 1.92f, 0.53f), timber ?? wood);
            for (int row = 0; row < 4; row++)
                Box(shelf, "Shelf", new Vector3(0, 0.21f + row * 0.48f, 0), new Vector3(width, 0.065f, 0.53f), timber ?? wood);
            Box(shelf, "Header", new Vector3(0, 1.85f, 0.20f), new Vector3(width, 0.22f, 0.14f), trim, false);
            Material[] covers = { bagAlt, bag, dado, safety };
            for (int row = 0; row < 3; row++)
                for (int i = 0; i < 7; i++)
                {
                    float x = -width / 2 + 0.18f + i * (width - 0.36f) / 6;
                    float height = 0.22f + (i * 3 + row) % 5 * 0.025f;
                    Box(shelf, "Book Spine", new Vector3(x, 0.244f + row * 0.48f + height / 2, 0.07f),
                        new Vector3(0.095f, height, 0.27f), covers[(i + row) % covers.Length], false);
                }
            return shelf;
        }

        static GameObject CameraPrefab()
        {
            var root = new GameObject("SecurityCamera");
            Box(root.transform, "Mounting Plate", new Vector3(0, 0, -0.025f), new Vector3(0.24f, 0.24f, 0.08f), trim, false);
            var head = Group(root.transform, "Head", new Vector3(0, 0, 0.27f));
            Box(head, "Camera Housing", new Vector3(0, 0, -0.058f), new Vector3(0.24f, 0.20f, 0.35f), metal, false);
            Box(head, "Lens", new Vector3(0, 0, 0.126f), new Vector3(0.105f, 0.105f, 0.03f), glass, false);
            Box(head, "Status Lamp", new Vector3(0.082f, -0.057f, 0.125f), new Vector3(0.038f, 0.038f, 0.02f), glow, false);
            var light = Group(head, "Viewing Light", new Vector3(0, 0, 0.145f)).gameObject.AddComponent<Light>();
            light.type = LightType.Spot;
            light.color = AssetStore.Hex("92D8EA");
            light.range = 9f;
            light.spotAngle = 52f;
            light.innerSpotAngle = 33f;
            light.intensity = 7f;
            var camera = new SerializedObject(root.AddComponent<SecurityCamera>());
            camera.FindProperty("head").objectReferenceValue = head;
            camera.ApplyModifiedPropertiesWithoutUndo();
            return root;
        }
    }
}
