using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace CampusLockdown.EditorTools
{
    /// <summary>Builds the shared humanoid: skeleton, avatar, slot renderers and the character prefab.</summary>
    public static partial class CharacterFactory
    {
        // Order matters: it is the bone index used by every mesh.
        public enum B
        {
            Hips, Spine, Chest, Neck, Head,
            LeftShoulder, LeftUpperArm, LeftLowerArm, LeftHand,
            RightShoulder, RightUpperArm, RightLowerArm, RightHand,
            LeftUpperLeg, LeftLowerLeg, LeftFoot,
            RightUpperLeg, RightLowerLeg, RightFoot
        }

        // World positions in the T-pose.
        static readonly (B bone, B parent, Vector3 at)[] Skeleton =
        {
            (B.Hips, B.Hips, new(0f, 0.96f, 0f)), (B.Spine, B.Hips, new(0f, 1.08f, 0f)),
            (B.Chest, B.Spine, new(0f, 1.24f, 0f)), (B.Neck, B.Chest, new(0f, 1.48f, 0f)),
            (B.Head, B.Neck, new(0f, 1.56f, 0f)),
            (B.LeftShoulder, B.Chest, new(-0.05f, 1.43f, 0f)), (B.LeftUpperArm, B.LeftShoulder, new(-0.19f, 1.42f, 0f)),
            (B.LeftLowerArm, B.LeftUpperArm, new(-0.46f, 1.42f, 0f)), (B.LeftHand, B.LeftLowerArm, new(-0.71f, 1.42f, 0f)),
            (B.RightShoulder, B.Chest, new(0.05f, 1.43f, 0f)), (B.RightUpperArm, B.RightShoulder, new(0.19f, 1.42f, 0f)),
            (B.RightLowerArm, B.RightUpperArm, new(0.46f, 1.42f, 0f)), (B.RightHand, B.RightLowerArm, new(0.71f, 1.42f, 0f)),
            (B.LeftUpperLeg, B.Hips, new(-0.095f, 0.94f, 0f)), (B.LeftLowerLeg, B.LeftUpperLeg, new(-0.095f, 0.52f, 0f)),
            (B.LeftFoot, B.LeftLowerLeg, new(-0.095f, 0.09f, 0f)),
            (B.RightUpperLeg, B.Hips, new(0.095f, 0.94f, 0f)), (B.RightLowerLeg, B.RightUpperLeg, new(0.095f, 0.52f, 0f)),
            (B.RightFoot, B.RightLowerLeg, new(0.095f, 0.09f, 0f)),
        };

        public static readonly string[] SlotNames = { "Skin", "Face", "Hair", "Beard", "Top", "Bottom", "Jeans", "Waistcoat", "Shoes" };

        public static Matrix4x4[] BindPoses() => Skeleton.Select(s => Matrix4x4.Translate(-s.at)).ToArray();

        /// <summary>Builds and saves Prefabs/Character.prefab wearing the default look.</summary>
        public static GameObject BuildPrefab()
        {
            var root = new GameObject("Character") { layer = ThirdPersonCamera.CharacterLayer };
            var bones = new Transform[Skeleton.Length];
            foreach (var (bone, parent, at) in Skeleton)
            {
                var t = new GameObject(bone.ToString()).transform;
                t.SetParent(bone == B.Hips ? root.transform : bones[(int)parent]);
                t.position = at;
                bones[(int)bone] = t;
            }

            var animator = root.AddComponent<Animator>();
            animator.avatar = AssetStore.Save(BuildAvatar(root), "Art/Meshes", "HumanoidAvatar.asset");
            animator.applyRootMotion = false;

            var look = DefaultLook();
            var rig = root.AddComponent<CharacterRig>();
            rig.slots = SlotNames.Select(name =>
            {
                var go = new GameObject(name) { layer = root.layer };
                go.transform.SetParent(root.transform);
                var renderer = go.AddComponent<SkinnedMeshRenderer>();
                renderer.bones = bones;
                renderer.rootBone = bones[(int)B.Hips];
                renderer.localBounds = new Bounds(Vector3.zero, new Vector3(2f, 2.4f, 1.6f));
                if (look.TryGetValue(name, out var part))
                {
                    renderer.sharedMesh = part.mesh;
                    renderer.sharedMaterials = part.materials;
                }
                return renderer;
            }).ToArray();

            Transform Point(string name, B bone, Vector3 at)
            {
                var t = new GameObject("Attach_" + name).transform;
                t.SetParent(bones[(int)bone]);
                t.position = at;
                return t;
            }
            rig.attachPoints = new[]
            {
                Point("Head", B.Head, HeadCentre),
                Point("Face", B.Head, new Vector3(0f, 1.66f, 0.108f)),
                Point("Wrist", B.LeftLowerArm, new Vector3(-0.675f, 1.42f, 0f)),
            };
            root.AddComponent<ProceduralAnimator>();
            return AssetStore.SavePrefab(root, "Prefabs", "Character");
        }

        // The temporary Majid look: off-white shalwar kameez, black waistcoat, short beard.
        static Dictionary<string, (Mesh mesh, Material[] materials)> DefaultLook()
        {
            Material M(string name, string hex, float smoothness = 0.1f) =>
                AssetStore.Material(name, AssetStore.Hex(hex), smoothness);
            var skin = M("Skin", "B98563", 0.25f);
            var hair = M("Hair", "15100D", 0.3f);
            var cloth = M("Cloth", "E4E0D4");
            var trim = M("Trim", "B9B3A2");
            var coat = M("Coat", "1B1B1F", 0.2f);
            var button = M("Button", "8C7A55", 0.6f);
            var leather = M("Leather", "3A2418", 0.4f);

            Mesh Keep(Mesh mesh, string name) => AssetStore.Save(mesh, "Art/Meshes", name + ".asset");
            return new()
            {
                ["Skin"] = (Keep(Skin(), "Skin"), new[] { skin }),
                ["Face"] = (Keep(Face(), "Face"), new[] { M("EyeWhite", "E9E6E0", 0.5f), hair, M("Lips", "8E5149", 0.3f) }),
                ["Hair"] = (Keep(HairSidePart(), "HairSidePart"), new[] { hair }),
                ["Beard"] = (Keep(BeardShort(), "BeardShort"), new[] { hair }),
                ["Top"] = (Keep(Kameez(), "Kameez"), new[] { cloth, trim }),
                ["Bottom"] = (Keep(Shalwar(), "Shalwar"), new[] { cloth }),
                ["Waistcoat"] = (Keep(WaistcoatClassic(), "WaistcoatClassic"), new[] { coat, button }),
                ["Shoes"] = (Keep(Chappals(), "Chappals"), new[] { leather }),
            };
        }

        static Avatar BuildAvatar(GameObject root)
        {
            var description = new HumanDescription
            {
                human = Skeleton.Select(s => new HumanBone
                {
                    boneName = s.bone.ToString(),
                    humanName = s.bone.ToString(),
                    limit = new HumanLimit { useDefaultValues = true }
                }).ToArray(),
                skeleton = root.GetComponentsInChildren<Transform>().Select(t => new SkeletonBone
                {
                    name = t.name, position = t.localPosition, rotation = t.localRotation, scale = t.localScale
                }).ToArray(),
                upperArmTwist = 0.5f, lowerArmTwist = 0.5f, upperLegTwist = 0.5f, lowerLegTwist = 0.5f,
                armStretch = 0.05f, legStretch = 0.05f
            };
            var avatar = AvatarBuilder.BuildHumanAvatar(root, description);
            if (!avatar.isValid || !avatar.isHuman) Debug.LogError("Generated humanoid avatar is invalid.");
            return avatar;
        }
    }
}
