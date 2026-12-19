using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace CampusLockdown.EditorTools
{
    public static partial class WorldBuilder
    {
        const string Art = "Art/World";
        const string Environments = "Prefabs/Environments";
        static Material wall, dado, ceiling, floor, tileJoint, trim, wood, metal, glass, paper, board, bag, bagAlt, lamp, glow;
        static Material screen, path, grass, asphalt, brick, foliage, bark, carPaint, signMaterial;
        static VolumeProfile profile;

        [MenuItem("Campus Lockdown/Build World")]
        public static void Build()
        {
            wall = Material("Plaster", "D1CABC");
            dado = Material("SagePaint", "53706E");
            ceiling = Material("Ceiling", "B8C0BD");
            floor = Material("Terrazzo", "A0A6AA");
            tileJoint = Material("TileJoint", "717B81");
            trim = Material("DarkTrim", "36454C");
            wood = Material("VarnishedWood", "BB8C59");
            metal = Material("PowderCoat", "45565D");
            glass = Material("NightGlass", "2A4663", "172738");
            paper = Material("IvoryPaper", "EADCB5");
            board = Material("Whiteboard", "E3E7DD");
            bag = Material("RussetCanvas", "A95738");
            bagAlt = Material("BlueCanvas", "345775");
            lamp = Material("Fluorescent", "FFF4DE", "F4E4C1");
            glow = Material("Indicator", "4AD7BD", "35CBAA");
            screen = Material("MonitorScreen", "152D49", "244E75");
            path = Material("Paving", "9D9A92");
            grass = Material("Grass", "486451");
            asphalt = Material("Asphalt", "42464D");
            brick = Material("Brick", "A1765D");
            foliage = Material("Foliage", "355A45");
            bark = Material("Bark", "65493C");
            carPaint = Material("CarPaint", "667F99");
            var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            var sign = new Material(Shader.Find("Campus Lockdown/World Text")) { mainTexture = font.material.mainTexture };
            signMaterial = AssetStore.Save(sign, Art, "WorldText.mat");
            PreparePolishMaterials();
            profile = LightingProfile();

            SaveEnvironment(Classroom(), "Classroom");
            SaveEnvironment(Corridor(), "Corridor");
            SaveEnvironment(Lab(), "Lab");
            SaveEnvironment(Ground(), "Ground");
            SaveEnvironment(Offices(), "Offices");
            SaveEnvironment(Library(), "Library");
            AssetStore.SavePrefab(CameraPrefab(), "Prefabs/Guard", "SecurityCamera");
            AssetStore.SavePrefab(Guard(), "Prefabs/Guard", "Guard");
            AssetDatabase.SaveAssets();
        }

        static GameObject Guard()
        {
            var root = new GameObject("Guard") { layer = ThirdPersonCamera.CharacterLayer };
            var character = AssetDatabase.LoadAssetAtPath<GameObject>(AssetStore.Root + "/Prefabs/Character.prefab");
            PrefabUtility.InstantiatePrefab(character, root.transform);
            var guard = root.AddComponent<GuardAI>();

            var torch = Group(root.transform, "Torch", new Vector3(0.3f, 0.95f, 0.06f));
            torch.localRotation = Quaternion.Euler(8f, 0f, 0f);
            torch.gameObject.layer = ThirdPersonCamera.CharacterLayer;

            foreach (var part in new[] {
                (name: "Handle", z: 0f, diameter: 0.055f, length: 0.20f, material: trim),
                (name: "Bezel", z: 0.12f, diameter: 0.085f, length: 0.07f, material: metal),
                (name: "Lens", z: 0.158f, diameter: 0.075f, length: 0.012f, material: lamp) })
            {
                var cylinder = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                cylinder.name = part.name;
                cylinder.layer = ThirdPersonCamera.CharacterLayer;
                cylinder.transform.SetParent(torch, false);
                cylinder.transform.localPosition = new Vector3(0, 0, part.z);
                cylinder.transform.localRotation = Quaternion.Euler(90, 0, 0);
                cylinder.transform.localScale = new Vector3(part.diameter, part.length * 0.5f, part.diameter);
                cylinder.GetComponent<Renderer>().sharedMaterial = part.material;
                Object.DestroyImmediate(cylinder.GetComponent<Collider>());
            }

            var light = Group(torch, "Torch Light", new Vector3(0, 0, 0.17f)).gameObject.AddComponent<Light>();
            light.gameObject.layer = ThirdPersonCamera.CharacterLayer;
            light.type = LightType.Spot;
            light.range = guard.visionRange;
            light.spotAngle = guard.fieldOfView;
            light.innerSpotAngle = 38f;
            light.intensity = 10f;
            light.color = AssetStore.Hex("FFF3D5");
            light.shadows = LightShadows.Soft;
            return root;
        }
        static Material Material(string name, string hex, string emission = null)
        {
            var existing = AssetDatabase.LoadAssetAtPath<Material>($"{AssetStore.Root}/{Art}/{name}.mat");
            var material = existing != null ? existing : new Material(Shader.Find("Universal Render Pipeline/Lit"));
            material.SetColor("_BaseColor", AssetStore.Hex(hex));
            material.SetFloat("_Smoothness", 0.25f);
            if (emission != null)
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", AssetStore.Hex(emission));
            }
            if (existing == null) return AssetStore.Save(material, Art, name + ".mat");
            EditorUtility.SetDirty(material);
            return material;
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
            color.contrast.Override(9f);
            color.saturation.Override(-4f);
            asset.TryGet(out Vignette vignette);
            vignette.intensity.Override(0.16f);
            vignette.smoothness.Override(0.45f);
            if (!asset.TryGet(out Bloom bloom))
            {
                bloom = asset.Add<Bloom>();
                AssetDatabase.AddObjectToAsset(bloom, asset);
            }
            bloom.threshold.Override(1.15f);
            bloom.intensity.Override(0.18f);
            bloom.scatter.Override(0.5f);
            EditorUtility.SetDirty(bloom);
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
            label.GetComponent<MeshRenderer>().sharedMaterial = signMaterial;
            label.text = text;
            label.fontSize = 64;
            label.characterSize = size;
            label.anchor = TextAnchor.MiddleCenter;
            label.alignment = TextAlignment.Center;
            label.color = color;
        }

        static Transform Environment(string name)
        {
            var root = new GameObject(name).transform;
            root.gameObject.AddComponent<CampusAtmosphere>();
            var volume = Group(root, "Post Processing", Vector3.zero).gameObject.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.sharedProfile = profile;
            Group(root, "Markers", Vector3.zero);
            return root;
        }

        static Transform Room(string name, float width, float depth)
        {
            var root = Environment(name);
            Box(root, "Floor", new Vector3(0, -0.1f, 0), new Vector3(width, 0.2f, depth), floor);
            Box(root, "Ceiling", new Vector3(0, 3.2f, 0), new Vector3(width, 0.2f, depth), ceiling);
            for (float x = -width / 2 + 1; x < width / 2; x++)
                Box(root, "Floor Seam", new Vector3(x, 0.002f, 0), new Vector3(0.012f, 0.003f, depth), tileJoint, false);
            for (float z = -depth / 2 + 1; z < depth / 2; z++)
                Box(root, "Floor Seam", new Vector3(0, 0.002f, z), new Vector3(width, 0.003f, 0.012f), tileJoint, false);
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
        static void Door(Transform room, string name, float x, float z, float yaw, float width = 1.2f)
        {
            float half = width / 2f;
            var opening = Group(room, name + " Frame", new Vector3(x, 0, z), yaw);
            Box(opening, "Left Jamb", new Vector3(-half - 0.06f, 1.12f, 0), new Vector3(0.12f, 2.24f, 0.28f), trim);
            Box(opening, "Right Jamb", new Vector3(half + 0.06f, 1.12f, 0), new Vector3(0.12f, 2.24f, 0.28f), trim);
            Box(opening, "Lintel", new Vector3(0, 2.65f, 0), new Vector3(width + 0.24f, 0.9f, 0.2f), wall);
            var hinge = Group(room, name, opening.localPosition + opening.localRotation * (Vector3.left * half), yaw);
            Box(hinge, "Door Leaf", new Vector3(half, 1.1f, 0), new Vector3(width - 0.02f, 2.2f, 0.11f), wood);
            Box(hinge, "Vision Panel", new Vector3(half + 0.02f, 1.62f, 0.061f), new Vector3(0.36f, 0.46f, 0.018f), glass, false);
            Box(hinge, "Push Plate", new Vector3(width - 0.15f, 1.03f, 0.07f), new Vector3(0.12f, 0.24f, 0.025f), metal, false);
            Box(hinge, "Handle", new Vector3(width - 0.17f, 1.03f, 0.13f), new Vector3(0.17f, 0.05f, 0.12f), trim, false);
        }

        static void Fixture(Transform room, float x, float z, float range, float intensity)
        {
            var fixture = Group(room, "Ceiling Light", new Vector3(x, 3.01f, z));
            Box(fixture, "Housing", Vector3.zero, new Vector3(1.35f, 0.12f, 0.38f), metal, false);
            Box(fixture, "Diffuser", new Vector3(0, -0.075f, 0), new Vector3(1.22f, 0.05f, 0.29f), lamp, false);
            var light = Group(fixture, "Light", new Vector3(0, -0.22f, 0)).gameObject.AddComponent<Light>();
            light.type = LightType.Spot;
            light.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            light.color = AssetStore.Hex(x < 0 ? "E2ECFF" : "FFF0D5");
            light.range = range;
            light.spotAngle = 116f;
            light.innerSpotAngle = 82f;
            light.intensity = intensity * 1.8f;
            // Two shadowed fixtures per room give contact shadows without shadowing every light.
            if ((room.name == "Corridor" && (Mathf.Abs(x + 6f) < 0.1f || Mathf.Abs(x - 6f) < 0.1f)) ||
                (room.name != "Corridor" && z > 0f))
                light.shadows = LightShadows.Soft;
        }

        static void Window(Transform room, float x, float z, float yaw)
        {
            var frame = Group(room, "Night Window", new Vector3(x, 1.9f, z), yaw);
            Box(frame, "Frame", Vector3.zero, new Vector3(2.05f, 1.3f, 0.1f), trim, false);
            Box(frame, "Glass", new Vector3(0, 0, 0.058f), new Vector3(1.85f, 1.12f, 0.02f), glass, false);
            Box(frame, "Mullion", new Vector3(0, 0, 0.08f), new Vector3(0.06f, 1.16f, 0.04f), metal, false);
            Box(frame, "Horizontal Mullion", new Vector3(0, 0.19f, 0.08f), new Vector3(1.85f, 0.05f, 0.04f), metal, false);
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
            foreach (float sx in new[] { -0.13f, 0.13f })
                Box(pack, "Webbing", new Vector3(sx, 0.18f, 0.14f), new Vector3(0.045f, 0.31f, 0.025f), trim, false);
            Box(pack, "Pocket Tag", new Vector3(0.09f, 0.15f, -0.184f), new Vector3(0.065f, 0.043f, 0.012f), paper, false);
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
            PolishClassroom(root);
            return root.gameObject;
        }

        static void HidingBay(Transform room, Transform markers, string name, float x, float side)
        {
            Box(room, name + " Screen", new Vector3(x, 0.98f, side * 1.15f), new Vector3(2.6f, 1.96f, 0.13f), dado);
            Box(room, name + " End", new Vector3(x - 1.24f, 0.98f, side * 1.8f), new Vector3(0.13f, 1.96f, 1.3f), dado);
            Box(room, name + " Cap", new Vector3(x, 1.99f, side * 1.15f), new Vector3(2.6f, 0.07f, 0.18f), trim, false);
            BaySign(room, name, new Vector3(x, 1.57f, side * 1.065f), side > 0 ? 0 : 180);
            Box(room, name + " Edge Stripe", new Vector3(x + 1.20f, 0.97f, side * 1.07f), new Vector3(0.055f, 1.78f, 0.01f), safety, false);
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
            Box(root, "Notice Paper", new Vector3(-9.95f, 1.63f, 2.22f), new Vector3(0.66f, 0.76f, 0.025f), paper, false);
            Box(root, "Notice Paper", new Vector3(-8.95f, 1.65f, 2.22f), new Vector3(0.68f, 0.70f, 0.025f), paper, false);
            SignText(root, "Notice Heading", "CAMPUS NOTICES", new Vector3(-9.45f, 2.13f, 2.19f), 0, 0.024f, Color.black);
            SignText(root, "Notice Text", "Keep halls\nclear after\nclasses.", new Vector3(-9.95f, 1.64f, 2.20f), 0, 0.021f, Color.black);
            SignText(root, "Notice Text", "Staff ID\nfor faculty\naccess.", new Vector3(-8.95f, 1.64f, 2.20f), 0, 0.021f, Color.black);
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
            Box(root, "Room Plate", new Vector3(8.4f, 2.42f, -2.37f), new Vector3(1.63f, 0.36f, 0.08f), trim, false);
            SignText(root, "Room Number", "FACULTY  |  ROOM 4", new Vector3(8.4f, 2.42f, -2.32f), 180, 0.022f, Color.white);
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
            PolishCorridor(root);
            return root.gameObject;
        }

        static void Computer(Transform root, float x, float z, bool sequence)
        {
            var pc = Group(root, sequence ? "Sequence Monitor" : "Workstation", new Vector3(x, 0.8f, z));
            Box(pc, "Monitor Foot", new Vector3(0, 0.035f, 0.12f), new Vector3(0.48f, 0.07f, 0.26f), metal);
            Box(pc, "Monitor Stand", new Vector3(0, 0.18f, 0.12f), new Vector3(0.085f, 0.3f, 0.085f), metal);
            float width = sequence ? 1.42f : 0.74f;
            float height = sequence ? 0.78f : 0.48f;
            float y = 0.3f + height / 2;
            Box(pc, "Monitor Frame", new Vector3(0, y, 0.12f), new Vector3(width, height, 0.08f), trim);
            Box(pc, "Screen", new Vector3(0, y, 0.071f), new Vector3(width - 0.09f, height - 0.08f, 0.025f), screen, false);
            Box(pc, "Keyboard", new Vector3(0, 0.025f, -0.2f), new Vector3(0.52f, 0.05f, 0.19f), metal, false);
            Box(pc, "Mouse", new Vector3(0.39f, 0.025f, -0.2f), new Vector3(0.09f, 0.05f, 0.14f), metal, false);
            Box(pc, "Keyboard Keys", new Vector3(0, 0.052f, -0.20f), new Vector3(0.49f, 0.005f, 0.165f), keyboard, false);
            Box(pc, "Power Indicator", new Vector3(width * 0.39f, y - height * 0.46f, 0.065f), new Vector3(0.04f, 0.018f, 0.012f), glow, false);
            if (!sequence) return;

            SignText(pc, "Sequence Title", "USB RECOVERY ORDER", new Vector3(0, y + 0.23f, 0.052f), 0, 0.016f, Color.white);
            string[] colors = { "BLUE", "RED", "GREEN" };
            Color[] swatches = { AssetStore.Hex("67B7FF"), AssetStore.Hex("FF7774"), AssetStore.Hex("83E5A1") };
            for (int i = 0; i < colors.Length; i++)
            {
                float sx = (i - 1) * 0.43f;
                SignText(pc, "Sequence Number", (i + 1).ToString(), new Vector3(sx, y + 0.035f, 0.052f), 0, 0.022f, swatches[i]);
                SignText(pc, "Sequence Color", colors[i], new Vector3(sx, y - 0.16f, 0.052f), 0, 0.014f, Color.white);
            }
        }

        static void Cabinet(Transform room)
        {
            var cabinet = Group(room, "Recovery Cabinet", new Vector3(5.38f, 0, 3.25f), -90);
            Box(cabinet, "Back", new Vector3(0, 0.91f, -0.31f), new Vector3(1.45f, 1.82f, 0.1f), metal);
            foreach (float x in new[] { -0.68f, 0.68f })
                Box(cabinet, "Side", new Vector3(x, 0.91f, 0), new Vector3(0.09f, 1.82f, 0.62f), metal);
            foreach (float y in new[] { 0.08f, 0.77f, 1.78f })
                Box(cabinet, "Shelf", new Vector3(0, y, 0), new Vector3(1.45f, 0.09f, 0.68f), metal);
            var hinge = Group(room, "CabinetDoor", cabinet.localPosition + cabinet.localRotation * new Vector3(0.64f, 0, 0.35f), -90);
            Box(hinge, "Cabinet Leaf", new Vector3(-0.64f, 0.91f, 0), new Vector3(1.27f, 1.66f, 0.07f), dado);
            Box(hinge, "Cabinet Handle", new Vector3(-1.12f, 1.05f, 0.065f), new Vector3(0.06f, 0.24f, 0.09f), trim, false);
            Box(hinge, "Cabinet Label", new Vector3(-0.64f, 1.36f, 0.045f), new Vector3(0.78f, 0.24f, 0.025f), paper, false);
            SignText(hinge, "Cabinet Text", "RECOVERY", new Vector3(-0.64f, 1.36f, 0.063f), 180, 0.021f, Color.black);
        }

        static void ScreenedBay(Transform root, Transform markers, string name, Vector3 screenCentre, float yaw)
        {
            var bay = Group(root, name + " Bay", screenCentre, yaw);
            Box(bay, "Screen", new Vector3(0, 1.05f, 0), new Vector3(2.8f, 2.1f, 0.16f), dado);
            Box(bay, "Return", new Vector3(-1.32f, 1.05f, 0.77f), new Vector3(0.16f, 2.1f, 1.7f), dado);
            Box(bay, "Screen Cap", new Vector3(0, 2.13f, 0), new Vector3(2.8f, 0.07f, 0.21f), trim, false);
            BaySign(bay, name, new Vector3(0, 1.62f, -0.09f), 0);
            Box(bay, "Edge Stripe", new Vector3(1.28f, 1.04f, -0.087f), new Vector3(0.06f, 1.92f, 0.015f), safety, false);
            var point = bay.localPosition + bay.localRotation * new Vector3(-0.45f, 0.02f, 0.82f);
            Marker(markers, name, point.x, point.y, point.z, yaw + 90);
        }

        static GameObject Lab()
        {
            var root = Room("Lab", 12, 10);
            var markers = root.Find("Markers");
            Wall(root, "North Wall", 0, 5, 12, 0);
            Wall(root, "South Wall", 0, -5, 12, 0);
            Wall(root, "East Wall", 6, 0, 10, 90);
            Wall(root, "West Wall South", -6, -1.44f, 7.12f, 90);
            Wall(root, "West Wall North", -6, 4.28f, 1.44f, 90);
            Door(root, "ExitDoor", -6, 2.84f, 90);
            Window(root, -5.87f, -2.85f, 90);
            Window(root, 5.87f, -0.5f, -90);

            foreach (float x in new[] { -3.25f, 3.25f })
                foreach (float z in new[] { -1.65f, 0.55f, 2.65f })
                {
                    Table(root, x, z, 1.95f, 0.8f, true);
                    Computer(root, x, z, false);
                }
            Table(root, 0, 3.66f, 2.35f, 0.95f, false);
            Computer(root, 0, 3.66f, true);
            Marker(markers, "Monitor", 0, 1.47f, 3.71f, 180);

            // Core places the pickup objects on the clear desk surfaces.
            Marker(markers, "Usb_Red", -3.91f, 0.83f, -1.85f, 180);
            Marker(markers, "Usb_Green", 3.91f, 0.83f, 0.35f, 180);
            Marker(markers, "Usb_Blue", -3.91f, 0.83f, 2.45f, 180);
            Cabinet(root);
            Marker(markers, "Cabinet", 4.98f, 1.05f, 3.25f, -90);
            Box(root, "Exit Plate", new Vector3(-5.86f, 2.45f, 2.84f), new Vector3(0.07f, 0.33f, 1.14f), trim, false);
            SignText(root, "Exit Label", "EXIT", new Vector3(-5.81f, 2.45f, 2.84f), -90, 0.034f, Color.white);
            Marker(markers, "ExitDoor", -5.85f, 1.05f, 2.84f, 90);

            ScreenedBay(root, markers, "Hide_1", new Vector3(-3.75f, 0, 3.47f), 0);
            ScreenedBay(root, markers, "Hide_2", new Vector3(3.75f, 0, -3.35f), 180);
            Marker(markers, "Spawn", 0, 0.02f, -3.95f);
            Marker(markers, "Patrol_1", -1.3f, 0.02f, -2.7f);
            Marker(markers, "Patrol_2", -1.3f, 0.02f, 1.8f, 90);
            Marker(markers, "Patrol_3", 1.3f, 0.02f, 1.8f, 180);
            Marker(markers, "Patrol_4", 1.3f, 0.02f, -2.7f, -90);
            foreach (float x in new[] { -3f, 3f })
                foreach (float z in new[] { -2.5f, 2.3f })
                    Fixture(root, x, z, 7f, 3.4f);
            PolishLab(root);
            return root.gameObject;
        }

        static void Building(Transform ground, string name, float x, float z)
        {
            var building = Group(ground, name, new Vector3(x, 0, z));
            Box(building, "Building", new Vector3(0, 3.05f, 0), new Vector3(11.5f, 6.1f, 8.2f), brick);
            Box(building, "Roof", new Vector3(0, 6.19f, 0), new Vector3(11.75f, 0.22f, 8.45f), trim);
            Box(building, "Storey Band", new Vector3(0, 3.05f, 4.11f), new Vector3(11.5f, 0.18f, 0.11f), wall, false);
            for (int i = -2; i <= 2; i++)
                foreach (float y in new[] { 1.75f, 4.55f })
                {
                    if (i == 0 && y < 2) continue;
                    Box(building, "Window Frame", new Vector3(i * 2.05f, y, 4.15f), new Vector3(1.44f, 1.35f, 0.17f), trim, false);
                    Box(building, "Window", new Vector3(i * 2.05f, y, 4.25f), new Vector3(1.27f, 1.18f, 0.04f), glass, false);
                    Box(building, "Mullion", new Vector3(i * 2.05f, y, 4.29f), new Vector3(0.055f, 1.2f, 0.025f), trim, false);
                }
            foreach (float side in new[] { -1f, 1f })
                foreach (float wz in new[] { -2.6f, 0, 2.6f })
                    foreach (float y in new[] { 1.75f, 4.55f })
                    {
                        Box(building, "Side Window Frame", new Vector3(side * 5.81f, y, wz), new Vector3(0.12f, 1.35f, 1.4f), trim, false);
                        Box(building, "Side Window", new Vector3(side * 5.88f, y, wz), new Vector3(0.03f, 1.18f, 1.23f), glass, false);
                    }
            Box(building, "Entrance", new Vector3(0, 1.3f, 4.22f), new Vector3(1.7f, 2.6f, 0.2f), wood, false);
            Box(building, "Awning", new Vector3(0, 2.75f, 4.64f), new Vector3(2.6f, 0.16f, 1.2f), trim);
            Box(building, "Building Sign", new Vector3(0, 3.48f, 4.22f), new Vector3(3.8f, 0.42f, 0.13f), trim, false);
            SignText(building, "Building Name", name.ToUpperInvariant(), new Vector3(0, 3.48f, 4.30f), 180, 0.039f, Color.white);
        }

        static void Car(Transform ground, float x, float z, Material paint)
        {
            var car = Group(ground, "Parked Car", new Vector3(x, 0, z));
            Box(car, "Body", new Vector3(0, 0.63f, 0), new Vector3(1.82f, 0.78f, 4.2f), paint);
            Box(car, "Cabin", new Vector3(0, 1.22f, -0.2f), new Vector3(1.46f, 0.58f, 2.05f), glass);
            Box(car, "Roof", new Vector3(0, 1.53f, -0.2f), new Vector3(1.52f, 0.1f, 1.92f), paint);
            foreach (float side in new[] { -1f, 1f })
                foreach (float axle in new[] { -1.34f, 1.34f })
                {
                    var wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    wheel.name = "Wheel";
                    wheel.transform.SetParent(car, false);
                    wheel.transform.localPosition = new Vector3(side * 0.86f, 0.33f, axle);
                    wheel.transform.localRotation = Quaternion.Euler(0, 0, 90);
                    wheel.transform.localScale = new Vector3(0.67f, 0.14f, 0.67f);
                    wheel.GetComponent<Renderer>().sharedMaterial = trim;
                }
            foreach (float side in new[] { -0.65f, 0.65f })
            {
                Box(car, "Headlamp", new Vector3(side, 0.73f, 2.11f), new Vector3(0.34f, 0.16f, 0.04f), paper, false);
                Box(car, "Tail Lamp", new Vector3(side, 0.73f, -2.11f), new Vector3(0.34f, 0.16f, 0.04f), bag, false);
            }
        }

        static void Tree(Transform ground, float x, float z)
        {
            var tree = Group(ground, "Campus Tree", new Vector3(x, 0, z));
            var trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            trunk.name = "Trunk";
            trunk.transform.SetParent(tree, false);
            trunk.transform.localPosition = new Vector3(0, 1.25f, 0);
            trunk.transform.localScale = new Vector3(0.42f, 1.25f, 0.42f);
            trunk.GetComponent<Renderer>().sharedMaterial = bark;
            foreach (var position in new[] { new Vector3(0, 3.5f, 0), new Vector3(-0.7f, 3f, 0.4f), new Vector3(0.7f, 3.1f, -0.45f) })
            {
                var crown = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                crown.name = "Canopy";
                crown.transform.SetParent(tree, false);
                crown.transform.localPosition = position;
                crown.transform.localScale = new Vector3(2.55f, 2.25f, 2.55f);
                crown.GetComponent<Renderer>().sharedMaterial = foliage;
                Object.DestroyImmediate(crown.GetComponent<Collider>());
            }
        }

        static void StreetLight(Transform ground, float x, float z)
        {
            var post = Group(ground, "Path Light", new Vector3(x, 0, z));
            Box(post, "Pole", new Vector3(0, 2.05f, 0), new Vector3(0.13f, 4.1f, 0.13f), metal);
            Box(post, "Base", new Vector3(0, 0.16f, 0), new Vector3(0.34f, 0.32f, 0.34f), trim);
            Box(post, "Lamp", new Vector3(0, 4.04f, 0), new Vector3(0.46f, 0.19f, 0.46f), lamp);
            var light = Group(post, "Light", new Vector3(0, 3.85f, 0)).gameObject.AddComponent<Light>();
            light.type = LightType.Spot;
            light.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            light.color = AssetStore.Hex("FFE6BE");
            light.range = 11f;
            light.spotAngle = 110f;
            light.innerSpotAngle = 75f;
            light.intensity = 17f;
        }

        static void GuardRoom(Transform ground)
        {
            var room = Group(ground, "Guard Room", new Vector3(8, 0, 10.7f));
            Box(room, "Building", new Vector3(0, 1.45f, 0), new Vector3(4.4f, 2.9f, 3.4f), wall);
            Box(room, "Roof", new Vector3(0, 2.97f, 0), new Vector3(4.7f, 0.2f, 3.7f), trim);
            Box(room, "Window Frame", new Vector3(0, 1.57f, -1.74f), new Vector3(1.76f, 1.04f, 0.1f), trim, false);
            Box(room, "Window Glass", new Vector3(0, 1.57f, -1.81f), new Vector3(1.54f, 0.84f, 0.03f), glass, false);
            Box(room, "Window Sill", new Vector3(0, 1.06f, -1.93f), new Vector3(1.82f, 0.14f, 0.4f), wood);
            Box(room, "Guard Room Sign", new Vector3(0, 2.48f, -1.79f), new Vector3(2.5f, 0.32f, 0.12f), trim, false);
            SignText(room, "Guard Room Label", "SECURITY", new Vector3(0, 2.48f, -1.86f), 0, 0.028f, Color.white);
            var light = Group(room, "Window Light", new Vector3(0, 2.65f, -2.65f)).gameObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = AssetStore.Hex("FFE2A6");
            light.range = 5;
            light.intensity = 2.5f;
        }

        static void MainGate(Transform ground)
        {
            Box(ground, "Gate Pier West", new Vector3(-1.92f, 1.5f, 14), new Vector3(0.54f, 3, 0.62f), brick);
            Box(ground, "Gate Pier East", new Vector3(1.92f, 1.5f, 14), new Vector3(0.54f, 3, 0.62f), brick);
            var hinge = Group(ground, "Gate", new Vector3(-1.65f, 0, 14), 180);
            // The gate swings inward with +90 degrees local yaw.
            Box(hinge, "Gate Collision", new Vector3(-1.65f, 1.32f, 0), new Vector3(3.28f, 2.64f, 0.12f), trim)
                .GetComponent<Renderer>().enabled = false;
            foreach (float y in new[] { 0.18f, 1.18f, 2.49f })
                Box(hinge, "Gate Rail", new Vector3(-1.65f, y, 0), new Vector3(3.28f, 0.11f, 0.16f), metal, false);
            for (int i = 0; i <= 12; i++)
                Box(hinge, "Gate Bar", new Vector3(-0.08f - i * 0.26f, 1.32f, 0), new Vector3(0.075f, 2.5f, 0.12f), metal, false);
            Box(hinge, "Gate Sign", new Vector3(-1.65f, 1.8f, 0.085f), new Vector3(1.76f, 0.43f, 0.06f), trim, false);
            SignText(hinge, "Main Gate Label", "MAIN GATE", new Vector3(-1.65f, 1.8f, 0.12f), 180, 0.027f, Color.white);
        }

        static Material NightSky()
        {
            var sky = new Material(Shader.Find("Skybox/Procedural"));
            sky.SetFloat("_SunSize", 0);
            sky.SetFloat("_Exposure", 0.12f);
            sky.SetColor("_SkyTint", AssetStore.Hex("253D68"));
            sky.SetColor("_GroundColor", AssetStore.Hex("182439"));
            return AssetStore.Save(sky, Art, "NightSky.mat");
        }

        static GameObject Ground()
        {
            var root = Environment("Ground");
            var markers = root.Find("Markers");
            var atmosphere = root.GetComponent<CampusAtmosphere>();
            atmosphere.skybox = NightSky();
            atmosphere.ambient = new Color(0.22f, 0.28f, 0.42f);
            atmosphere.fogDensity = 0.016f;

            Box(root, "Ground", new Vector3(0, -0.12f, 0), new Vector3(40, 0.24f, 35), grass);
            Box(root, "Main Path", new Vector3(0, 0.01f, -1.75f), new Vector3(6, 0.02f, 31.5f), path, false);
            Box(root, "Cross Path", new Vector3(0, 0.01f, 4.5f), new Vector3(36, 0.02f, 3.5f), path, false);
            Box(root, "Outside Road", new Vector3(0, 0.01f, 15.75f), new Vector3(40, 0.02f, 3.5f), asphalt, false);
            Box(root, "Parking", new Vector3(-12, 0.012f, 5.3f), new Vector3(10.4f, 0.024f, 7.8f), asphalt, false);
            for (int i = 0; i < 4; i++)
                Box(root, "Parking Line", new Vector3(-16.5f + i * 3, 0.028f, 5.3f), new Vector3(0.09f, 0.01f, 5.3f), paper, false);
            Car(root, -15, 5.3f, carPaint);
            Car(root, -9, 5.3f, bag);
            Building(root, "Academic Block", -12, -7.9f);
            Building(root, "Computer Science", 12, -7.9f);
            GuardRoom(root);

            foreach (float x in new[] { -17.5f, 17.5f })
                foreach (float z in new[] { -14.4f, 0, 11.8f })
                    Tree(root, x, z);
            foreach (float x in new[] { -8f, 8f })
            {
                Tree(root, x, -14.4f);
                Tree(root, x + Mathf.Sign(x) * 3, 0);
            }
            foreach (float x in new[] { -4.25f, 4.25f })
                foreach (float z in new[] { -11.5f, -1.5f, 9.4f })
                    StreetLight(root, x, z);
            Box(root, "South Boundary", new Vector3(0, 1.4f, -17.5f), new Vector3(40, 2.8f, 0.35f), brick);
            Box(root, "West Boundary", new Vector3(-20, 1.4f, 0), new Vector3(0.35f, 2.8f, 35), brick);
            Box(root, "East Boundary", new Vector3(20, 1.4f, 0), new Vector3(0.35f, 2.8f, 35), brick);
            foreach (float side in new[] { -1f, 1f })
                Box(root, "Gate Boundary", new Vector3(side * 11.095f, 1.4f, 14), new Vector3(17.81f, 2.8f, 0.35f), brick);
            // The playable street ends just past the victory marker.
            Box(root, "Street Edge", new Vector3(0, 1.5f, 17.5f), new Vector3(40, 3, 0.2f), trim)
                .GetComponent<Renderer>().enabled = false;
            OutsideStreet(root);
            MainGate(root);

            ScreenedBay(root, markers, "Hide_1", new Vector3(-6.2f, 0, 9.9f), -90);
            ScreenedBay(root, markers, "Hide_2", new Vector3(6.2f, 0, 2.0f), 90);
            Marker(markers, "Spawn", 0, 0.02f, -13.5f);
            Marker(markers, "GateKey", 8, 1.16f, 8.71f, 180);
            Marker(markers, "Gate", 0, 1.1f, 13.85f, 180);
            Marker(markers, "Exit", 0, 0.02f, 16f, 180);
            Marker(markers, "Hamza", 2.1f, 0.02f, 16.1f, 180);
            Marker(markers, "Patrol_1", -3.2f, 0.02f, 4.0f);
            Marker(markers, "Patrol_2", -3.2f, 0.02f, 11.5f, 90);
            Marker(markers, "Patrol_3", 3.2f, 0.02f, 11.5f, 180);
            Marker(markers, "Patrol_4", 3.2f, 0.02f, 4.0f, -90);
            var moon = Group(root, "Moonlight", Vector3.zero).gameObject.AddComponent<Light>();
            moon.type = LightType.Directional;
            moon.color = AssetStore.Hex("BFCFFF");
            moon.intensity = 0.32f;
            moon.transform.rotation = Quaternion.Euler(46, -35, 0);
            moon.shadows = LightShadows.Soft;
            PolishGround(root);
            return root.gameObject;
        }
    }
}
