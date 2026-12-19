using UnityEditor;
using UnityEngine;

namespace CampusLockdown.EditorTools
{
    /// <summary>Her, seen only in the memory: the shared body with long hair, a dupatta and her own colours.</summary>
    public static partial class CharacterFactory
    {
        public static GameObject BuildVisitor(GameObject character)
        {
            var her = (GameObject)PrefabUtility.InstantiatePrefab(character);
            her.name = "Visitor";
            her.transform.localScale = Vector3.one * 0.95f;
            var rig = her.GetComponent<CharacterRig>();

            var hair = rig.Slot("Hair");
            hair.sharedMesh = AssetStore.Save(HairAndDupatta(), "Art/Meshes", "HerHair.asset");
            hair.sharedMaterials = new[] { M("HerHair", "1B120E", 0.35f), M("HerDupatta", "B4546E") };
            rig.Slot("Beard").sharedMesh = null;
            rig.Slot("Waistcoat").sharedMesh = null;
            rig.Slot("Top").sharedMaterials = new[] { M("HerKameez", "3F7D7A"), M("HerTrim", "5E9C96") };
            rig.Slot("Bottom").sharedMaterials = new[] { M("HerShalwar", "E4D6C0") };

            rig.Slot("Face").sharedMesh = AssetStore.Save(Face(0.5f), "Art/Meshes", "HerFace.asset");   // finer brows
            var face = rig.Slot("Face").sharedMaterials;
            face[2] = M("HerLips", "A8485A", 0.35f);
            rig.Slot("Face").sharedMaterials = face;

            her.GetComponent<ProceduralAnimator>().sitting = true;
            return AssetStore.SavePrefab(her, "Prefabs", "Visitor");
        }

        static Mesh HairAndDupatta()
        {
            var m = new MeshBuilder().Bone((int)B.Head);
            m.Ellipsoid(HeadCentre, HeadRadii * 1.07f, 72, 24,
                latFrom: lon => Along(lon, (0f, 41f), (35f, 33f), (60f, 8f), (80f, -45f), (110f, -60f), (180f, -60f)));

            // hair and cloth below the neck go with the chest, above it with the head
            m.Skin = v => MeshBuilder.Blend((int)B.Chest, (int)B.Head, Mathf.InverseLerp(1.42f, 1.58f, v.y));
            m.Loft(new[]
            {
                new Ring(0, 1.63f, -0.05f, 0.09f, 0.052f), new Ring(0, 1.52f, -0.07f, 0.095f, 0.042f),
                new Ring(0, 1.38f, -0.1f, 0.085f, 0.028f), new Ring(0, 1.29f, -0.11f, 0.04f, 0.012f),
            });

            m.Sub(1).Bone((int)B.Head);
            m.Ellipsoid(HeadCentre + new Vector3(0f, 0.006f, -0.006f), HeadRadii * 1.16f, 72, 16,
                latFrom: lon => Along(lon, (0f, 56f), (35f, 47f), (65f, 8f), (95f, -30f), (180f, -38f)));
            // the fall of the dupatta over her shoulders, open in front
            m.Skin = v => MeshBuilder.Blend((int)B.Chest, (int)B.Head, Mathf.InverseLerp(1.42f, 1.6f, v.y));
            m.Loft(new[]
            {
                new Ring(0, 1.6f, -0.012f, 0.108f, 0.118f), new Ring(0, 1.51f, -0.025f, 0.125f, 0.12f),
                new Ring(0, 1.43f, -0.02f, 0.215f, 0.135f), new Ring(0, 1.3f, -0.035f, 0.21f, 0.14f),
            }, 32, false, false, y => Mathf.Lerp(0.15f, 0.08f, Mathf.InverseLerp(1.3f, 1.6f, y)));
            return Finish(m);
        }
    }
}
