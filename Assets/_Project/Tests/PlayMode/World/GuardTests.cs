using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CampusLockdown.Tests
{
    public class GuardTests
    {
        static readonly Vector3 Offset = new Vector3(1000, 0, 0);
        const float FrameTime = 0.05f;
        readonly List<GameObject> objects = new();
        GuardAI guard;
        PlayerController player;
        float oldCaptureDeltaTime, oldTimeScale;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            oldCaptureDeltaTime = Time.captureDeltaTime;
            oldTimeScale = Time.timeScale;
            Time.captureDeltaTime = FrameTime;
            Time.timeScale = 1f;

            var playerObject = Make("Test Player", Vector3.forward * 4f);
            playerObject.layer = ThirdPersonCamera.CharacterLayer;
            var body = playerObject.AddComponent<CharacterController>();
            body.height = 1.75f;
            body.radius = 0.28f;
            body.center = Vector3.up * 0.9f;
            player = playerObject.AddComponent<PlayerController>();
            player.enabled = false;

            guard = Make("Test Guard", Vector3.zero).AddComponent<GuardAI>();
            guard.player = player;
            yield return null;
            guard.ResetPatrol();
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            foreach (var instance in objects) Object.Destroy(instance);
            objects.Clear();
            Time.captureDeltaTime = oldCaptureDeltaTime;
            Time.timeScale = oldTimeScale;
            yield return null;
        }

        GameObject Make(string name, Vector3 position)
        {
            var instance = new GameObject(name);
            instance.transform.position = Offset + position;
            objects.Add(instance);
            return instance;
        }

        GameObject Blocker(bool trigger, int layer)
        {
            var instance = GameObject.CreatePrimitive(PrimitiveType.Cube);
            instance.transform.position = Offset + new Vector3(0, 1.4f, 2);
            instance.transform.localScale = new Vector3(2, 2, 0.2f);
            instance.layer = layer;
            instance.GetComponent<Collider>().isTrigger = trigger;
            objects.Add(instance);
            Physics.SyncTransforms();
            return instance;
        }

        static IEnumerator Frames(int frames)
        {
            for (int i = 0; i < frames; i++) yield return null;
        }

        void PlacePlayer(Vector3 position) => player.Teleport(Offset + position, Quaternion.identity);

        [UnityTest]
        public IEnumerator PatrolUsesTheWholeLoopAndClosesOnTime()
        {
            guard.player = null;
            guard.waypoints = new[] {
                Make("First", Vector3.zero).transform,
                Make("Second", new Vector3(0, 0, 4)).transform,
                Make("Third", new Vector3(3, 0, 4)).transform,
                Make("Fourth", new Vector3(3, 0, 0)).transform
            };
            guard.cycleSeconds = 2.8f;
            guard.ResetPatrol();
            Assert.That(Vector3.Distance(guard.transform.position, guard.waypoints[0].position), Is.LessThan(0.02f));
            Assert.That(Vector3.Dot(guard.transform.forward, Vector3.forward), Is.GreaterThan(0.99f));

            yield return Frames(8);
            Assert.That(Vector3.Distance(guard.transform.position, Offset + Vector3.forward * 2f), Is.LessThan(0.28f));
            yield return Frames(12);
            Assert.That(Vector3.Distance(guard.transform.position, Offset + new Vector3(1, 0, 4)), Is.LessThan(0.28f));
            Assert.That(Vector3.Dot(guard.transform.forward, Vector3.right), Is.GreaterThan(0.99f));

            yield return Frames(36);
            Assert.That(Vector3.Distance(guard.transform.position, Offset), Is.LessThan(0.28f));
            yield return Frames(5);
            Assert.Greater(Vector3.Distance(guard.transform.position, Offset), 0.5f);
            guard.ResetPatrol();
            Assert.That(Vector3.Distance(guard.transform.position, Offset), Is.LessThan(0.02f));
            Assert.AreEqual(0f, guard.Alert);
        }

        [UnityTest]
        public IEnumerator VisiblePlayerFillsAlertAndRaisesCaughtOncePerReset()
        {
            guard.chaseSpeed = 0f;
            Blocker(true, 0);
            Blocker(false, ThirdPersonCamera.CharacterLayer);
            guard.ResetPatrol();
            int caught = 0;
            guard.Caught += () => caught++;

            yield return Frames(20);
            Assert.That(guard.Alert, Is.EqualTo(0.25f).Within(0.025f));
            Assert.AreEqual(0, caught);

            yield return Frames(65);
            Assert.AreEqual(1f, guard.Alert);
            Assert.AreEqual(1, caught);
            PlacePlayer(Vector3.back * 4f);
            yield return Frames(20);
            Assert.Less(guard.Alert, 1f);
            PlacePlayer(Vector3.forward * 4f);
            yield return Frames(20);
            Assert.AreEqual(1f, guard.Alert);
            Assert.AreEqual(1, caught);

            guard.ResetPatrol();
            Assert.AreEqual(0f, guard.Alert);
            yield return Frames(85);
            Assert.AreEqual(1f, guard.Alert);
            Assert.AreEqual(2, caught);
        }

        [UnityTest]
        public IEnumerator OcclusionFovAndRangeReduceAlert()
        {
            guard.chaseSpeed = 0f;
            guard.ResetPatrol();
            yield return Frames(40);
            Assert.That(guard.Alert, Is.EqualTo(0.5f).Within(0.025f));

            var wall = Blocker(false, 0);
            yield return Frames(20);
            Assert.That(guard.Alert, Is.EqualTo(0.4f).Within(0.03f));
            wall.SetActive(false);

            PlacePlayer(Vector3.back * 4f);
            yield return Frames(20);
            Assert.That(guard.Alert, Is.EqualTo(0.3f).Within(0.03f));

            PlacePlayer(new Vector3(4, 0, 1));
            yield return Frames(20);
            Assert.That(guard.Alert, Is.EqualTo(0.2f).Within(0.03f));

            PlacePlayer(Vector3.forward * (guard.visionRange + 4f));
            yield return Frames(20);
            Assert.That(guard.Alert, Is.EqualTo(0.1f).Within(0.03f));
            PlacePlayer(Vector3.forward * 30f);
            yield return Frames(40);
            Assert.AreEqual(0f, guard.Alert);
        }

        [UnityTest]
        public IEnumerator HiddenPlayerCannotBeSeenEvenInFrontOfTheGuard()
        {
            guard.ResetPatrol();
            yield return Frames(20);
            Assert.That(guard.Alert, Is.EqualTo(0.25f).Within(0.025f));
            var spot = Make("Hide", Vector3.forward * 4f).AddComponent<HidingSpot>();
            spot.hidePoint = spot.transform;
            spot.Interact(player);
            Assert.IsTrue(player.Hidden);
            yield return Frames(60);
            Assert.AreEqual(0f, guard.Alert);

            spot.Interact(player);
            Assert.IsFalse(player.Hidden);
            yield return Frames(20);
            Assert.That(guard.Alert, Is.EqualTo(0.25f).Within(0.025f));
        }

        [UnityTest]
        public IEnumerator OnlyNearbyRunningStartsAnInvestigation()
        {
            var floor = Make("Hearing test floor", new Vector3(0, -0.11f, -5));
            floor.AddComponent<BoxCollider>().size = new Vector3(28, 0.2f, 22);
            PlacePlayer(Vector3.back * 3f);
            player.Move(Vector2.right, false, FrameTime);
            Assert.IsFalse(player.Running);
            yield return Frames(10);
            Assert.That(Vector3.Distance(guard.transform.position, Offset), Is.LessThan(0.05f));
            Assert.AreEqual(0f, guard.Alert);

            PlacePlayer(Vector3.back * 9f);
            player.Move(Vector2.right, true, FrameTime);
            Assert.IsTrue(player.Running);
            yield return Frames(10);
            Assert.That(Vector3.Distance(guard.transform.position, Offset), Is.LessThan(0.05f));

            PlacePlayer(Vector3.back * 3f);
            player.Move(Vector2.right, true, FrameTime);
            Assert.IsTrue(player.Running);
            yield return Frames(10);
            Assert.Less(guard.transform.position.z, -0.6f);
            Assert.IsFalse(guard.Chasing);
        }

        [UnityTest]
        public IEnumerator BreakingSightEndsTheChaseAndRejoinsPatrolWithoutCrossingTheWall()
        {
            PlacePlayer(Vector3.forward * 6.5f);
            yield return Frames(36);
            Assert.IsTrue(guard.Chasing);
            Assert.Greater(guard.transform.position.z, 0.25f);
            var wall = Blocker(false, 0);
            wall.transform.localScale = new Vector3(7, 2, 0.2f);
            Physics.SyncTransforms();
            yield return Frames(50);
            Assert.IsTrue(guard.Chasing, "Fifty frames is less than three seconds.");
            Assert.Less(guard.transform.position.z, 1.75f);

            PlacePlayer(Vector3.forward * 20f);
            yield return Frames(20);
            Assert.IsFalse(guard.Chasing);
            Assert.Less(guard.transform.position.z, 1.75f);
            yield return Frames(90);
            Assert.That(Vector3.Distance(guard.transform.position, Offset), Is.LessThan(0.06f));
        }

        [UnityTest]
        public IEnumerator CloseChaseCatchesBeforeTheMeterFillsAndCanBeReset()
        {
            PlacePlayer(Vector3.forward * 3.5f);
            int caught = 0;
            guard.Caught += () => caught++;
            yield return Frames(60);
            Assert.AreEqual(1, caught);
            Assert.Less(guard.Alert, 1f);
            guard.ResetPatrol();
            Assert.IsFalse(guard.Chasing);
            Assert.AreEqual(0f, guard.Alert);
        }

#if UNITY_EDITOR
        [UnityTest]
        public IEnumerator SweepingCameraNeedsLineOfSightAndAnActiveGuard()
        {
            var prefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Guard/SecurityCamera.prefab");
            Assert.IsNotNull(prefab);
            var instance = Object.Instantiate(prefab, Offset + Vector3.up * 1.44f, Quaternion.identity);
            objects.Add(instance);
            var camera = instance.GetComponent<SecurityCamera>();
            camera.player = player;
            camera.guard = guard;
            guard.transform.SetPositionAndRotation(Offset + new Vector3(4f, 0, 4f), Quaternion.Euler(0, 90f, 0));
            int spotted = 0;
            camera.Spotted += () => spotted++;

            var wall = Blocker(false, 0);
            yield return Frames(8);
            Assert.AreEqual(0, spotted);
            var head = instance.transform.Find("Head");
            Assert.Greater(Quaternion.Angle(head.localRotation, Quaternion.identity), 2f);

            wall.SetActive(false);
            yield return Frames(12);
            Assert.AreEqual(1, spotted);
            Assert.Less(guard.transform.position.x, Offset.x + 3.6f, "The camera sent the guard to investigate.");
            yield return Frames(5);
            Assert.AreEqual(1, spotted, "Continuous sight produces one notification.");

            guard.enabled = false;
            var frozen = head.localRotation;
            yield return Frames(15);
            Assert.AreEqual(1, spotted);
            Assert.AreEqual(frozen, head.localRotation);
        }
#endif

#if UNITY_EDITOR
        [UnityTest]
        public IEnumerator PrefabWalksAndCarriesItsTorch()
        {
            var prefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(
                "Assets/_Project/Prefabs/Guard/Guard.prefab");
            Assert.IsNotNull(prefab);
            var instance = Object.Instantiate(prefab, Offset + Vector3.forward * 20f, Quaternion.identity);
            objects.Add(instance);
            var walkingGuard = instance.GetComponent<GuardAI>();
            walkingGuard.waypoints = new[] {
                Make("Patrol start", Vector3.forward * 20f).transform,
                Make("Patrol end", Vector3.forward * 24f).transform
            };
            walkingGuard.cycleSeconds = 4f;
            yield return Frames(12);

            Assert.Greater(instance.transform.position.z, 20.6f);
            var animator = instance.GetComponentInChildren<ProceduralAnimator>();
            Assert.That(animator.speed, Is.EqualTo(2f).Within(0.01f));
            var hand = instance.GetComponentInChildren<Animator>().GetBoneTransform(HumanBodyBones.RightHand);
            var torch = instance.transform.Find("Torch");
            Assert.Less(Vector3.Distance(hand.position, torch.position), 0.22f);
            Assert.Greater(Vector3.Dot(torch.forward, instance.transform.forward), 0.98f);
        }
#endif
    }
}
