using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace CampusLockdown.EditorTools
{
    /// <summary>Body and garment shapes of the default look. Metres, T-pose, facing +Z.</summary>
    public static partial class CharacterFactory
    {
        public static readonly Vector3 HeadCentre = new(0f, 1.645f, 0.005f);
        static readonly Vector3 HeadRadii = new(0.092f, 0.118f, 0.105f);

        static BoneWeight Torso(Vector3 v)
        {
            if (v.y < 0.96f)
            {
                // Long shirts follow the legs partly, weighted to the leg on the same side.
                float follow = Mathf.Clamp01((0.96f - v.y) / 0.32f) * Mathf.Clamp01(Mathf.Abs(v.x) / 0.07f) * 0.8f;
                return MeshBuilder.Blend((int)B.Hips, (int)(v.x < 0 ? B.LeftUpperLeg : B.RightUpperLeg), follow);
            }
            if (v.y < 1.08f) return MeshBuilder.Blend((int)B.Hips, (int)B.Spine, Mathf.InverseLerp(0.96f, 1.08f, v.y));
            return MeshBuilder.Blend((int)B.Spine, (int)B.Chest, Mathf.InverseLerp(1.08f, 1.28f, v.y));
        }

        static BoneWeight Arm(Vector3 v)
        {
            bool left = v.x < 0f;
            float x = Mathf.Abs(v.x);
            int upper = (int)(left ? B.LeftUpperArm : B.RightUpperArm), lower = (int)(left ? B.LeftLowerArm : B.RightLowerArm);
            if (x < 0.25f) return MeshBuilder.Blend((int)B.Chest, upper, Mathf.InverseLerp(0.12f, 0.24f, x));
            return MeshBuilder.Blend(upper, lower, Mathf.InverseLerp(0.41f, 0.51f, x));
        }

        static BoneWeight Leg(Vector3 v)
        {
            bool left = v.x < 0f;
            int upper = (int)(left ? B.LeftUpperLeg : B.RightUpperLeg), lower = (int)(left ? B.LeftLowerLeg : B.RightLowerLeg);
            if (v.y > 0.82f) return MeshBuilder.Blend(upper, (int)B.Hips, Mathf.InverseLerp(0.82f, 0.98f, v.y));
            return MeshBuilder.Blend(lower, upper, Mathf.InverseLerp(0.45f, 0.59f, v.y));
        }

        static BoneWeight Foot(Vector3 v) => new() { boneIndex0 = (int)(v.x < 0 ? B.LeftFoot : B.RightFoot), weight0 = 1f };

        static Mesh Finish(MeshBuilder builder) => builder.Build(BindPoses());

        public static Mesh Skin()
        {
            var m = new MeshBuilder().Bone((int)B.Head);
            m.Ellipsoid(HeadCentre, HeadRadii, 36, 24);
            // nose and ears
            m.Loft(new[] { new Ring(0, 1.668f, 0.1f, 0.007f, 0.006f), new Ring(0, 1.645f, 0.11f, 0.009f, 0.008f),
                new Ring(0, 1.622f, 0.111f, 0.017f, 0.012f) }, 12);
            foreach (float s in new[] { -1f, 1f }) m.Ellipsoid(new Vector3(s * 0.092f, 1.648f, 0f), new Vector3(0.012f, 0.027f, 0.018f), 10, 8);

            m.Skin = v => MeshBuilder.Blend((int)B.Neck, (int)B.Head, Mathf.InverseLerp(1.52f, 1.58f, v.y));
            m.Loft(new[] { new Ring(0, 1.43f, 0, 0.055f, 0.052f), new Ring(0, 1.52f, 0, 0.047f, 0.047f), new Ring(0, 1.6f, 0, 0.05f, 0.05f) });

            foreach (float s in new[] { -1f, 1f })
            {
                m.Bone((int)(s < 0 ? B.LeftHand : B.RightHand));
                m.Loft(new[] { new Ring(s * 0.69f, 1.42f, 0, 0.022f, 0.027f), new Ring(s * 0.735f, 1.42f, 0, 0.02f, 0.04f),
                    new Ring(s * 0.79f, 1.42f, 0, 0.015f, 0.037f), new Ring(s * 0.84f, 1.42f, 0, 0.008f, 0.022f) }, 14);
                m.Loft(new[] { new Ring(s * 0.73f, 1.42f, 0.028f, 0.013f, 0.013f), new Ring(s * 0.775f, 1.415f, 0.052f, 0.01f, 0.01f) }, 8);
                m.Skin = Leg;
                m.Loft(new[] { new Ring(s * 0.095f, 0.07f, 0, 0.034f, 0.036f), new Ring(s * 0.095f, 0.18f, 0, 0.033f, 0.036f) }, 12);
            }
            return Finish(m);
        }

        /// <summary>Submeshes: eye white, iris, lips, brows.</summary>
        public static Mesh Face(float brow = 1f)
        {
            Ring Brow(float x, float y, float z, float side, float front) => new(x, y, z, side * brow, front * brow);
            var m = new MeshBuilder().Bone((int)B.Head);
            foreach (float s in new[] { -1f, 1f })
            {
                m.Sub(0).Ellipsoid(new Vector3(s * 0.033f, 1.66f, 0.0955f), new Vector3(0.017f, 0.01f, 0.009f), 14, 8);
                m.Sub(1).Ellipsoid(new Vector3(s * 0.033f, 1.66f, 0.1035f), new Vector3(0.0075f, 0.0075f, 0.003f), 12, 8);
                m.Sub(3).Loft(new[]
                {
                    Brow(s * 0.01f, 1.681f, 0.104f, 0.0045f, 0.0045f), Brow(s * 0.03f, 1.688f, 0.103f, 0.006f, 0.005f),
                    Brow(s * 0.048f, 1.687f, 0.097f, 0.0048f, 0.004f), Brow(s * 0.062f, 1.68f, 0.087f, 0.0018f, 0.0018f),
                }, 10);
            }
            m.Sub(2).Ellipsoid(new Vector3(0, 1.592f, 0.096f), new Vector3(0.026f, 0.0075f, 0.01f), 16, 8);
            return Finish(m);
        }

        // Lowest latitude covered by hair, from forehead (front) to nape (back).
        static float Hairline(float lon, float front, float side, float back)
        {
            float a = Mathf.Abs(lon);
            return a < 90f ? Mathf.Lerp(front, side, Mathf.SmoothStep(0, 1, (a - 35f) / 55f))
                           : Mathf.Lerp(side, back, (a - 90f) / 60f);
        }

        // Straight lines between (longitude, latitude) points, mirrored left and right.
        static float Along(float lon, params (float at, float lat)[] points)
        {
            float a = Mathf.Abs(lon);
            for (int i = 1; i < points.Length; i++)
                if (a <= points[i].at)
                    return Mathf.Lerp(points[i - 1].lat, points[i].lat, Mathf.InverseLerp(points[i - 1].at, points[i].at, a));
            return points[^1].lat;
        }

        /// <summary>Short at the sides, thick on top, swept from his right with a lock falling on the forehead.</summary>
        public static Mesh HairSidePart()
        {
            var m = new MeshBuilder().Bone((int)B.Head);
            Vector3 radii = HeadRadii * 1.055f;

            // hairline: dips over the left half of the forehead, where the fringe falls
            float Edge(float lon) =>
                Along(lon, (0f, 42f), (38f, 37f), (55f, 30f), (72f, 17f), (95f, 16f), (125f, -12f), (180f, -30f))
                - 10f * Mathf.Exp(-Mathf.Pow((lon + 14f) / 17f, 2f));

            Vector3 Style(Vector3 p)
            {
                Vector3 d = p - HeadCentre;
                float top = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(0.4f, 0.95f, d.y / radii.y));
                float front = Mathf.Clamp01(d.z / radii.z * 0.7f + 0.45f);
                // grooves running forward and across, like combed strands
                float strand = Mathf.Sin((p.x + p.z * 0.55f) * Mathf.PI * 2f / 0.024f);
                p.y += top * (0.012f + 0.02f * front + 0.0045f * strand);
                p.z += top * front * (0.009f + 0.003f * strand);
                p.x -= top * front * 0.012f;
                return p;
            }
            m.Ellipsoid(HeadCentre, radii, 120, 36, latFrom: Edge, shape: Style);

            // the loose strands of the fringe, pointed at both ends so that they grow out of the hair
            void Lock(params (float x, float y, float z, float width)[] path) =>
                m.Loft(path.Select(p => new Ring(p.x, p.y, p.z, p.width, p.width * 0.45f)).ToArray(), 12);
            Lock((0.036f, 1.752f, 0.075f, 0.002f), (0.012f, 1.754f, 0.098f, 0.01f), (-0.014f, 1.74f, 0.109f, 0.009f),
                (-0.03f, 1.721f, 0.109f, 0.005f), (-0.037f, 1.707f, 0.105f, 0.0012f));
            Lock((0.004f, 1.76f, 0.072f, 0.002f), (-0.026f, 1.751f, 0.095f, 0.009f), (-0.048f, 1.733f, 0.099f, 0.008f),
                (-0.062f, 1.713f, 0.093f, 0.004f), (-0.069f, 1.699f, 0.086f, 0.0012f));
            return Finish(m);
        }

        /// <summary>Dense boxed beard: a high cheek line into the sideburns, full under the chin.</summary>
        public static Mesh BeardShort()
        {
            var m = new MeshBuilder().Bone((int)B.Head);
            // taller than the head, so it reaches below the chin; the lower edge follows the jaw to the ear
            m.Ellipsoid(HeadCentre, Vector3.Scale(HeadRadii, new Vector3(1.05f, 1.11f, 1.06f)), 72, 18, -91f, 91f,
                latFrom: lon => Along(lon, (0f, -90f), (45f, -90f), (62f, -55f), (78f, -32f), (91f, -18f)),
                latTo: lon => Along(lon, (0f, -28f), (15f, -28f), (23f, -20f), (46f, -19f), (66f, -10f), (80f, 2f), (91f, 9f)));
            Moustache(m, 1.35f);
            return Finish(m);
        }

        static void Moustache(MeshBuilder m, float thickness = 1f)
        {
            Ring At(float x, float y, float z, float radius) => new(x, y, z, radius * thickness, radius * thickness);
            m.Loft(new[]
            {
                At(-0.033f, 1.596f, 0.099f, 0.002f), At(-0.017f, 1.604f, 0.107f, 0.0055f), At(0f, 1.606f, 0.109f, 0.0045f),
                At(0.017f, 1.604f, 0.107f, 0.0055f), At(0.033f, 1.596f, 0.099f, 0.002f),
            }, 10);
        }

        static void Sleeves(MeshBuilder m)
        {
            m.Skin = Arm;
            foreach (float s in new[] { -1f, 1f })
                m.Loft(new[]
                {
                    // shallow at the shoulder, or it pokes through the back of the waistcoat when the arms hang
                    new Ring(s * 0.12f, 1.405f, 0, 0.055f, 0.038f), new Ring(s * 0.21f, 1.415f, 0, 0.055f, 0.045f),
                    new Ring(s * 0.34f, 1.42f, 0, 0.049f, 0.051f), new Ring(s * 0.46f, 1.42f, 0, 0.043f, 0.045f),
                    new Ring(s * 0.6f, 1.42f, 0, 0.038f, 0.04f), new Ring(s * 0.705f, 1.42f, 0, 0.033f, 0.036f),
                }, 18);
        }

        /// <summary>Knee-length shirt with a band collar. Submesh 1 is the placket and buttons.</summary>
        public static Mesh Kameez() => Tunic(
            new Ring(0, 0.55f, 0, 0.21f, 0.145f), new Ring(0, 0.66f, 0, 0.2f, 0.14f), new Ring(0, 0.76f, 0, 0.19f, 0.135f),
            new Ring(0, 0.86f, 0, 0.175f, 0.125f));

        // 'skirt' is the rings below the waist; everything above is common to all tops.
        static Mesh Tunic(params Ring[] skirt)
        {
            var m = new MeshBuilder();
            m.Skin = Torso;
            var rings = new List<Ring>(skirt)
            {
                new(0, 0.96f, 0, 0.163f, 0.115f), new(0, 1.08f, 0, 0.148f, 0.102f), new(0, 1.22f, 0, 0.165f, 0.112f),
                new(0, 1.34f, 0, 0.182f, 0.115f), new(0, 1.43f, 0, 0.17f, 0.098f), new(0, 1.47f, 0, 0.1f, 0.078f),
                new(0, 1.49f, 0, 0.062f, 0.06f),
            };
            m.Loft(rings.ToArray(), 32, false, true);
            m.Loft(new[] { new Ring(0, 1.48f, 0, 0.062f, 0.06f), new Ring(0, 1.515f, 0, 0.055f, 0.054f) }, 24, false, false);
            Sleeves(m);
            m.Sub(1).Skin = Torso;
            m.Box(new Vector3(0, 1.36f, 0.113f), new Vector3(0.024f, 0.17f, 0.008f));
            for (int i = 0; i < 3; i++) m.Ellipsoid(new Vector3(0, 1.41f - i * 0.055f, 0.119f), Vector3.one * 0.006f, 8, 6);
            return Finish(m);
        }

        public static Mesh Shalwar()
        {
            const float thigh = 0.076f, knee = 0.07f, ankle = 0.043f;
            var m = new MeshBuilder();
            m.Skin = v => MeshBuilder.Blend((int)B.Hips, (int)B.Spine, Mathf.InverseLerp(0.98f, 1.1f, v.y));
            m.Loft(new[] { new Ring(0, 0.86f, 0, 0.1f, 0.07f), new Ring(0, 0.93f, 0, 0.152f, 0.1f), new Ring(0, 1.0f, 0, 0.142f, 0.094f) });
            m.Skin = Leg;
            foreach (float s in new[] { -1f, 1f })
                m.Loft(new[]
                {
                    new Ring(s * 0.082f, 0.96f, 0, thigh, thigh + 0.005f), new Ring(s * 0.09f, 0.78f, 0, thigh - 0.008f, thigh - 0.004f),
                    new Ring(s * 0.095f, 0.62f, 0, knee + 0.006f, knee + 0.008f), new Ring(s * 0.095f, 0.52f, 0, knee, knee + 0.004f),
                    new Ring(s * 0.095f, 0.34f, 0, (knee + ankle) / 2f, (knee + ankle) / 2f), new Ring(s * 0.095f, 0.13f, 0, ankle, ankle + 0.002f),
                }, 18);
            return Finish(m);
        }

        /// <summary>Sleeveless V-neck coat over the shirt. Submesh 1 is the buttons.</summary>
        public static Mesh WaistcoatClassic() =>
            Coat(y => Mathf.Lerp(0.002f, 0.072f, Mathf.InverseLerp(1.14f, 1.47f, y)), false);

        /// <summary>Buttoned up to a stand collar.</summary>
        public static Mesh WaistcoatHighCollar() =>
            Coat(y => Mathf.Lerp(0.002f, 0.016f, Mathf.InverseLerp(1.42f, 1.5f, y)), true);

        static Mesh Coat(System.Func<float, float> opening, bool collar)
        {
            const float hem = 0.94f;
            var rings = new List<Ring>();
            void Add(float y, float side, float front) => rings.Add(new Ring(0, y, 0, side, front));
            Add(hem, 0.182f, 0.133f);
            Add(0.98f, 0.172f, 0.121f);
            Add(1.02f, 0.167f, 0.119f);
            Add(1.06f, 0.163f, 0.119f);
            for (float y = 1.08f; y <= 1.29f; y += 0.04f) Add(y, Mathf.Lerp(0.162f, 0.186f, (y - 1.08f) / 0.2f), 0.123f);
            Add(1.32f, 0.193f, 0.127f);
            Add(1.36f, 0.196f, 0.127f);
            Add(1.4f, 0.192f, 0.121f);
            Add(1.44f, 0.178f, 0.108f);
            Add(1.47f, 0.11f, 0.085f);

            var m = new MeshBuilder();
            m.Skin = Torso;
            m.Loft(rings.ToArray(), 64, false, false, opening);
            if (collar)
                m.Loft(new[] { new Ring(0, 1.465f, 0, 0.09f, 0.08f), new Ring(0, 1.485f, 0, 0.068f, 0.067f),
                    new Ring(0, 1.512f, 0, 0.061f, 0.061f) }, 32, false, false, opening);
            m.Sub(1);
            for (float y = hem + 0.07f; y <= (collar ? 1.41f : 1.13f); y += 0.06f)
                m.Ellipsoid(new Vector3(0, y, 0.123f), Vector3.one * 0.0085f, 8, 6);
            return Finish(m);
        }

        /// <summary>Peshawari-style leather footwear.</summary>
        public static Mesh Chappals()
        {
            var m = new MeshBuilder();
            m.Skin = Foot;
            foreach (float s in new[] { -1f, 1f })
                m.Loft(new[]
                {
                    new Ring(s * 0.095f, 0.047f, -0.07f, 0.038f, 0.04f), new Ring(s * 0.095f, 0.055f, -0.02f, 0.051f, 0.054f),
                    new Ring(s * 0.095f, 0.042f, 0.07f, 0.054f, 0.042f), new Ring(s * 0.095f, 0.03f, 0.15f, 0.043f, 0.028f),
                    new Ring(s * 0.095f, 0.024f, 0.175f, 0.022f, 0.016f),
                }, 14);
            return Finish(m);
        }
    }
}
