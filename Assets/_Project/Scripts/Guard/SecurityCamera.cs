using System;
using UnityEngine;

namespace CampusLockdown
{
    public class SecurityCamera : MonoBehaviour
    {
        public PlayerController player;
        public GuardAI guard;
        public event Action Spotted;

        [SerializeField] Transform head;
        [SerializeField, Min(0f)] float sweepAngle = 32f;
        [SerializeField, Min(0.1f)] float sweepSeconds = 9f;
        [SerializeField, Min(0f)] float range = 9f;
        [SerializeField, Range(0f, 180f)] float fieldOfView = 52f;

        float elapsed;
        bool hadSight;
        Quaternion rest;

        void Awake()
        {
            if (head == null) head = transform;
            rest = head.localRotation;
        }

        void Update()
        {
            if (guard == null || !guard.isActiveAndEnabled)
            {
                hadSight = false;
                return;
            }
            if (Time.deltaTime <= 0f) return;
            elapsed = Mathf.Repeat(elapsed + Time.deltaTime, sweepSeconds);
            float yaw = sweepAngle * Mathf.Sin(2f * Mathf.PI * elapsed / sweepSeconds);
            head.localRotation = rest * Quaternion.Euler(0f, yaw, 0f);
            bool seen = StealthSight.Sees(player, head.position, head.forward, range, fieldOfView, false);
            bool newlySeen = seen && !hadSight;
            hadSight = seen;
            if (!newlySeen) return;

            guard.Investigate(player.transform.position);
            Sfx.Play("camera");
            Spotted?.Invoke();
        }
    }
}
