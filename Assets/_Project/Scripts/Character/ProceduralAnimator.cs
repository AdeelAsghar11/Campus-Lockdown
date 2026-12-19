using UnityEngine;

namespace CampusLockdown
{
    /// <summary>Idle, walk, run, reach and crouch, posed directly on the T-pose skeleton.</summary>
    public class ProceduralAnimator : MonoBehaviour
    {
        const float ArmDrop = 78f;

        public float speed;      // metres per second, set by whoever moves the character
        public bool crouching;
        public bool sitting;     // on a seat 0.46 m high

        Transform hips, chest, spine, head, leftArm, rightArm, leftForearm, rightForearm,
            leftThigh, rightThigh, leftShin, rightShin;
        Vector3 hipsRest;
        float phase, blend, crouch, reach;

        void Awake() => Bind();

        void Bind()
        {
            foreach (var bone in GetComponentsInChildren<Transform>(true))
            {
                switch (bone.name)
                {
                    case "Hips": hips = bone; break;
                    case "Spine": spine = bone; break;
                    case "Chest": chest = bone; break;
                    case "Head": head = bone; break;
                    case "LeftUpperArm": leftArm = bone; break;
                    case "RightUpperArm": rightArm = bone; break;
                    case "LeftLowerArm": leftForearm = bone; break;
                    case "RightLowerArm": rightForearm = bone; break;
                    case "LeftUpperLeg": leftThigh = bone; break;
                    case "RightUpperLeg": rightThigh = bone; break;
                    case "LeftLowerLeg": leftShin = bone; break;
                    case "RightLowerLeg": rightShin = bone; break;
                }
            }
            hipsRest = hips.localPosition;
        }

        public void PlayInteract() => reach = 1f;

        void Update() => Pose(Time.deltaTime);

        public void Pose(float dt)
        {
            if (hips == null) Bind();
            float run = Mathf.InverseLerp(2.4f, 4.6f, speed);
            blend = Mathf.MoveTowards(blend, Mathf.Clamp01(speed / 1.2f), dt * 6f);
            crouch = Mathf.MoveTowards(crouch, crouching ? 1f : 0f, dt * 4f);
            reach = Mathf.MoveTowards(reach, 0f, dt * 1.6f);
            phase += dt * Mathf.Max(speed, 0.5f) * 3f;

            float swing = Mathf.Sin(phase) * blend;
            float lift = Mathf.Cos(phase) * blend;
            float breath = Mathf.Sin(Time.time * 1.8f);
            float leg = Mathf.Lerp(26f, 42f, run), arm = Mathf.Lerp(20f, 45f, run);
            float knee = Mathf.Lerp(45f, 85f, run), elbow = 10f + 70f * run * blend;
            float grab = Mathf.Sin(reach * Mathf.PI);

            hips.localPosition = hipsRest + Vector3.up * (Mathf.Abs(lift) * 0.035f - crouch * 0.42f);
            if (sitting)
            {
                Sit(breath);
                return;
            }
            spine.localRotation = Quaternion.Euler(run * 8f * blend + crouch * 22f + grab * 10f, 0f, 0f);
            chest.localRotation = Quaternion.Euler(breath * 0.9f, swing * 5f, 0f);
            head.localRotation = Quaternion.Euler(-crouch * 18f, -swing * 3f, 0f);

            leftThigh.localRotation = Quaternion.Euler(-swing * leg - crouch * 70f, 0f, 0f);
            rightThigh.localRotation = Quaternion.Euler(swing * leg - crouch * 70f, 0f, 0f);
            leftShin.localRotation = Quaternion.Euler(Mathf.Max(0f, lift) * knee + crouch * 120f, 0f, 0f);
            rightShin.localRotation = Quaternion.Euler(Mathf.Max(0f, -lift) * knee + crouch * 120f, 0f, 0f);

            leftArm.localRotation = Quaternion.Euler(swing * arm - crouch * 25f, 0f, 0f) *
                                    Quaternion.Euler(0f, 0f, ArmDrop - breath * 0.7f);
            rightArm.localRotation = Quaternion.Euler(-swing * arm - crouch * 25f - grab * 70f, 0f, 0f) *
                                     Quaternion.Euler(0f, 0f, -ArmDrop + breath * 0.7f);
            leftForearm.localRotation = Quaternion.Euler(0f, elbow, 0f);
            rightForearm.localRotation = Quaternion.Euler(0f, -(elbow + grab * 20f), 0f);
        }

        // Thighs level, shins down, forearms resting forward on a table.
        void Sit(float breath)
        {
            hips.localPosition = hipsRest + Vector3.down * 0.4f;
            spine.localRotation = Quaternion.Euler(6f, 0f, 0f);
            chest.localRotation = Quaternion.Euler(breath * 0.9f, 0f, 0f);
            head.localRotation = Quaternion.Euler(8f, 0f, 0f);
            leftThigh.localRotation = rightThigh.localRotation = Quaternion.Euler(-88f, 0f, 0f);
            leftShin.localRotation = rightShin.localRotation = Quaternion.Euler(88f, 0f, 0f);
            leftArm.localRotation = Quaternion.Euler(-28f, 0f, 0f) * Quaternion.Euler(0f, 0f, ArmDrop);
            rightArm.localRotation = Quaternion.Euler(-28f, 0f, 0f) * Quaternion.Euler(0f, 0f, -ArmDrop);
            leftForearm.localRotation = Quaternion.Euler(0f, 62f, 0f);
            rightForearm.localRotation = Quaternion.Euler(0f, -62f, 0f);
        }
    }
}
