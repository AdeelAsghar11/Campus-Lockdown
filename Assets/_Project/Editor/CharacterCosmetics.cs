using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace CampusLockdown.EditorTools
{
    /// <summary>Every selectable hairstyle, garment, accessory and colour, written to Resources/Cosmetics.</summary>
    public static partial class CharacterFactory
    {
        static readonly Vector3 FacePoint = new(0f, 1.66f, 0.108f);
        static readonly Vector3 WristPoint = new(-0.675f, 1.42f, 0f);

        static Material M(string name, string hex, float smoothness = 0.1f) =>
            AssetStore.Material(name, AssetStore.Hex(hex), smoothness);

        public static void BuildCosmetics()
        {
            var hair = M("Hair", "15100D", 0.3f);
            var cloth = M("Cloth", "E4E0D4");
            var trim = M("Trim", "B9B3A2");
            var coat = M("Coat", "1B1B1F", 0.2f);
            var button = M("Button", "8C7A55", 0.6f);
            var leather = M("Leather", "3A2418", 0.4f);
            var denim = M("Denim", "2E4466", 0.15f);
            var sneaker = M("Sneaker", "D8D8DC", 0.3f);

            CosmeticDefinition.Part Part(string slot, Mesh mesh = null, string name = null, params Material[] materials) => new()
            {
                slot = slot,
                mesh = mesh == null ? null : AssetStore.Save(mesh, "Art/Meshes", name + ".asset"),
                materials = materials
            };

            var order = new Dictionary<CosmeticCategory, int>();
            CosmeticDefinition Define(CosmeticCategory category, string title, params CosmeticDefinition.Part[] parts)
            {
                order.TryGetValue(category, out int index);
                order[category] = index + 1;
                var item = ScriptableObject.CreateInstance<CosmeticDefinition>();
                item.category = category;
                item.title = title;
                item.order = index;
                item.parts = parts;
                return AssetStore.Save(item, "Resources/Cosmetics", $"{category}_{title.Replace(" ", "")}.asset");
            }

            // Outfits
            var kameez = Part("Top", Kameez(), "Kameez", cloth, trim);
            var shalwar = Part("Bottom", Shalwar(), "Shalwar", cloth);
            var chappals = Part("Shoes", Chappals(), "Chappals", leather);
            var jeans = Part("Jeans", Jeans(), "Jeans", denim);
            var sneakers = chappals;
            sneakers.materials = new[] { sneaker };
            Define(CosmeticCategory.Outfit, "Shalwar kameez", kameez, shalwar, Part("Jeans"), chappals);
            Define(CosmeticCategory.Outfit, "Kurta and jeans", kameez, Part("Bottom"), jeans, chappals);
            Define(CosmeticCategory.Outfit, "Shirt and jeans", Part("Top", Shirt(), "Shirt", cloth, trim), Part("Bottom"), jeans, sneakers);

            // Waistcoats
            Define(CosmeticCategory.Waistcoat, "V-neck", Part("Waistcoat", WaistcoatClassic(), "WaistcoatClassic", coat, button));
            Define(CosmeticCategory.Waistcoat, "High collar", Part("Waistcoat", WaistcoatHighCollar(), "WaistcoatHighCollar", coat, button));
            Define(CosmeticCategory.Waistcoat, "None", Part("Waistcoat"));

            // Hair and beard
            Define(CosmeticCategory.Hair, "Side part", Part("Hair", HairSidePart(), "HairSidePart", hair));
            Define(CosmeticCategory.Hair, "Short crop", Part("Hair", HairCrop(), "HairCrop", hair));
            Define(CosmeticCategory.Hair, "Swept back", Part("Hair", HairSweptBack(), "HairSweptBack", hair));
            Define(CosmeticCategory.Hair, "Curly", Part("Hair", HairCurly(), "HairCurly", hair));
            Define(CosmeticCategory.Beard, "Short beard", Part("Beard", BeardShort(), "BeardShort", hair));
            Define(CosmeticCategory.Beard, "Full beard", Part("Beard", BeardFull(), "BeardFull", hair));
            Define(CosmeticCategory.Beard, "Moustache", Part("Beard", MoustacheOnly(), "Moustache", hair));
            Define(CosmeticCategory.Beard, "Clean shaven", Part("Beard"));

            // Colours. The first of each matches the material's own colour.
            void Colours(CosmeticCategory category, Material target, params (string title, string hex)[] options)
            {
                foreach (var (title, hex) in options)
                {
                    var item = Define(category, title);
                    item.tinted = target;
                    item.colour = AssetStore.Hex(hex);
                    UnityEditor.EditorUtility.SetDirty(item);
                }
            }
            Colours(CosmeticCategory.OutfitColour, cloth, ("Off white", "E4E0D4"), ("Navy", "24324F"), ("Black", "222226"),
                ("Sky blue", "8FB4CC"), ("Olive", "6B6B45"), ("Maroon", "5E2430"));
            Colours(CosmeticCategory.WaistcoatColour, coat, ("Black", "1B1B1F"), ("Navy", "1F2A48"), ("Maroon", "4A1C24"),
                ("Olive", "454529"), ("Tan", "9A7B55"), ("Grey", "55575C"));
            Colours(CosmeticCategory.HairColour, hair, ("Black", "15100D"), ("Dark brown", "3B2414"), ("Brown", "6B4A2B"),
                ("Grey", "7C7A78"));

            // Accessories
            void Accessory(CosmeticCategory category, string title, string point, Vector3 origin, Mesh mesh, params Material[] materials)
            {
                var item = Define(category, title);
                item.attachPoint = point;
                item.accessory = null;
                if (mesh != null)
                {
                    mesh.vertices = mesh.vertices.Select(v => v - origin).ToArray();
                    mesh.RecalculateBounds();
                    string file = $"{category}_{title.Replace(" ", "")}";
                    var go = new GameObject(file, typeof(MeshFilter), typeof(MeshRenderer)) { layer = ThirdPersonCamera.CharacterLayer };
                    go.GetComponent<MeshFilter>().sharedMesh = AssetStore.Save(mesh, "Art/Meshes", file + ".asset");
                    go.GetComponent<MeshRenderer>().sharedMaterials = materials;
                    item.accessory = AssetStore.SavePrefab(go, "Prefabs/Cosmetics", file);
                }
                UnityEditor.EditorUtility.SetDirty(item);
            }
            var frame = M("Frame", "101012", 0.5f);
            var gold = M("Gold", "C9A44C", 0.7f);
            var silver = M("Silver", "C8CCD2", 0.8f);
            var lens = M("Lens", "0A0D12", 0.9f);
            var dial = M("Dial", "16324A", 0.8f);
            var topi = M("Topi", "E9E6DC");
            var wool = M("Wool", "8A7256");

            Accessory(CosmeticCategory.Eyewear, "None", "Face", FacePoint, null);
            Accessory(CosmeticCategory.Eyewear, "Round glasses", "Face", FacePoint, Glasses(0.021f, 0.019f, 1f, false), gold);
            Accessory(CosmeticCategory.Eyewear, "Square glasses", "Face", FacePoint, Glasses(0.025f, 0.016f, 0.4f, false), frame);
            Accessory(CosmeticCategory.Eyewear, "Sunglasses", "Face", FacePoint, Glasses(0.026f, 0.018f, 0.6f, true), frame, lens);
            Accessory(CosmeticCategory.Headwear, "None", "Head", HeadCentre, null);
            Accessory(CosmeticCategory.Headwear, "Prayer cap", "Head", HeadCentre, PrayerCap(), topi);
            Accessory(CosmeticCategory.Headwear, "Pakol", "Head", HeadCentre, Pakol(), wool);
            Accessory(CosmeticCategory.Watch, "None", "Wrist", WristPoint, null);
            Accessory(CosmeticCategory.Watch, "Silver watch", "Wrist", WristPoint, Watch(), silver, dial);
            Accessory(CosmeticCategory.Watch, "Black and gold", "Wrist", WristPoint, Watch(), frame, gold);
        }

        public static Mesh HairCrop()
        {
            var m = new MeshBuilder().Bone((int)B.Head);
            m.Ellipsoid(HeadCentre, HeadRadii * 1.035f, 48, 14, latFrom: lon => Hairline(lon, 42f, 14f, -20f));
            return Finish(m);
        }

        public static Mesh HairSweptBack()
        {
            var m = new MeshBuilder().Bone((int)B.Head);
            m.Ellipsoid(HeadCentre, HeadRadii * 1.09f, 48, 16, latFrom: lon => Hairline(lon, 40f, -2f, -45f));
            m.Ellipsoid(new Vector3(0f, 1.742f, 0.04f), new Vector3(0.068f, 0.04f, 0.068f), 24, 12);
            return Finish(m);
        }

        public static Mesh HairCurly()
        {
            var m = new MeshBuilder().Bone((int)B.Head);
            m.Ellipsoid(HeadCentre, HeadRadii * 1.05f, 48, 14, latFrom: lon => Hairline(lon, 38f, 8f, -30f));
            for (int row = 0; row < 6; row++)
            for (int i = 0; i < 18; i++)
            {
                float lat = -20f + row * 20f, lon = -180f + i * 20f + row % 2 * 10f;
                if (lat < Hairline(lon, 38f, 8f, -30f) + 4f) continue;
                Vector3 direction = Quaternion.Euler(-lat, lon, 0f) * Vector3.forward;
                m.Ellipsoid(HeadCentre + Vector3.Scale(HeadRadii * 1.08f, direction), Vector3.one * 0.019f, 8, 6);
            }
            return Finish(m);
        }

        public static Mesh BeardFull()
        {
            var m = new MeshBuilder().Bone((int)B.Head);
            // taller than the head, so it reaches below the chin
            m.Ellipsoid(HeadCentre, Vector3.Scale(HeadRadii, new Vector3(1.07f, 1.2f, 1.07f)), 40, 14, -100f, 100f,
                latTo: lon => Mathf.Lerp(-29f, 5f, Mathf.SmoothStep(0, 1, (Mathf.Abs(lon) - 35f) / 55f)));
            Moustache(m, 1.5f);
            return Finish(m);
        }

        public static Mesh MoustacheOnly()
        {
            var m = new MeshBuilder().Bone((int)B.Head);
            Moustache(m, 1.25f);
            return Finish(m);
        }

        /// <summary>Hip-length shirt, worn over jeans.</summary>
        public static Mesh Shirt() => Tunic(new Ring(0, 0.84f, 0, 0.18f, 0.13f), new Ring(0, 0.9f, 0, 0.172f, 0.124f));

        public static Mesh Jeans()
        {
            var m = new MeshBuilder();
            m.Skin = v => MeshBuilder.Blend((int)B.Hips, (int)B.Spine, Mathf.InverseLerp(0.98f, 1.1f, v.y));
            m.Loft(new[] { new Ring(0, 0.86f, 0, 0.1f, 0.07f), new Ring(0, 0.93f, 0, 0.15f, 0.098f), new Ring(0, 1.0f, 0, 0.14f, 0.092f) });
            m.Skin = Leg;
            foreach (float s in new[] { -1f, 1f })
                m.Loft(new[]
                {
                    new Ring(s * 0.082f, 0.96f, 0, 0.07f, 0.074f), new Ring(s * 0.09f, 0.78f, 0, 0.06f, 0.063f),
                    new Ring(s * 0.095f, 0.52f, 0, 0.049f, 0.052f), new Ring(s * 0.095f, 0.34f, 0, 0.047f, 0.049f),
                    new Ring(s * 0.095f, 0.1f, 0, 0.044f, 0.046f),
                }, 18);
            return Finish(m);
        }

        static Mesh Glasses(float width, float height, float roundness, bool lenses)
        {
            var m = new MeshBuilder();
            const float y = 1.66f, z = 0.114f, wire = 0.0022f;
            float centre = width + 0.009f;
            float Curve(float c) => Mathf.Sign(c) * Mathf.Pow(Mathf.Abs(c), roundness);   // below 1 squares off
            Ring[] Wire(params Vector3[] path) => path.Select(p => new Ring(p.x, p.y, p.z, wire, wire)).ToArray();

            foreach (float s in new[] { -1f, 1f })
            {
                m.Sub(0).Loft(Wire(Enumerable.Range(0, 25).Select(i => i * Mathf.PI / 12f)
                    .Select(t => new Vector3(s * centre + width * Curve(Mathf.Cos(t)), y + height * Curve(Mathf.Sin(t)), z))
                    .ToArray()), 8, false, false);
                m.Loft(Wire(new Vector3(s * (centre + width), y + 0.004f, z), new Vector3(s * 0.098f, y + 0.004f, 0.07f),
                    new Vector3(s * 0.104f, y - 0.004f, -0.004f)), 6);
                if (lenses) m.Sub(1).Ellipsoid(new Vector3(s * centre, y, z), new Vector3(width, height, 0.002f), 20, 10);
            }
            m.Sub(0).Loft(Wire(new Vector3(-0.01f, y + 0.006f, z), new Vector3(0f, y + 0.012f, z + 0.004f),
                new Vector3(0.01f, y + 0.006f, z)), 6);
            return m.Build();
        }

        static Mesh PrayerCap()
        {
            var m = new MeshBuilder();
            // roomier than the head so that no hairstyle pokes through
            m.Ellipsoid(HeadCentre + new Vector3(0f, 0.018f, 0.006f), Vector3.Scale(HeadRadii, new Vector3(1.28f, 1.18f, 1.28f)),
                40, 10, latFrom: lon => Mathf.Lerp(32f, 14f, Mathf.Abs(lon) / 180f));
            return m.Build();
        }

        static Mesh Pakol()
        {
            var m = new MeshBuilder();
            m.Loft(new[]
            {
                new Ring(0, 1.692f, 0, 0.097f, 0.114f), new Ring(0, 1.708f, 0, 0.115f, 0.134f),
                new Ring(0, 1.724f, 0, 0.106f, 0.125f), new Ring(0, 1.74f, 0, 0.121f, 0.14f),
                new Ring(0, 1.778f, 0, 0.116f, 0.134f), new Ring(0, 1.804f, 0, 0.078f, 0.092f),
            }, 32, false, true);
            return m.Build();
        }

        static Mesh Watch()
        {
            var m = new MeshBuilder();
            m.Loft(new[] { new Ring(-0.686f, 1.42f, 0, 0.039f, 0.042f), new Ring(-0.664f, 1.42f, 0, 0.039f, 0.042f) }, 24, false, false);
            m.Sub(0).Ellipsoid(new Vector3(-0.675f, 1.459f, 0f), new Vector3(0.021f, 0.006f, 0.021f), 20, 8);
            m.Sub(1).Ellipsoid(new Vector3(-0.675f, 1.4645f, 0f), new Vector3(0.016f, 0.0025f, 0.016f), 20, 6);
            return m.Build();
        }
    }
}
