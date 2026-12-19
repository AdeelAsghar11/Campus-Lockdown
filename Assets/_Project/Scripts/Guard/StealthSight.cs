using UnityEngine;

namespace CampusLockdown
{
    static class StealthSight
    {
        public static bool Sees(PlayerController player, Vector3 eye, Vector3 forward, float range, float fieldOfView, bool horizontal)
        {
            if (player == null || !player.gameObject.activeInHierarchy || player.Hidden) return false;
            Vector3 chest = player.transform.position + Vector3.up * 1.25f;
            Vector3 direction = chest - eye;
            if (direction.sqrMagnitude > range * range) return false;
            if (horizontal) direction.y = 0f;
            return Vector3.Angle(forward, direction) <= fieldOfView * 0.5f &&
                !Physics.Linecast(eye, chest, ThirdPersonCamera.SolidMask, QueryTriggerInteraction.Ignore);
        }
    }
}
