using UnityEngine;
using UnityEngine.InputSystem;

namespace CampusLockdown
{
    /// <summary>Camera-relative walking and running, and picking the thing in front to interact with.</summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]   // Locked is reset by the Hud
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        /// <summary>True while a panel or menu owns the input.</summary>
        public static bool Locked;

        public float walkSpeed = 2.4f, runSpeed = 4.6f, turnSharpness = 12f, reach = 1.6f;
        public ThirdPersonCamera view;
        public ProceduralAnimator animator;

        public Interactable Target { get; private set; }
        public HidingSpot Hideout { get; private set; }
        public bool Hidden => Hideout != null;
        /// <summary>True while actually moving at running speed; the guard can hear it.</summary>
        public bool Running { get; private set; }

        CharacterController body;
        float fall, stride;
        Vector3 beforeHiding;

        void Awake() => body = GetComponent<CharacterController>();

        void Start()
        {
            var rig = GetComponentInChildren<CharacterRig>();
            if (rig != null) CharacterCustomizationManager.Apply(rig, CharacterCustomizationManager.Load());
        }

        void Update()
        {
            var keys = Keyboard.current;
            Vector2 input = Vector2.zero;
            bool run = false;
            if (!Locked && keys != null)
            {
                if (keys.wKey.isPressed) input.y += 1;
                if (keys.sKey.isPressed) input.y -= 1;
                if (keys.dKey.isPressed) input.x += 1;
                if (keys.aKey.isPressed) input.x -= 1;
                run = keys.leftShiftKey.isPressed || keys.rightShiftKey.isPressed;
            }
            Move(input, run, Time.deltaTime);

            Target = Hidden ? Hideout : FindTarget();
            if (!Locked && Time.timeScale > 0f && keys != null)
            {
                var mouse = Mouse.current;
                bool clicked = mouse != null && mouse.leftButton.wasPressedThisFrame && Cursor.lockState == CursorLockMode.Locked;
                if (keys.eKey.wasPressedThisFrame || clicked) Interact();
            }
        }

        public void Move(Vector2 input, bool run, float dt)
        {
            Running = false;
            if (Hidden || !body.enabled || dt <= 0f) { if (animator) animator.speed = 0f; return; }

            float yaw = view ? view.yaw : 0f;
            Vector3 direction = Quaternion.Euler(0f, yaw, 0f) * new Vector3(input.x, 0f, input.y);
            direction = Vector3.ClampMagnitude(direction, 1f);
            float speed = run ? runSpeed : walkSpeed;

            if (direction.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction),
                    1f - Mathf.Exp(-turnSharpness * dt));

            fall = body.isGrounded ? -1f : fall - 9.81f * dt;
            Vector3 before = transform.position;
            body.Move((direction * speed + Vector3.up * fall) * dt);

            Vector3 moved = transform.position - before;
            moved.y = 0f;
            if (animator) animator.speed = moved.magnitude / dt;
            Running = moved.magnitude / dt > walkSpeed + 0.2f;

            stride += moved.magnitude;
            if (stride < (run ? 1.1f : 0.75f)) return;
            stride = 0f;
            Sfx.Play("footstep");
        }

        public void Interact()
        {
            if (Target == null || !Target.Available) return;
            if (animator) animator.PlayInteract();
            Target.Interact(this);
        }

        public Interactable FindTarget()
        {
            Interactable best = null;
            float bestScore = float.MaxValue;
            Vector3 chest = transform.position + Vector3.up;
            foreach (var candidate in Interactable.All)
            {
                if (!candidate.Available) continue;
                Vector3 offset = candidate.ClosestPoint(chest) - chest;
                offset.y = 0f;
                float distance = offset.magnitude;
                if (distance > reach) continue;
                Vector3 toCentre = candidate.transform.position - transform.position;
                toCentre.y = 0f;
                float angle = Vector3.Angle(transform.forward, toCentre);
                if (angle > 100f && distance > 0.35f) continue;
                float score = distance + angle / 120f;
                if (score < bestScore) { bestScore = score; best = candidate; }
            }
            return best;
        }

        public void Teleport(Vector3 position, Quaternion rotation)
        {
            body.enabled = false;
            transform.SetPositionAndRotation(position, rotation);
            body.enabled = true;
            Physics.SyncTransforms();
        }

        public void Hide(HidingSpot spot)
        {
            beforeHiding = transform.position;
            Hideout = spot;
            body.enabled = false;
            transform.SetPositionAndRotation(spot.hidePoint.position, spot.hidePoint.rotation);
            if (animator) animator.crouching = true;
        }

        public void Unhide()
        {
            Hideout = null;
            if (animator) animator.crouching = false;
            Teleport(beforeHiding, transform.rotation);
        }
    }
}
