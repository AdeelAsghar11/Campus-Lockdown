using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CampusLockdown.EditorTools
{
    public static partial class WorldBuilder
    {
        static Material safety, deskMat, keyboard, exitGreen, securityGlass, redCue, greenCue, blueCue;

        static bool IsLevelAnchor(string name) =>
            name == "Markers" || name == "Door" || name == "LabDoor" ||
            name == "ExitDoor" || name == "CabinetDoor" || name == "Gate" || name == "OfficeDoor" ||
            name == "LibraryDoor" || name == "Drawer";

        // Existing levels reference the prefab's marker and hinge objects directly.
        static void SaveEnvironment(GameObject generated, string name)
        {
            string path = $"{AssetStore.Root}/{Environments}/{name}.prefab";
            if (AssetDatabase.LoadAssetAtPath<GameObject>(path) == null)
            {
                AssetStore.SavePrefab(generated, Environments, name);
                return;
            }

            var existing = PrefabUtility.LoadPrefabContents(path);
            try
            {
                var from = generated.transform;
                var to = existing.transform;
                var sourceAtmosphere = from.GetComponent<CampusAtmosphere>();
                var targetAtmosphere = to.GetComponent<CampusAtmosphere>();
                targetAtmosphere.ambient = sourceAtmosphere.ambient;
                targetAtmosphere.fogColor = sourceAtmosphere.fogColor;
                targetAtmosphere.fogDensity = sourceAtmosphere.fogDensity;
                targetAtmosphere.skybox = sourceAtmosphere.skybox;

                for (int i = to.childCount - 1; i >= 0; i--)
                {
                    var child = to.GetChild(i);
                    if (!IsLevelAnchor(child.name) || from.Find(child.name) == null)
                        UnityEngine.Object.DestroyImmediate(child.gameObject);
                }

                while (from.childCount > 0)
                {
                    var source = from.GetChild(0);
                    var target = IsLevelAnchor(source.name) ? to.Find(source.name) : null;
                    if (target == null)
                    {
                        Adopt(source, to);
                        continue;
                    }
                    CopyPose(source, target);
                    if (source.name == "Markers")
                    {
                        for (int i = target.childCount - 1; i >= 0; i--)
                        {
                            var marker = target.GetChild(i);
                            var replacement = source.Find(marker.name);
                            if (replacement == null) UnityEngine.Object.DestroyImmediate(marker.gameObject);
                            else
                            {
                                CopyPose(replacement, marker);
                                UnityEngine.Object.DestroyImmediate(replacement.gameObject);
                            }
                        }
                    }
                    else
                    {
                        while (target.childCount > 0)
                            UnityEngine.Object.DestroyImmediate(target.GetChild(0).gameObject);
                    }
                    while (source.childCount > 0) Adopt(source.GetChild(0), target);
                    UnityEngine.Object.DestroyImmediate(source.gameObject);
                }
                PrefabUtility.SaveAsPrefabAsset(existing, path);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(existing);
                UnityEngine.Object.DestroyImmediate(generated);
            }
        }

        static void Adopt(Transform child, Transform parent)
        {
            child.SetParent(null, false);
            SceneManager.MoveGameObjectToScene(child.gameObject, parent.gameObject.scene);
            child.SetParent(parent, false);
        }

        static void CopyPose(Transform source, Transform target)
        {
            target.localPosition = source.localPosition;
            target.localRotation = source.localRotation;
            target.localScale = source.localScale;
        }

        static void PreparePolishMaterials()
        {
            var grain = Texture("SurfaceGrain", (x, y, n) => 0.82f + 0.18f * n);
            var terrazzo = Texture("TerrazzoSpeckle", (x, y, n) =>
                n > 0.96f ? 0.48f : n < 0.05f ? 1f : 0.85f + 0.13f * n);
            var timber = Texture("TimberGrain", (x, y, n) =>
                0.87f + 0.065f * Mathf.Sin(y * Mathf.PI / 7.9f + 0.8f * Mathf.Sin(x * Mathf.PI / 32f)) + 0.05f * n);
            var masonry = Texture("Masonry", (x, y, n) =>
                y % 32 < 2 || (x + (y / 32 % 2) * 32) % 64 < 2 ? 0.60f : 0.83f + 0.15f * n);
            var keys = Texture("KeyboardKeys", (x, y, n) =>
                x < 3 || x > 124 || y < 4 || y > 124 || x % 10 < 2 || y % 25 < 3 ? 0.22f : 0.57f);

            Surface(wall, grain, 6, 3, 0.12f);
            Surface(dado, grain, 6, 2, 0.19f);
            Surface(ceiling, grain, 6, 6, 0.1f);
            Surface(floor, terrazzo, 10, 8, 0.36f);
            Surface(wood, timber, 1, 2, 0.4f);
            Surface(path, terrazzo, 5, 24, 0.22f);
            Surface(asphalt, grain, 10, 8, 0.08f);
            Surface(grass, grain, 14, 14, 0.05f);
            Surface(brick, masonry, 8, 5, 0.13f);
            Surface(bag, grain, 2, 2, 0.06f);
            Surface(bagAlt, grain, 2, 2, 0.06f);

            safety = Material("SafetyOchre", "E1B65C");
            deskMat = Material("DeskMat", "344C58");
            keyboard = Material("KeyboardKeys", "B7C4C6");
            Surface(keyboard, keys, 1, 1, 0.1f);
            exitGreen = Material("ExitGreen", "257264", "143C30");
            securityGlass = Material("SecurityGlass", "74644F", "51381E");
            redCue = Material("USBMarkerRed", "B55047");
            greenCue = Material("USBMarkerGreen", "429C75");
            blueCue = Material("USBMarkerBlue", "4288C9");
        }

        static Texture2D Texture(string name, Func<int, int, float, float> pattern)
        {
            const int size = 128;
            string file = $"{AssetStore.Root}/{Art}/{name}.asset";
            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(file);
            bool isNew = texture == null;
            if (isNew) texture = new Texture2D(size, size, TextureFormat.RGBA32, true);
            texture.wrapMode = TextureWrapMode.Repeat;
            texture.filterMode = FilterMode.Trilinear;
            texture.anisoLevel = 4;
            var pixels = new Color32[size * size];
            var random = new System.Random(137);
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    byte value = (byte)Mathf.RoundToInt(Mathf.Clamp01(pattern(x, y, (float)random.NextDouble())) * 255);
                    pixels[y * size + x] = new Color32(value, value, value, 255);
                }
            texture.SetPixels32(pixels);
            texture.Apply(true);
            if (isNew) return AssetStore.Save(texture, Art, name + ".asset");
            EditorUtility.SetDirty(texture);
            return texture;
        }

        static void Surface(Material material, Texture2D texture, float x, float y, float smoothness)
        {
            material.SetTexture("_BaseMap", texture);
            material.SetTextureScale("_BaseMap", new Vector2(x, y));
            material.SetFloat("_Smoothness", smoothness);
            EditorUtility.SetDirty(material);
        }

        static void BaySign(Transform parent, string name, Vector3 position, float yaw)
        {
            var plate = Group(parent, name + " Marking", position, yaw);
            Box(plate, "Service Sign", Vector3.zero, new Vector3(1.27f, 0.27f, 0.035f), trim, false);
            SignText(plate, "Service Label", "SERVICE BAY", new Vector3(0, 0, -0.025f), 0, 0.021f, Color.white);
        }

        static void PolishClassroom(Transform room)
        {
            var details = Group(room, "Classroom Detail", Vector3.zero);
            Box(details, "Teacher Desk Blotter", new Vector3(0, 0.805f, 2.47f), new Vector3(0.78f, 0.01f, 0.52f), deskMat, false);
            Box(details, "Teacher Notebook", new Vector3(-0.72f, 0.835f, 2.67f), new Vector3(0.28f, 0.065f, 0.38f), bagAlt, false);
            Box(details, "Notebook Pages", new Vector3(-0.72f, 0.834f, 2.47f), new Vector3(0.26f, 0.044f, 0.016f), paper, false);
            Box(details, "Pen", new Vector3(0.43f, 0.817f, 2.42f), new Vector3(0.025f, 0.026f, 0.24f), safety, false);
            foreach (float x in new[] { -3f, 3f })
            {
                Box(details, "Exercise Book", new Vector3(x, 0.822f, -1.36f), new Vector3(0.30f, 0.044f, 0.23f), paper, false);
                Box(details, "Book Spine", new Vector3(x - 0.14f, 0.827f, -1.36f), new Vector3(0.025f, 0.05f, 0.23f), bagAlt, false);
            }
            Box(details, "Clock Frame", new Vector3(3.18f, 2.46f, 3.83f), new Vector3(1.03f, 0.37f, 0.08f), trim, false);
            SignText(details, "Clock Readout", "9:40 PM", new Vector3(3.18f, 2.46f, 3.78f), 0, 0.027f, AssetStore.Hex("E6DEC1"));
            var exit = Group(details, "Classroom Exit Sign", new Vector3(4.85f, 2.43f, 1.42f), 90);
            Box(exit, "Plate", Vector3.zero, new Vector3(1f, 0.30f, 0.07f), exitGreen, false);
            SignText(exit, "Exit Label", "EXIT", new Vector3(0, 0, -0.046f), 0, 0.031f, Color.white);
        }

        static void PolishCorridor(Transform room)
        {
            var detail = Group(room, "Corridor Detail", Vector3.zero);
            Box(detail, "Directory", new Vector3(-2.5f, 2.13f, 2.36f), new Vector3(2.4f, 0.42f, 0.07f), trim, false);
            SignText(detail, "Directory Label", "FACULTY BLOCK  >", new Vector3(-2.5f, 2.13f, 2.314f), 0, 0.036f, Color.white);
            foreach (float x in new[] { -9.95f, -8.95f })
                Box(detail, "Notice Pin", new Vector3(x, 1.94f, 2.19f), new Vector3(0.046f, 0.046f, 0.024f), safety, false);
            for (int i = 7; i <= 10; i++)
            {
                float x = 0.4f + (i - 7) * 0.62f;
                for (int row = 0; row < 3; row++)
                    Box(detail, "Locker Louver", new Vector3(x, 1.35f - row * 0.055f, 1.72f), new Vector3(0.24f, 0.017f, 0.018f), trim, false);
                if (i == 9)
                    Box(detail, "Locker Mark", new Vector3(x, 1.84f, 1.72f), new Vector3(0.31f, 0.045f, 0.017f), safety, false);
            }
        }

        static void PolishLab(Transform room)
        {
            var detail = Group(room, "Lab Detail", Vector3.zero);
            foreach (var entry in new[] { ("Usb_Red", redCue), ("Usb_Blue", blueCue), ("Usb_Green", greenCue) })
            {
                Vector3 at = room.Find("Markers/" + entry.Item1).localPosition;
                at.y = 0.806f;
                Box(detail, "Drive Rest", at, new Vector3(0.31f, 0.012f, 0.21f), deskMat, false);
                Box(detail, "Drive Rest Stripe", at + new Vector3(0, 0.009f, -0.087f), new Vector3(0.29f, 0.006f, 0.028f), entry.Item2, false);
            }
            var hinge = room.Find("CabinetDoor");
            Box(hinge, "Port Panel", new Vector3(-0.64f, 1.10f, 0.046f), new Vector3(0.42f, 0.12f, 0.03f), trim, false);
            foreach (float x in new[] { -0.75f, -0.64f, -0.53f })
                Box(hinge, "USB Port", new Vector3(x, 1.1f, 0.068f), new Vector3(0.078f, 0.035f, 0.012f), metal, false);
        }

        static void Bench(Transform root, float x, float z)
        {
            var bench = Group(root, "Campus Bench", new Vector3(x, 0, z));
            Box(bench, "Seat", new Vector3(0, 0.48f, 0), new Vector3(1.82f, 0.10f, 0.48f), wood);
            Box(bench, "Back", new Vector3(0, 0.82f, -0.20f), new Vector3(1.82f, 0.40f, 0.08f), wood);
            foreach (float side in new[] { -0.7f, 0.7f })
                Box(bench, "Support", new Vector3(side, 0.23f, 0), new Vector3(0.09f, 0.46f, 0.39f), metal);
        }

        static void OutsideStreet(Transform ground)
        {
            // The victory camera can see past the playable street boundary.
            var street = Group(ground, "Street Backdrop", Vector3.zero);
            Box(street, "Road", new Vector3(0, 0.01f, 19.5f), new Vector3(66, 0.02f, 4), asphalt, false);
            Box(street, "Far Sidewalk", new Vector3(0, 0.04f, 22.3f), new Vector3(66, 0.08f, 1.6f), path, false);
            Box(street, "Verge", new Vector3(0, -0.1f, 32.55f), new Vector3(66, 0.2f, 18.9f), grass, false);
            for (int i = -5; i <= 5; i++)
                Box(street, "Lane Marking", new Vector3(i * 4, 0.023f, 18.2f), new Vector3(1.4f, 0.004f, 0.075f), paper, false);
            Box(street, "Distant Boundary", new Vector3(0, 1.25f, 39), new Vector3(66, 2.5f, 0.4f), brick, false);
            Box(street, "West Building Silhouette", new Vector3(-16, 3, 39.5f), new Vector3(12, 6, 4), trim, false);
            Box(street, "East Building Silhouette", new Vector3(15, 4.1f, 40), new Vector3(10, 8.2f, 4), trim, false);
        }

        static void PolishGround(Transform ground)
        {
            var detail = Group(ground, "Ground Detail", Vector3.zero);
            foreach (float side in new[] { -1f, 1f })
            {
                Box(detail, "Path Edge", new Vector3(side * 3.05f, 0.019f, -1.75f), new Vector3(0.13f, 0.038f, 31.5f), tileJoint, false);
                Bench(detail, side * 9f, -1.6f);
            }
            for (float z = -14.5f; z < 14f; z += 3f)
                Box(detail, "Paving Joint", new Vector3(0, 0.023f, z), new Vector3(6, 0.006f, 0.028f), tileJoint, false);

            var booth = ground.Find("Guard Room");
            booth.Find("Window Glass").GetComponent<Renderer>().sharedMaterial = securityGlass;
            Box(booth, "Window Lamp Housing", new Vector3(0, 2.79f, -1.92f), new Vector3(0.38f, 0.12f, 0.25f), metal, false);
            Box(booth, "Window Lamp Diffuser", new Vector3(0, 2.71f, -1.92f), new Vector3(0.30f, 0.04f, 0.18f), lamp, false);
            Box(booth, "Key Tray", new Vector3(0, 1.137f, -1.99f), new Vector3(0.64f, 0.014f, 0.29f), deskMat, false);

            var sign = Group(detail, "Security Direction", new Vector3(3.95f, 0f, 3.2f));
            Box(sign, "Post", new Vector3(0, 0.93f, 0), new Vector3(0.1f, 1.86f, 0.1f), metal);
            Box(sign, "Direction Plate", new Vector3(0.4f, 1.72f, 0), new Vector3(1.52f, 0.35f, 0.07f), trim, false);
            SignText(sign, "Direction Label", "SECURITY  >", new Vector3(0.4f, 1.72f, -0.046f), 0, 0.026f, Color.white);
        }
    }
}
