using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace CampusLockdown.EditorTools
{
    public static class WorldBuilder
    {
        const string Art = "Art/World";
        const string Environments = "Prefabs/Environments";
        static Material wall, dado, ceiling, floor, tileJoint, trim, wood, metal, glass, paper, board, bag, bagAlt, lamp, glow;
        static VolumeProfile profile;

        [MenuItem("Campus Lockdown/Build World")]
        public static void Build()
        {
            wall = Material("Plaster", "C5C1AF");
            dado = Material("SagePaint", "677D79");
            ceiling = Material("Ceiling", "B0B8B7");
            floor = Material("Terrazzo", "8D979A");
            tileJoint = Material("TileJoint", "717B81");
            trim = Material("DarkTrim", "36454C");
            wood = Material("VarnishedWood", "A97D50");
            metal = Material("PowderCoat", "45565D");
            glass = Material("NightGlass", "263D54", "182C42");
            paper = Material("IvoryPaper", "EADCB5");
            board = Material("Whiteboard", "E3E7DD");
            bag = Material("RussetCanvas", "A95738");
            bagAlt = Material("BlueCanvas", "345775");
            lamp = Material("Fluorescent", "F5ECCF", "D8D2BE");
            glow = Material("Indicator", "4AD7BD", "35CBAA");
            profile = LightingProfile();

            AssetStore.SavePrefab(Classroom(), Environments, "Classroom");
            AssetStore.SavePrefab(Corridor(), Environments, "Corridor");
            AssetDatabase.SaveAssets();
        }

        static Material Material(string name, string hex, string emission = null)
        {
            var material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            material.SetColor("_BaseColor", AssetStore.Hex(hex));
            material.SetFloat("_Smoothness", 0.25f);
            if (emission != null)
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", AssetStore.Hex(emission));
            }
            return AssetStore.Save(material, Art, name + ".mat");
        }

        static VolumeProfile LightingProfile()
        {
            AssetStore.Folder(Art);
            string path = $"{AssetStore.Root}/{Art}/CampusLighting.asset";
            var asset = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(asset, path);
                AssetDatabase.AddObjectToAsset(asset.Add<ColorAdjustments>(), asset);
                AssetDatabase.AddObjectToAsset(asset.Add<Vignette>(), asset);
            }
            asset.TryGet(out ColorAdjustments color);
            color.contrast.Override(6f);
            color.saturation.Override(-8f);
            asset.TryGet(out Vignette vignette);
            vignette.intensity.Override(0.18f);
            vignette.smoothness.Override(0.45f);
            EditorUtility.SetDirty(color);
            EditorUtility.SetDirty(vignette);
            EditorUtility.SetDirty(asset);
            return asset;
        }

        static Transform Group(Transform parent, string name, Vector3 position, float yaw = 0f)
        {
            var part = new GameObject(name).transform;
            part.SetParent(parent, false);
            part.localPosition = position;
            part.localRotation = Quaternion.Euler(0, yaw, 0);
            return part;
        }

        static GameObject Box(Transform parent, string name, Vector3 position, Vector3 size, Material material, bool solid = true)
        {
            var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.transform.SetParent(parent, false);
            box.transform.localPosition = position;
            box.transform.localScale = size;
            box.GetComponent<Renderer>().sharedMaterial = material;
            if (!solid) Object.DestroyImmediate(box.GetComponent<Collider>());
            return box;
        }

        static Transform Marker(Transform markers, string name, float x, float y, float z, float yaw = 0f)
            => Group(markers, name, new Vector3(x, y, z), yaw);

        // TextMesh faces its local -Z, whereas the interaction markers face the player (+Z).
        static void SignText(Transform parent, string name, string text, Vector3 position, float yaw, float size, Color color)
        {
            var label = Group(parent, name, position, yaw).gameObject.AddComponent<TextMesh>();
            label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            label.GetComponent<MeshRenderer>().sharedMaterial = label.font.material;
            label.text = text;
            label.fontSize = 64;
            label.characterSize = size;
            label.anchor = TextAnchor.MiddleCenter;
            label.alignment = TextAlignment.Center;
            label.color = color;
        }

        static Transform Room(string name, float width, float depth)
        {
            var root = new GameObject(name).transform;
            root.gameObject.AddComponent<CampusAtmosphere>();
            var volume = Group(root, "Post Processing", Vector3.zero).gameObject.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.sharedProfile = profile;
            Box(root, "Floor", new Vector3(0, -0.1f, 0), new Vector3(width, 0.2f, depth), floor);
            Box(root, "Ceiling", new Vector3(0, 3.2f, 0), new Vector3(width, 0.2f, depth), ceiling);
            for (float x = -width / 2 + 1; x < width / 2; x++)
                Box(root, "Floor Seam", new Vector3(x, 0.002f, 0), new Vector3(0.012f, 0.003f, depth), tileJoint, false);
            for (float z = -depth / 2 + 1; z < depth / 2; z++)
                Box(root, "Floor Seam", new Vector3(0, 0.002f, z), new Vector3(width, 0.003f, 0.012f), tileJoint, false);
            Group(root, "Markers", Vector3.zero);
            return root;
        }

        // Wall geometry sits on the outer edge, with the lower painted band on both sides.
        static void Wall(Transform room, string name, float x, float z, float length, float yaw)
        {
            var section = Group(room, name, new Vector3(x, 0, z), yaw);
            Box(section, "Plaster", new Vector3(0, 1.55f, 0), new Vector3(length, 3.1f, 0.2f), wall);
            Box(section, "Painted Dado", new Vector3(0, 0.53f, 0), new Vector3(length, 1.06f, 0.215f), dado, false);
            Box(section, "Chair Rail", new Vector3(0, 1.07f, 0), new Vector3(length, 0.035f, 0.245f), trim, false);
            Box(section, "Skirting", new Vector3(0, 0.065f, 0), new Vector3(length, 0.13f, 0.25f), trim, false);
        }

        // The hinge, not the centre of the slab, is the transform Core animates.
        static void Door(Transform room, string name, float x, float z, float yaw)
        {
            var opening = Group(room, name + " Frame", new Vector3(x, 0, z), yaw);
            Box(opening, "Left Jamb", new Vector3(-0.66f, 1.12f, 0), new Vector3(0.12f, 2.24f, 0.28f), trim);
            Box(opening, "Right Jamb", new Vector3(0.66f, 1.12f, 0), new Vector3(0.12f, 2.24f, 0.28f), trim);
            Box(opening, "Lintel", new Vector3(0, 2.65f, 0), new Vector3(1.44f, 0.9f, 0.2f), wall);
            var hinge = Group(room, name, opening.localPosition + opening.localRotation * (Vector3.left * 0.6f), yaw);
            Box(hinge, "Door Leaf", new Vector3(0.6f, 1.1f, 0), new Vector3(1.18f, 2.2f, 0.11f), wood);
            Box(hinge, "Vision Panel", new Vector3(0.62f, 1.62f, 0.061f), new Vector3(0.36f, 0.46f, 0.018f), glass, false);
            Box(hinge, "Push Plate", new Vector3(1.05f, 1.03f, 0.07f), new Vector3(0.12f, 0.24f, 0.025f), metal, false);
            Box(hinge, "Handle", new Vector3(1.03f, 1.03f, 0.13f), new Vector3(0.17f, 0.05f, 0.12f), trim, false);
        }

        static void Fixture(Transform room, float x, float z, float range, float intensity)
        {
            var fixture = Group(room, "Ceiling Light", new Vector3(x, 3.01f, z));
            Box(fixture, "Housing", Vector3.zero, new Vector3(1.35f, 0.12f, 0.38f), metal, false);
            Box(fixture, "Diffuser", new Vector3(0, -0.075f, 0), new Vector3(1.22f, 0.05f, 0.29f), lamp, false);
            var light = Group(fixture, "Light", new Vector3(0, -0.22f, 0)).gameObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = AssetStore.Hex("FFF0D5");
            light.range = range;
            light.intensity = intensity;
        }

        static void Window(Transform room, float x, float z, float yaw)
        {
            var frame = Group(room, "Night Window", new Vector3(x, 1.9f, z), yaw);
            Box(frame, "Frame", Vector3.zero, new Vector3(2.05f, 1.3f, 0.1f), trim, false);
            Box(frame, "Glass", new Vector3(0, 0, 0.058f), new Vector3(1.85f, 1.12f, 0.02f), glass, false);
            Box(frame, "Mullion", new Vector3(0, 0, 0.08f), new Vector3(0.06f, 1.16f, 0.04f), metal, false);
            Box(frame, "Sill", new Vector3(0, -0.65f, 0.14f), new Vector3(2.15f, 0.09f, 0.32f), trim, false);
        }

        static void Table(Transform room, float x, float z, float width, float depth, bool student)
        {
            var table = Group(room, student ? "Student Desk" : "Teacher Desk", new Vector3(x, 0, z));
            Box(table, "Top", new Vector3(0, 0.76f, 0), new Vector3(width, 0.08f, depth), wood);
            foreach (float lx in new[] { -width / 2 + 0.1f, width / 2 - 0.1f })
                foreach (float lz in new[] { -depth / 2 + 0.1f, depth / 2 - 0.1f })
                    Box(table, "Leg", new Vector3(lx, 0.36f, lz), new Vector3(0.07f, 0.72f, 0.07f), metal);
            if (!student) return;
            var chair = Group(room, "Chair", new Vector3(x, 0, z - 0.77f));
            Box(chair, "Seat", new Vector3(0, 0.45f, 0), new Vector3(0.47f, 0.07f, 0.46f), wood);
            Box(chair, "Back", new Vector3(0, 0.77f, -0.21f), new Vector3(0.47f, 0.33f, 0.065f), wood);
            foreach (float lx in new[] { -0.18f, 0.18f })
                foreach (float lz in new[] { -0.17f, 0.17f })
                    Box(chair, "Chair Leg", new Vector3(lx, 0.21f, lz), new Vector3(0.045f, 0.42f, 0.045f), metal);
        }

        static void Backpack(Transform room, float x, float z, Material canvas)
        {
            var pack = Group(room, "Backpack", new Vector3(x, 0.8f, z));
            Box(pack, "Body", new Vector3(0, 0.17f, 0), new Vector3(0.38f, 0.34f, 0.25f), canvas);
            Box(pack, "Pocket", new Vector3(0, 0.1f, -0.151f), new Vector3(0.29f, 0.19f, 0.06f), canvas);
            Box(pack, "Zip", new Vector3(0, 0.21f, -0.185f), new Vector3(0.25f, 0.02f, 0.012f), trim, false);
            Box(pack, "Handle", new Vector3(0, 0.36f, 0), new Vector3(0.15f, 0.05f, 0.06f), trim, false);
        }

        static GameObject Classroom()
        {
            var root = Room("Classroom", 10, 8);
            var markers = root.Find("Markers");
            Wall(root, "North Wall", 0, 4, 10, 0);
            Wall(root, "South Wall", 0, -4, 10, 0);
            Wall(root, "West Wall", -5, 0, 8, 90);
            Wall(root, "East Wall South", 5, -1.65f, 4.7f, 90);
            Wall(root, "East Wall North", 5, 3.07f, 1.86f, 90);
            Door(root, "Door", 5, 1.42f, -90);
            Window(root, -4.87f, -1.9f, 90);
            Window(root, -4.87f, 1.1f, 90);
            Box(root, "Whiteboard Frame", new Vector3(0, 1.95f, 3.83f), new Vector3(4.4f, 1.55f, 0.11f), trim, false);
            Box(root, "Whiteboard", new Vector3(0, 1.95f, 3.76f), new Vector3(4.2f, 1.36f, 0.045f), board, false);
            SignText(root, "Whiteboard Heading", "FINAL PROJECT SUBMISSION", new Vector3(0, 2.3f, 3.73f), 0, 0.042f, Color.black);
            SignText(root, "Whiteboard Reminder", "Check your bag before leaving.", new Vector3(0, 1.8f, 3.73f), 0, 0.037f, Color.black);
            Box(root, "Marker Tray", new Vector3(0, 1.17f, 3.65f), new Vector3(4.1f, 0.06f, 0.18f), metal, false);
            Table(root, 0, 2.56f, 2.1f, 0.84f, false);
            Marker(markers, "Note", 0, 0.83f, 2.42f, 180);
            foreach (float x in new[] { -2.45f, 2.45f })
                foreach (float z in new[] { -1.5f, 0.65f })
                    Table(root, x, z, 1.55f, 0.68f, true);
            Backpack(root, -2.45f, 0.65f, bag);
            Backpack(root, 2.45f, 0.65f, bagAlt);
            Backpack(root, 2.45f, -1.5f, trim);
            Marker(markers, "Bag_1", -2.45f, 1.0f, 0.50f, 180);
            Marker(markers, "Bag_2", 2.45f, 1.0f, 0.50f, 180);
            Marker(markers, "Bag_3", 2.45f, 1.0f, -1.65f, 180);
            Marker(markers, "Door", 4.86f, 1.05f, 1.42f, -90);
            Marker(markers, "Spawn", 0, 0.02f, -2.8f);
            foreach (float x in new[] { -2.5f, 2.5f })
                foreach (float z in new[] { -1.8f, 1.8f })
                    Fixture(root, x, z, 6.5f, 3.1f);
            return root.gameObject;
        }

        static void HidingBay(Transform room, Transform markers, string name, float x, float side)
        {
            Box(room, name + " Screen", new Vector3(x, 0.98f, side * 1.15f), new Vector3(2.6f, 1.96f, 0.13f), dado);
            Box(room, name + " End", new Vector3(x - 1.24f, 0.98f, side * 1.8f), new Vector3(0.13f, 1.96f, 1.3f), dado);
            Box(room, name + " Cap", new Vector3(x, 1.99f, side * 1.15f), new Vector3(2.6f, 0.07f, 0.18f), trim, false);
            Marker(markers, name, x - 0.5f, 0.02f, side * 1.83f, side > 0 ? 180 : 0);
        }

        static GameObject Corridor()
        {
            var root = Room("Corridor", 24, 5);
            var markers = root.Find("Markers");
            Wall(root, "North Wall", 0, 2.5f, 24, 0);
            Wall(root, "West Wall", -12, 0, 5, 90);
            Wall(root, "East Wall", 12, 0, 5, 90);
            Wall(root, "South Wall West", -2.16f, -2.5f, 19.68f, 0);
            Wall(root, "South Wall East", 10.56f, -2.5f, 2.88f, 0);
            Door(root, "LabDoor", 8.4f, -2.5f, 0);

            Box(root, "Notice Board Frame", new Vector3(-9.45f, 1.7f, 2.34f), new Vector3(2.1f, 1.24f, 0.12f), trim, false);
            Box(root, "Cork Board", new Vector3(-9.45f, 1.7f, 2.26f), new Vector3(1.95f, 1.1f, 0.05f), wood, false);
            Box(root, "Notice Paper", new Vector3(-9.95f, 1.7f, 2.22f), new Vector3(0.66f, 0.79f, 0.025f), paper, false);
            Box(root, "Notice Paper", new Vector3(-8.95f, 1.72f, 2.22f), new Vector3(0.68f, 0.73f, 0.025f), paper, false);
            SignText(root, "Notice Heading", "CAMPUS NOTICES", new Vector3(-9.45f, 2.13f, 2.19f), 0, 0.027f, Color.black);
            SignText(root, "Notice Text", "Keep halls\nclear after\nclasses.", new Vector3(-9.95f, 1.72f, 2.20f), 0, 0.021f, Color.black);
            SignText(root, "Notice Text", "Student\nID required\nin the lab.", new Vector3(-8.95f, 1.72f, 2.20f), 0, 0.021f, Color.black);
            Marker(markers, "NoticeBoard", -9.45f, 1.45f, 2.19f, 180);

            Box(root, "Submission Poster", new Vector3(-2.4f, 1.65f, -2.37f), new Vector3(1.25f, 1.35f, 0.035f), paper, false);
            SignText(root, "Poster Heading", "PROJECT\nSUBMISSION", new Vector3(-2.4f, 2.0f, -2.34f), 180, 0.028f, Color.black);
            SignText(root, "Poster Date", "17\nDECEMBER", new Vector3(-2.4f, 1.43f, -2.34f), 180, 0.030f, Color.black);
            Marker(markers, "Poster", -2.4f, 1.65f, -2.32f);

            for (int i = 7; i <= 10; i++)
            {
                float x = 0.4f + (i - 7) * 0.62f;
                var locker = Group(root, "Locker " + i, new Vector3(x, 0, 2.10f));
                Box(locker, "Case", new Vector3(0, 0.98f, 0), new Vector3(0.6f, 1.96f, 0.65f), metal);
                Box(locker, "Door", new Vector3(0, 1.03f, -0.34f), new Vector3(0.53f, 1.8f, 0.055f), dado, false);
                Box(locker, "Number Plate", new Vector3(0, 1.63f, -0.379f), new Vector3(0.27f, 0.24f, 0.02f), i == 9 ? paper : trim, false);
                SignText(locker, "Number", i.ToString(), new Vector3(0, 1.63f, -0.394f), 0, 0.025f, i == 9 ? Color.black : Color.white);
                Box(locker, "Handle", new Vector3(0.17f, 0.98f, -0.39f), new Vector3(0.05f, 0.14f, 0.06f), trim, false);
                if (i == 9) Marker(markers, "Locker", x, 1.32f, 1.69f, 180);
            }
            Box(root, "Room Plate", new Vector3(8.4f, 2.42f, -2.37f), new Vector3(1.17f, 0.36f, 0.08f), trim, false);
            SignText(root, "Room Number", "LAB  |  ROOM 4", new Vector3(8.4f, 2.42f, -2.32f), 180, 0.022f, Color.white);
            Marker(markers, "RoomPlate", 8.4f, 2.42f, -2.32f);
            Box(root, "Keypad", new Vector3(6.95f, 1.3f, -2.34f), new Vector3(0.42f, 0.56f, 0.13f), metal);
            Box(root, "Display", new Vector3(6.95f, 1.48f, -2.265f), new Vector3(0.32f, 0.105f, 0.015f), glow, false);
            for (int row = 0; row < 3; row++)
                for (int col = 0; col < 3; col++)
                    Box(root, "Key", new Vector3(6.95f + (col - 1) * 0.10f, 1.35f - row * 0.09f, -2.26f), new Vector3(0.07f, 0.065f, 0.025f), trim, false);
            Box(root, "Keypad Label", new Vector3(6.95f, 1.78f, -2.37f), new Vector3(1.18f, 0.25f, 0.04f), paper, false);
            SignText(root, "Code Order", "ROOM • DATE • LOCKER", new Vector3(6.95f, 1.78f, -2.34f), 180, 0.015f, Color.black);
            Marker(markers, "Keypad", 6.95f, 1.3f, -2.25f);
            Marker(markers, "LabDoor", 8.4f, 1.1f, -2.35f);

            HidingBay(root, markers, "Hide_1", -5.65f, 1);
            HidingBay(root, markers, "Hide_2", 3.75f, -1);
            Marker(markers, "Spawn", -10.65f, 0.02f, 0, 90);
            Marker(markers, "Patrol_1", -8.5f, 0.02f, 0.2f, 90);
            Marker(markers, "Patrol_2", -0.5f, 0.02f, 0.2f, 90);
            Marker(markers, "Patrol_3", 9.8f, 0.02f, 0.2f, 90);
            Marker(markers, "Patrol_4", 9.8f, 0.02f, -0.45f, -90);
            Marker(markers, "Patrol_5", -8.5f, 0.02f, -0.45f, -90);
            for (float x = -10; x <= 10; x += 4f)
                Fixture(root, x, 0, 6.3f, 3.4f);
            return root.gameObject;
        }
    }
}
