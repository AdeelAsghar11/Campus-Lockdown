using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace CampusLockdown.Tests
{
    public class EnvironmentTests
    {
        const float Step = 0.25f;
        static readonly Vector3 Offset = new Vector3(1000, 0, 0);
        static readonly Vector2Int[] Directions = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };

        [Test]
        public void CampusFacadesKeepTheOriginalBuildingCollision()
        {
            var ground = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Environments/Ground.prefab").transform;
            var academic = ground.Find("Academic Block");
            var stone = academic.Find("StoneAcademicFacade").GetComponent<MeshRenderer>();
            Assert.IsTrue(System.Array.Exists(stone.sharedMaterials, material => material.name == "CampusGlazing"));
            Assert.IsTrue(System.Array.Exists(stone.sharedMaterials, material => material.name == "CampusPortal"));

            var brick = ground.Find("Computer Science");
            Assert.AreEqual("COMSATS\nWah Campus", brick.Find("Campus Sign Elevation/Campus Name").GetComponent<TextMesh>().text);
            foreach (var block in new[] { academic, brick })
            {
                CollectionAssert.AreEquivalent(new[] { "Building", "Roof", "Awning" },
                    System.Array.ConvertAll(block.GetComponentsInChildren<Collider>(), c => c.name));
                Assert.AreEqual(new Vector3(11.5f, 6.1f, 8.2f), block.Find("Building").localScale);
            }

            var whiteBlock = ground.Find("White Academic Block");
            Assert.IsEmpty(whiteBlock.GetComponentsInChildren<Collider>());
            foreach (var renderer in whiteBlock.GetComponentsInChildren<Renderer>())
                Assert.Greater(renderer.bounds.min.x, 20.17f, renderer.name);
        }

        [TestCase("Classroom", 10, 8, "Spawn,Note,Bag_1,Bag_2,Bag_3,Door")]
        [TestCase("Corridor", 24, 5, "Spawn,NoticeBoard,RoomPlate,Poster,Locker,Keypad,LabDoor,Hide_1,Hide_2,Patrol_1,Patrol_2,Patrol_3,Patrol_4,Patrol_5")]
        [TestCase("Lab", 12, 10, "Spawn,Monitor,Usb_Red,Usb_Green,Usb_Blue,Cabinet,ExitDoor,Hide_1,Hide_2,Patrol_1,Patrol_2,Patrol_3,Patrol_4")]
        [TestCase("Ground", 40, 35, "Spawn,GateKey,Gate,Exit,Hamza,Hide_1,Hide_2,Patrol_1,Patrol_2,Patrol_3,Patrol_4")]
        public void MarkersAreReachableAndTheRoomIsEnclosed(string name, float width, float depth, string expected)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/_Project/Prefabs/Environments/{name}.prefab");
            Assert.IsNotNull(prefab);
            var room = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            var playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Player.prefab");
            var body = playerPrefab.GetComponent<CharacterController>();
            float radius = body.radius;
            float height = body.height;
            room.transform.position = Offset;
            var cameraObject = new GameObject("Collision test camera", typeof(ThirdPersonCamera));
            var target = new GameObject("Collision test target");
            try
            {
                Physics.SyncTransforms();
                Assert.IsNotNull(room.GetComponent<CampusAtmosphere>());
                Assert.IsNotNull(room.transform.Find("Post Processing"));
                Assert.Greater(room.GetComponentsInChildren<Light>().Length, 0);
                Assert.IsEmpty(room.GetComponentsInChildren<Interactable>());
                Assert.IsEmpty(room.GetComponentsInChildren<PlayerController>());
                Assert.IsEmpty(room.GetComponentsInChildren<Camera>());
                foreach (var collider in room.GetComponentsInChildren<Collider>())
                {
                    Assert.AreEqual(0, collider.gameObject.layer, collider.name);
                    Assert.IsFalse(collider.isTrigger, collider.name);
                }

                foreach (var label in room.GetComponentsInChildren<TextMesh>())
                {
                    var material = label.GetComponent<MeshRenderer>().sharedMaterial;
                    Assert.AreEqual("Campus Lockdown/World Text", material.shader.name);
                    Assert.IsTrue(material.shader.isSupported);
                    Assert.IsFalse(ShaderUtil.ShaderHasError(material.shader));
                    Assert.IsNotNull(material.mainTexture);
                }

                var markers = room.transform.Find("Markers");
                Assert.IsNotNull(markers);
                foreach (string markerName in expected.Split(','))
                {
                    var marker = markers.Find(markerName);
                    Assert.IsNotNull(marker, markerName);
                    Assert.AreEqual(1, marker.GetComponents<Component>().Length, markerName);
                }

                var reached = Reachable(markers.Find("Spawn").localPosition, width, depth, radius, height);
                foreach (Transform marker in markers)
                {
                    var position = marker.localPosition;
                    position.y = 0;
                    bool floorMarker = marker.localPosition.y < 0.1f;
                    bool accessible = reached.Exists(p =>
                    {
                        Vector3 delta = p - position;
                        if (floorMarker) return delta.magnitude <= Step;
                        return delta.magnitude <= playerPrefab.GetComponent<PlayerController>().reach &&
                            Vector3.Dot(marker.forward, delta) > 0.1f;
                    });
                    bool behindGate = name == "Ground" && (marker.name == "Exit" || marker.name == "Hamza");
                    Assert.AreEqual(!behindGate, accessible, $"{name}/{marker.name} accessibility");
                }

                if (name == "Corridor")
                {
                    foreach (string hideName in new[] { "Hide_1", "Hide_2" })
                    {
                        var hide = markers.Find(hideName);
                        var eye = Offset + new Vector3(hide.localPosition.x, 1.6f, 0);
                        Assert.IsTrue(Physics.Linecast(eye, hide.position + Vector3.up * 0.8f,
                            ThirdPersonCamera.SolidMask, QueryTriggerInteraction.Ignore), hideName);
                    }
                    var text = room.GetComponentsInChildren<TextMesh>();
                    Assert.IsTrue(System.Array.Exists(text, t => t.text.Contains("ROOM 4")));
                    Assert.IsTrue(System.Array.Exists(text, t => t.text.Contains("17\nDECEMBER")));
                    Assert.IsTrue(System.Array.Exists(text, t => t.text == "9"));
                    Assert.IsTrue(System.Array.Exists(text, t => t.text == "ROOM • DATE • LOCKER"));
                }

                if (name == "Lab")
                {
                    var sequence = room.transform.Find("Sequence Monitor");
                    Assert.IsNotNull(sequence);
                    string[] order = { "BLUE", "RED", "GREEN" };
                    for (int i = 0; i < order.Length; i++)
                    {
                        var text = System.Array.Find(sequence.GetComponentsInChildren<TextMesh>(), t => t.text == order[i]);
                        Assert.IsNotNull(text, order[i]);
                        Assert.That(text.transform.localPosition.x, Is.EqualTo((i - 1) * 0.43f).Within(0.01f));
                    }
                    var cabinet = room.transform.Find("CabinetDoor");
                    Assert.IsNotNull(cabinet);
                    Vector3 front = markers.Find("Cabinet").position;
                    Vector3 cabinetFacing = markers.Find("Cabinet").forward;
                    Assert.IsTrue(Physics.Raycast(front + cabinetFacing, -cabinetFacing, out var cabinetHit, 1.1f,
                        ThirdPersonCamera.SolidMask));
                    Assert.IsTrue(cabinetHit.transform.IsChildOf(cabinet));
                    cabinet.Rotate(0, 110, 0);
                    Physics.SyncTransforms();
                    Assert.IsFalse(Physics.Raycast(front + cabinetFacing, -cabinetFacing, 1.1f, ThirdPersonCamera.SolidMask),
                        "Cabinet opening is blocked");
                }

                if (name != "Classroom")
                {
                    var patrol = new List<Transform>();
                    foreach (Transform marker in markers)
                        if (marker.name.StartsWith("Patrol_")) patrol.Add(marker);
                    for (int i = 0; i < patrol.Count; i++)
                    {
                        Vector3 start = patrol[i].position;
                        Vector3 travel = patrol[(i + 1) % patrol.Count].position - start;
                        Assert.IsFalse(Physics.CapsuleCast(start + Vector3.up * (radius + 0.03f),
                            start + Vector3.up * (height - radius), radius, travel.normalized, travel.magnitude,
                            ThirdPersonCamera.SolidMask, QueryTriggerInteraction.Ignore), patrol[i].name);
                    }
                    foreach (string hideName in new[] { "Hide_1", "Hide_2" })
                    {
                        var hide = markers.Find(hideName);
                        Vector3 feet = hide.position;
                        Assert.IsFalse(Physics.CheckCapsule(feet + Vector3.up * (radius + 0.03f),
                            feet + Vector3.up * (height - radius), radius, ThirdPersonCamera.SolidMask), hideName);
                        Transform closest = patrol[0];
                        foreach (var point in patrol)
                            if ((point.position - feet).sqrMagnitude < (closest.position - feet).sqrMagnitude)
                                closest = point;
                        Vector3 eye = closest.position + Vector3.up * 1.6f;
                        Assert.IsTrue(Physics.Linecast(eye, feet + Vector3.up * 0.8f,
                            ThirdPersonCamera.SolidMask, QueryTriggerInteraction.Ignore), hideName);
                    }
                }

                // Test the four outer boundaries with the player capsule and the actual orbit camera.
                foreach (var direction in new[] { Vector3.right, Vector3.left, Vector3.forward, Vector3.back })
                {
                    float extent = direction.x != 0 ? width / 2 : depth / 2;
                    Vector3 feet = Offset + direction * (extent - 1);
                    Assert.IsTrue(Physics.CapsuleCast(feet + Vector3.up * (radius + 0.03f),
                        feet + Vector3.up * (height - radius), radius, direction, 2,
                        ThirdPersonCamera.SolidMask, QueryTriggerInteraction.Ignore), $"{name} has an open wall");
                    target.transform.position = feet;
                    var camera = cameraObject.GetComponent<ThirdPersonCamera>();
                    camera.target = target.transform;
                    camera.yaw = Quaternion.LookRotation(-direction).eulerAngles.y;
                    camera.pitch = 0;
                    camera.Place();
                    Assert.Less(Vector3.Dot(camera.transform.position - Offset, direction), extent - 0.1f,
                        $"{name} camera passed through a wall");
                }

                string doorName = name switch
                {
                    "Classroom" => "Door",
                    "Corridor" => "LabDoor",
                    "Lab" => "ExitDoor",
                    _ => "Gate"
                };
                var door = room.transform.Find(doorName);
                Assert.IsNotNull(door);
                if (name != "Ground")
                    Assert.That(door.Find("Door Leaf").localPosition.x, Is.EqualTo(0.6f).Within(0.01f));
                Vector3 approach = markers.Find(doorName).position;
                Vector3 facing = markers.Find(doorName).forward;
                approach.y = 0.9f;
                Assert.IsTrue(Physics.Raycast(approach + facing, -facing, out var hit, 2,
                    ThirdPersonCamera.SolidMask), "Closed door must block the opening");
                Assert.IsTrue(hit.transform.IsChildOf(door), hit.transform.name);
                door.Rotate(0, 90, 0);
                Physics.SyncTransforms();
                Assert.IsFalse(Physics.CapsuleCast(approach + facing + Vector3.down * (0.87f - radius),
                    approach + facing + Vector3.up * (height - radius - 0.9f), radius,
                    -facing, 1.4f, ThirdPersonCamera.SolidMask, QueryTriggerInteraction.Ignore),
                    "Open door must leave a player-sized passage");
                if (name == "Ground")
                {
                    var afterOpening = Reachable(markers.Find("Spawn").localPosition, width, depth, radius, height);
                    foreach (string markerName in new[] { "Exit", "Hamza" })
                    {
                        Vector3 position = markers.Find(markerName).localPosition;
                        position.y = 0;
                        Assert.IsTrue(afterOpening.Exists(p => Vector3.Distance(p, position) <= Step), markerName);
                    }
                }
            }
            finally
            {
                Object.DestroyImmediate(room);
                Object.DestroyImmediate(cameraObject);
                Object.DestroyImmediate(target);
            }
        }

        internal static List<Vector3> Reachable(Vector3 spawn, float width, float depth, float radius, float height)
        {
            var start = new Vector2Int(Mathf.RoundToInt(spawn.x / Step), Mathf.RoundToInt(spawn.z / Step));
            var visited = new HashSet<Vector2Int> { start };
            var queue = new Queue<Vector2Int>();
            var reached = new List<Vector3>();
            queue.Enqueue(start);

            while (queue.Count != 0)
            {
                var cell = queue.Dequeue();
                var position = new Vector3(cell.x * Step, 0, cell.y * Step);
                Vector3 bottom = Offset + position + Vector3.up * (radius + 0.03f);
                Vector3 top = Offset + position + Vector3.up * (height - radius);
                if (Physics.CheckCapsule(bottom, top, radius, ThirdPersonCamera.SolidMask, QueryTriggerInteraction.Ignore))
                    continue;
                reached.Add(position);
                foreach (var direction in Directions)
                {
                    var next = cell + direction;
                    if (visited.Contains(next) || Mathf.Abs(next.x * Step) >= width / 2 ||
                        Mathf.Abs(next.y * Step) >= depth / 2) continue;
                    var travel = new Vector3(direction.x, 0, direction.y);
                    if (Physics.CapsuleCast(bottom, top, radius, travel, Step,
                        ThirdPersonCamera.SolidMask, QueryTriggerInteraction.Ignore)) continue;
                    visited.Add(next);
                    queue.Enqueue(next);
                }
            }
            return reached;
        }
    }
}
