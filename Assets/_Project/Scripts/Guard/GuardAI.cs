using System;
using System.Collections.Generic;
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
        [Min(0f)] public float chaseSpeed = 3.6f;
        [Min(0f)] public float hearingRange = 7f;

        public float Alert { get; private set; }
        public bool Chasing => activity == Activity.Chase;
        public event Action Caught;

        const float AlertRise = 0.25f;
        const float AlertFall = 0.10f;
        const float ChaseThreshold = 0.4f;
        const float ChaseSightTimeout = 3f;
        const float CatchDistance = 0.9f;
        const float InvestigateSpeed = 2.25f;
        const float SearchSeconds = 1.4f;
        const float Radius = 0.23f;

        enum Activity { Patrol, Chase, Investigate, Search, Return }
        Activity activity;
        readonly List<Vector3> trail = new();
        float patrolTime, lostSight, searchTime;
        Vector3 target;
        Quaternion patrolFacing, searchFacing;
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
            float dt = Time.deltaTime;
            if (dt <= 0f) return;
            bool seen = SeesPlayer();
            Alert = Mathf.MoveTowards(Alert, seen ? 1f : 0f, dt * (seen ? AlertRise : AlertFall));
            if (caughtRaised) return;

            if (seen && Alert >= ChaseThreshold)
            {
                BeginDetour();
                activity = Activity.Chase;
            }
            else if ((activity == Activity.Patrol || activity == Activity.Return) &&
                     player != null && player.gameObject.activeInHierarchy && !player.Hidden && player.Running &&
                     (player.transform.position - transform.position).sqrMagnitude <= hearingRange * hearingRange)
                Investigate(player.transform.position);

            Vector3 origin = transform.position;
            switch (activity)
            {
                case Activity.Patrol:
                    Patrol(dt);
                    break;
                case Activity.Chase:
                    if (seen)
                    {
                        target = player.transform.position;
                        lostSight = 0f;
                    }
                    else lostSight += dt;

                    if (lostSight >= ChaseSightTimeout) activity = Activity.Investigate;
                    else
                    {
                        WalkTowards(target, chaseSpeed * dt);
                        RecordTrail();
                    }
                    break;
                case Activity.Investigate:
                    if (WalkTowards(target, InvestigateSpeed * dt) || (transform.position - origin).sqrMagnitude < 0.000001f)
                    {
                        activity = Activity.Search;
                        searchTime = 0f;
                        searchFacing = transform.rotation;
                    }
                    RecordTrail();
                    break;
                case Activity.Search:
                    searchTime += dt;
                    transform.rotation = searchFacing * Quaternion.Euler(0f, 48f * Mathf.Sin(2f * Mathf.PI * searchTime / SearchSeconds), 0f);
                    if (searchTime >= SearchSeconds) activity = Activity.Return;
                    break;
                case Activity.Return:
                    if (WalkTowards(trail[trail.Count - 1], InvestigateSpeed * dt))
                    {
                        trail.RemoveAt(trail.Count - 1);
                        if (trail.Count == 0)
                        {
                            transform.rotation = patrolFacing;
                            activity = Activity.Patrol;
                        }
                    }
                    break;
            }
            if (animator != null) animator.speed = (transform.position - origin).magnitude / dt;

            bool near = Chasing && StealthSight.Sees(player, transform.position + Vector3.up * 1.25f,
                transform.forward, CatchDistance, 360f, false);
            if (Alert < 1f && !near) return;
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
            lostSight = 0f;
            activity = Activity.Patrol;
            trail.Clear();
            Alert = 0f;
            caughtRaised = false;
            if (animator != null) animator.speed = 0f;
            if (waypoints != null && waypoints.Length > 0 && waypoints[0] != null)
                transform.SetPositionAndRotation(waypoints[0].position, waypoints[0].rotation);
            Patrol(0f);
        }

        public void Investigate(Vector3 point)
        {
            if (!isActiveAndEnabled || Chasing || caughtRaised) return;
            BeginDetour();
            target = point;
            activity = Activity.Investigate;
        }

        void BeginDetour()
        {
            if (activity != Activity.Patrol) return;
            trail.Add(transform.position);
            patrolFacing = transform.rotation;
        }

        // Returning along the actual route avoids cutting through walls after a detour.
        void RecordTrail()
        {
            if ((transform.position - trail[trail.Count - 1]).sqrMagnitude >= 0.0625f)
                trail.Add(transform.position);
        }

        void Patrol(float dt)
        {
            if (waypoints == null || waypoints.Length < 2 || cycleSeconds <= 0f) return;
            foreach (var point in waypoints)
                if (point == null) return;

            float loopLength = 0f;
            for (int i = 0; i < waypoints.Length; i++)
                loopLength += Vector3.Distance(waypoints[i].position, waypoints[(i + 1) % waypoints.Length].position);
            if (loopLength <= Mathf.Epsilon) return;

            float nextTime = Mathf.Repeat(patrolTime + dt, cycleSeconds);
            float remaining = nextTime / cycleSeconds * loopLength;
            for (int i = 0; i < waypoints.Length; i++)
            {
                Vector3 from = waypoints[i].position;
                Vector3 to = waypoints[(i + 1) % waypoints.Length].position;
                float length = Vector3.Distance(from, to);
                if (length <= Mathf.Epsilon) continue;
                if (remaining >= length && i + 1 < waypoints.Length)
                {
                    remaining -= length;
                    continue;
                }

                Vector3 position = Vector3.Lerp(from, to, remaining / length);
                if (!WalkTowards(position, float.PositiveInfinity)) return;
                patrolTime = nextTime;
                Vector3 forward = to - from;
                forward.y = 0f;
                if (forward.sqrMagnitude > Mathf.Epsilon) transform.rotation = Quaternion.LookRotation(forward);
                return;
            }
        }

        bool WalkTowards(Vector3 point, float maxDistance)
        {
            Vector3 delta = point - transform.position;
            delta.y = 0f;
            float distance = delta.magnitude;
            if (distance <= 0.001f) return true;
            Vector3 direction = delta / distance;
            transform.rotation = Quaternion.LookRotation(direction);
            float step = Mathf.Min(maxDistance, distance);
            Vector3 from = transform.position;
            if (step > 0f && Physics.CapsuleCast(from + Vector3.up * (Radius + 0.03f), from + Vector3.up * 1.48f,
                Radius, direction, out var hit, step, ThirdPersonCamera.SolidMask, QueryTriggerInteraction.Ignore))
                step = Mathf.Max(0f, hit.distance - 0.01f);
            transform.position += direction * step;
            return step >= distance;
        }

        bool SeesPlayer() => StealthSight.Sees(player, transform.position + Vector3.up * eyeHeight,
            transform.forward, visionRange, fieldOfView, true);
    }
}
