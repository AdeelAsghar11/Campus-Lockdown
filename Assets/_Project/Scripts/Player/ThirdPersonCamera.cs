using UnityEngine;
using UnityEngine.InputSystem;

namespace CampusLockdown
{
    /// <summary>Mouse orbit camera that pulls in when geometry is in the way.</summary>
    public class ThirdPersonCamera : MonoBehaviour
    {
        public Transform target;
        public float distance = 3.2f, height = 1.55f, shoulder = 0.25f, radius = 0.2f;
        public float minPitch = -25f, maxPitch = 60f, degreesPerPixel = 0.12f;
        public float yaw, pitch = 12f;

        // Characters live on "Ignore Raycast", so they never push the camera.
        public const int CharacterLayer = 2;
        public const int SolidMask = ~(1 << CharacterLayer);

        void LateUpdate()
        {
            if (target == null) return;
            var mouse = Mouse.current;
            if (!PlayerController.Locked && mouse != null && Cursor.lockState == CursorLockMode.Locked)
            {
                Vector2 delta = mouse.delta.ReadValue() * (degreesPerPixel * Preferences.Sensitivity);
                yaw += delta.x;
                pitch = Mathf.Clamp(pitch + (Preferences.InvertY ? delta.y : -delta.y), minPitch, maxPitch);
            }
            Place();
        }

        public void Place()
        {
            var rotation = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 head = target.position + Vector3.up * height;
            Vector3 pivot = head + Pull(head, rotation * Vector3.right, shoulder);
            Vector3 position = pivot + Pull(pivot, rotation * Vector3.back, distance);
            transform.SetPositionAndRotation(position, rotation);
        }

        Vector3 Pull(Vector3 from, Vector3 direction, float length)
        {
            if (Physics.SphereCast(from, radius, direction, out var hit, length, SolidMask, QueryTriggerInteraction.Ignore))
                length = hit.distance;
            return direction * length;
        }
    }
}
