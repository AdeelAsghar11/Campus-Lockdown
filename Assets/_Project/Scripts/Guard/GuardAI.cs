using System;
using UnityEngine;

namespace CampusLockdown
{
    public class GuardAI : MonoBehaviour
    {
        public Transform[] waypoints = Array.Empty<Transform>();
        [Min(0.1f)] public float cycleSeconds = 20f;
        public PlayerController player;

        [Min(0f)] public float visionRange = 8f;
        [Range(0f, 180f)] public float fieldOfView = 80f;
        [Min(0f)] public float eyeHeight = 1.55f;

        public float Alert { get; private set; }
        public event Action Caught;

        const float AlertRise = 0.25f;
        const float AlertFall = 0.10f;
        const float PlayerChestHeight = 1.25f;

        float patrolTime;
        bool caughtRaised;
        ProceduralAnimator animator;
        Transform torch;
        Transform rightHand;

        void Awake()
        {
            animator = GetComponentInChildren<ProceduralAnimator>();
            torch = transform.Find("Torch");
            var rig = GetComponentInChildren<Animator>();
            if (rig != null && rig.isHuman)
                rightHand = rig.GetBoneTransform(HumanBodyBones.RightHand);
        }

        void Start() => ResetPatrol();

        void Update()
        {
            Patrol(Time.deltaTime);
            bool seen = CanSeePlayer();
            Alert = Mathf.MoveTowards(Alert, seen ? 1f : 0f, Time.deltaTime * (seen ? AlertRise : AlertFall));
            if (Alert < 1f || caughtRaised) return;
            caughtRaised = true;
            Caught?.Invoke();
        }

        void LateUpdate()
        {
            if (torch != null && rightHand != null)
                torch.SetPositionAndRotation(rightHand.position + transform.forward * 0.06f,
                    transform.rotation * Quaternion.Euler(8f, 0f, 0f));
        }

        public void ResetPatrol()
        {
            patrolTime = 0f;
            Alert = 0f;
            caughtRaised = false;
            if (waypoints != null && waypoints.Length > 0 && waypoints[0] != null)
                transform.SetPositionAndRotation(waypoints[0].position, waypoints[0].rotation);
            Patrol(0f);
        }

        void Patrol(float dt)
        {
            if (animator != null) animator.speed = 0f;
            if (waypoints == null || waypoints.Length < 2 || cycleSeconds <= 0f) return;
            foreach (var point in waypoints)
                if (point == null) return;

            float loopLength = 0f;
            for (int i = 0; i < waypoints.Length; i++)
                loopLength += Vector3.Distance(waypoints[i].position, waypoints[(i + 1) % waypoints.Length].position);
            if (loopLength <= Mathf.Epsilon) return;

            patrolTime = Mathf.Repeat(patrolTime + dt, cycleSeconds);
            float remaining = patrolTime / cycleSeconds * loopLength;
            // Length-weighted segments keep the guard at a constant speed and preserve the cycle time.
            for (int i = 0; i < waypoints.Length; i++)
            {
                Vector3 from = waypoints[i].position;
                Vector3 to = waypoints[(i + 1) % waypoints.Length].position;
                float length = Vector3.Distance(from, to);
                if (length <= Mathf.Epsilon) continue;
                if (remaining > length)
                {
                    remaining -= length;
                    continue;
                }

                transform.position = Vector3.Lerp(from, to, remaining / length);
                Vector3 forward = to - from;
                forward.y = 0f;
                if (forward.sqrMagnitude > Mathf.Epsilon)
                    transform.rotation = Quaternion.LookRotation(forward);
                break;
            }
            if (animator != null) animator.speed = loopLength / cycleSeconds;
        }

        bool CanSeePlayer()
        {
            if (player == null || !player.gameObject.activeInHierarchy || player.Hidden) return false;
            Vector3 eye = transform.position + Vector3.up * eyeHeight;
            Vector3 chest = player.transform.position + Vector3.up * PlayerChestHeight;
            Vector3 direction = chest - eye;
            if (direction.sqrMagnitude > visionRange * visionRange) return false;

            direction.y = 0f;
            if (Vector3.Angle(transform.forward, direction) > fieldOfView * 0.5f) return false;
            return !Physics.Linecast(eye, chest, ThirdPersonCamera.SolidMask, QueryTriggerInteraction.Ignore);
        }
    }
}
