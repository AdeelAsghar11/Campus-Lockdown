using UnityEngine;

namespace CampusLockdown.EditorTools
{
    /// <summary>
    /// The campus at night behind the main menu, modelled from photographs: the stone academic block with its glass
    /// top floor, and a red brick block with the campus sign. Seen from a camera looking along +Z.
    /// </summary>
    public static class CampusBackdrop
    {
        static Transform root;
        static Material stone, grey, brick, frame, glass, lit, roof, lawn, paving, trunk, leaves, lamp, moon;

        public static void Build()
        {
            root = new GameObject("Campus").transform;
            stone = M("Stone", "8E877C");
            grey = M("PortalGrey", "565C66", 0.2f);
            brick = M("MenuBrick", "7A3A2C");
            frame = M("WindowFrame", "A9A7A0");
            glass = M("NightWindow", "14233A", 0.85f);
            lit = M("LitWindow", "E6B466", 0.2f, 0.9f);
            roof = M("RoofMetal", "3A4A63", 0.6f);
            lawn = M("NightLawn", "17241A");
            paving = M("NightPaving", "3C3F47", 0.25f);
            trunk = M("Trunk", "2A1F17");
            leaves = M("NightLeaves", "1C3322");
            lamp = M("LampGlow", "FFD9A0", 0f, 1.6f);
            moon = M("Moon", "DDE6FF", 0f, 1.2f);

            Box("Lawn", new Vector3(0f, -0.16f, 20f), new Vector3(90f, 0.1f, 70f), lawn);
            Box("Path", new Vector3(-1.2f, -0.1f, 8f), new Vector3(3.4f, 0.02f, 20f), paving);
            Box("Forecourt", new Vector3(-1.2f, -0.09f, 17f), new Vector3(11f, 0.02f, 5f), paving);

            AcademicBlock(2f, 21f);
            BrickBlock(10.8f, 14f);

            foreach (var (x, z) in new[] { (-7f, 14f), (-5.4f, 17.5f), (4.6f, 16.5f), (6.4f, 12f), (-9.5f, 10f) }) Tree(x, z);
            foreach (var (x, z) in new[] { (-3.3f, 6f), (-3.3f, 13f), (3.4f, 13f), (0.9f, 18f) }) Lamp(x, z);

            Ball("Moon", new Vector3(13f, 13f, 37f), 1.6f, moon);
            var random = new System.Random(7);   // the same sky on every rebuild
            for (int i = 0; i < 90; i++)
                Box("Star", new Vector3((float)random.NextDouble() * 80f - 40f, 9f + (float)random.NextDouble() * 16f, 45f),
                    Vector3.one * (0.05f + (float)random.NextDouble() * 0.05f), moon);
        }

        // Three floors of pale stone, a grey entrance portal, and a glass top floor under a wide roof.
        static void AcademicBlock(float centre, float face)
        {
            const float width = 21f, floor = 2.05f;
            float portal = -1.6f;
            Box("Block", new Vector3(centre, floor * 1.5f, face + 2f), new Vector3(width, floor * 3f, 4f), stone);
            Box("Parapet", new Vector3(centre, floor * 3f + 0.15f, face + 2f), new Vector3(width + 0.3f, 0.3f, 4.3f), frame);

            for (int level = 0; level < 3; level++)
                for (int bay = 0; bay < 14; bay++)
                {
                    float x = centre - width / 2f + 0.95f + bay * 1.47f;
                    if (Mathf.Abs(x - portal) < 3f) continue;
                    Window(new Vector3(x, level * floor + 1.15f, face), new Vector2(1.05f, 0.9f), (bay * 7 + level * 3) % 5 == 0);
                }

            Box("Portal", new Vector3(portal, 3.35f, face - 0.45f), new Vector3(5f, 6.7f, 1f), grey);
            Box("PortalCap", new Vector3(portal, 6.8f, face - 0.5f), new Vector3(5.4f, 0.25f, 1.2f), frame);
            for (int i = 0; i < 4; i++)
            {
                float x = portal - 1.2f + i * 0.8f;
                Window(new Vector3(x, 4.5f, face - 0.95f), new Vector2(0.72f, 1.3f), false);
                Window(new Vector3(x, 1.35f, face - 0.95f), new Vector2(0.72f, 2.1f), true);   // the lit doors
            }
            for (int step = 0; step < 4; step++)
                Box("Step", new Vector3(portal, -0.04f + step * 0.11f, face - 2.3f + step * 0.32f),
                    new Vector3(6.4f - step * 0.3f, 0.11f, 0.9f), frame);

            float top = floor * 3f + 1.05f;
            Box("TopFloor", new Vector3(portal, top, face + 1f), new Vector3(8.4f, 1.5f, 2.6f), glass);
            for (int i = 0; i <= 8; i++)
                Box("Mullion", new Vector3(portal - 4.2f + i * 1.05f, top, face - 0.32f), new Vector3(0.07f, 1.5f, 0.05f), frame);
            // the roof's gentle wave
            Box("Roof", new Vector3(portal - 2.5f, top + 0.95f, face + 0.6f), new Vector3(5.2f, 0.18f, 3.6f), roof, 4f);
            Box("Roof", new Vector3(portal + 2.5f, top + 0.95f, face + 0.6f), new Vector3(5.2f, 0.18f, 3.6f), roof, -4f);
        }

        static void BrickBlock(float centre, float face)
        {
            Box("Brick", new Vector3(centre, 2.9f, face + 2f), new Vector3(6.6f, 5.8f, 4f), brick);
            Box("BrickCornice", new Vector3(centre, 5.9f, face + 2f), new Vector3(6.8f, 0.22f, 4.2f), stone);
            for (int level = 0; level < 2; level++)
                for (int bay = 0; bay < 4; bay++)
                    Window(new Vector3(centre - 2.4f + bay * 1.6f, 1.2f + level * 2f, face), new Vector2(0.85f, 1f),
                        level == 1 && bay == 2);

            var sign = new GameObject("Sign", typeof(MeshRenderer), typeof(TextMesh));
            sign.transform.SetParent(root);
            sign.transform.position = new Vector3(centre - 2.2f, 4.8f, face - 0.06f);
            var text = sign.GetComponent<TextMesh>();
            text.font = UiKit.Font;
            text.text = "COMSATS\nUNIVERSITY\nWah Campus";
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.fontSize = 90;
            text.characterSize = 0.031f;
            text.color = new Color(0.93f, 0.92f, 0.88f);
            sign.GetComponent<MeshRenderer>().sharedMaterial = UiKit.Font.material;
        }

        static void Window(Vector3 at, Vector2 size, bool on)
        {
            Box("Frame", at + new Vector3(0f, 0f, -0.02f), new Vector3(size.x + 0.12f, size.y + 0.12f, 0.04f), frame);
            Box("Pane", at + new Vector3(0f, 0f, -0.05f), new Vector3(size.x, size.y, 0.03f), on ? lit : glass);
        }

        static void Tree(float x, float z)
        {
            Box("Trunk", new Vector3(x, 0.8f, z), new Vector3(0.22f, 1.8f, 0.22f), trunk);
            Ball("Crown", new Vector3(x, 2.2f, z), 1.7f, leaves);
            Ball("Crown", new Vector3(x - 0.5f, 1.9f, z - 0.2f), 1.1f, leaves);
            Ball("Crown", new Vector3(x + 0.55f, 2f, z + 0.1f), 1.2f, leaves);
        }

        static void Lamp(float x, float z)
        {
            Box("Post", new Vector3(x, 1.25f, z), new Vector3(0.09f, 2.7f, 0.09f), grey);
            Ball("Glow", new Vector3(x, 2.68f, z), 0.24f, lamp);
            var light = new GameObject("LampLight").AddComponent<Light>();
            light.transform.SetParent(root);
            light.transform.position = new Vector3(x, 2.5f, z - 0.2f);
            light.type = LightType.Point;
            light.color = AssetStore.Hex("FFC987");
            light.range = 6f;
            light.intensity = 4f;
        }

        static Material M(string name, string hex, float smoothness = 0.08f, float glow = 0f) =>
            AssetStore.Material(name, AssetStore.Hex(hex), smoothness, glow > 0f ? AssetStore.Hex(hex) * glow : null);

        static void Box(string name, Vector3 at, Vector3 size, Material material, float roll = 0f) =>
            Shape(PrimitiveType.Cube, name, at, size, material).rotation = Quaternion.Euler(0f, 0f, roll);

        static void Ball(string name, Vector3 at, float diameter, Material material) =>
            Shape(PrimitiveType.Sphere, name, at, Vector3.one * diameter, material);

        static Transform Shape(PrimitiveType type, string name, Vector3 at, Vector3 size, Material material)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            Object.DestroyImmediate(go.GetComponent<Collider>());
            go.transform.SetParent(root);
            go.transform.position = at;
            go.transform.localScale = size;
            go.GetComponent<Renderer>().sharedMaterial = material;
            return go.transform;
        }
    }
}
