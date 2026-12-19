using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace CampusLockdown.Tests
{
    public class FacultyEnvironmentTests
    {
        static readonly Vector3 Offset = new Vector3(1000, 0, 0);
        const int Solids = ThirdPersonCamera.SolidMask;

        [TestCase("Offices", 24, 9, "Spawn,OfficeKey,Timetable,OfficeDoor,Drawer,LibraryDoor,Photo,Camera_1,Hide_1,Hide_2,Patrol_1,Patrol_2,Patrol_3,Patrol_4")]
        [TestCase("Library", 16, 12, "Spawn,Shelf_1,Shelf_2,Shelf_3,Shelf_4,MemoryTable,MemoryGirl,LabDoor,Photo,Hide_1,Hide_2,Patrol_1,Patrol_2,Patrol_3,Patrol_4")]
        public void NewRoomsFollowTheContractAndHaveWalkableLayouts(string name, float width, float depth, string expected)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/_Project/Prefabs/Environments/{name}.prefab");
            Assert.IsNotNull(prefab);
            var room = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            room.transform.position = Offset;
            try
            {
                var markers = room.transform.Find("Markers");
                Assert.IsNotNull(markers);
                CollectionAssert.AreEquivalent(expected.Split(','), markers.Cast<Transform>().Select(m => m.name));
                Assert.IsTrue(markers.Cast<Transform>().All(m => m.GetComponents<Component>().Length == 1));
                Assert.IsNotNull(room.GetComponent<CampusAtmosphere>());
                Assert.IsNotNull(room.transform.Find("Post Processing"));
                Assert.IsNotEmpty(room.GetComponentsInChildren<Light>());
                Assert.IsEmpty(room.GetComponentsInChildren<Interactable>());
                Assert.IsEmpty(room.GetComponentsInChildren<PlayerController>());
                Assert.IsEmpty(room.GetComponentsInChildren<GuardAI>());
                Assert.IsEmpty(room.GetComponentsInChildren<SecurityCamera>());
                CollectionAssert.IsEmpty(room.GetComponentsInChildren<Collider>().Where(c => c.isTrigger || c.gameObject.layer != 0));

                Physics.SyncTransforms();
                if (name == "Offices")
                {
                    string[] faculty = { "Dr Jamal Hussain Shah", "Dr Faisal Azam", "Dr Saeed Ur Rehman",
                        "Ms. Maha Rasheed", "Dr Huma Farooq", "Mr Ikram Ul Haq", "Mr Amjad Usman" };
                    var labels = room.GetComponentsInChildren<TextMesh>();
                    CollectionAssert.AreEquivalent(faculty, labels.Where(t => t.name == "Faculty Name").Select(t => t.text));
                    Assert.AreEqual("CSC 000", labels.Single(t => t.name == "Course Code").text);
                    Assert.IsNotNull(room.transform.Find("Drawer/Drawer Front"));
                    var camera = markers.Find("Camera_1");
                    Assert.AreEqual(2.4f, camera.localPosition.y);
                    Vector3 doorway = markers.Find("OfficeDoor").position + Vector3.up * 1.25f;
                    Assert.Less(Vector3.Angle(camera.forward, doorway - camera.position), 15f);
                    CheckDoor(room.transform, markers.Find("OfficeDoor"));
                    CheckDoor(room.transform, markers.Find("LibraryDoor"));
                }
                else
                {
                    CheckDoor(room.transform, markers.Find("LabDoor"));
                    var books = room.transform.Find("Bookshelf 1/LibraryBooks").GetComponent<MeshFilter>().sharedMesh;
                    Assert.IsNotNull(books);
                    Assert.Greater(books.vertexCount, 0);
                    for (int i = 2; i <= 4; i++)
                        Assert.AreSame(books, room.transform.Find($"Bookshelf {i}/LibraryBooks").GetComponent<MeshFilter>().sharedMesh);
                    var chair = room.transform.Find("Window Chair/Seat");
                    var seat = chair.GetComponent<Renderer>().bounds;
                    var girl = markers.Find("MemoryGirl");
                    Assert.AreEqual(0.46f, seat.max.y - girl.position.y, 0.001f);
                    Assert.That(Vector3.Dot(girl.forward, markers.Find("MemoryTable").position - girl.position), Is.GreaterThan(1f));
                    Assert.IsFalse(Physics.CheckCapsule(girl.position + Vector3.up * 0.63f, girl.position + Vector3.up * 1.12f,
                        0.6f, Solids, QueryTriggerInteraction.Ignore));
                }

                var player = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Player.prefab");
                var body = player.GetComponent<CharacterController>();
                float reach = player.GetComponent<PlayerController>().reach;
                var accessible = EnvironmentTests.Reachable(markers.Find("Spawn").localPosition, width, depth, body.radius, body.height);
                foreach (Transform marker in markers)
                {
                    Vector3 at = marker.localPosition;
                    at.y = 0;
                    bool doorway = marker.name.EndsWith("Door");
                    Assert.IsTrue(accessible.Exists(p => doorway || marker.localPosition.y < 0.1f
                        ? Vector3.Distance(p, at) < 0.32f
                        : Vector3.Distance(p, at) <= reach && Vector3.Dot(marker.forward, p - at) > 0.1f), marker.name);
                }
                var patrol = markers.Cast<Transform>().Where(m => m.name.StartsWith("Patrol_")).ToArray();
                for (int i = 0; i < patrol.Length; i++)
                {
                    Vector3 from = patrol[i].position;
                    Vector3 travel = patrol[(i + 1) % patrol.Length].position - from;
                    Assert.IsFalse(Physics.CapsuleCast(from + Vector3.up * (body.radius + 0.03f),
                        from + Vector3.up * (body.height - body.radius), body.radius, travel.normalized,
                        travel.magnitude, Solids, QueryTriggerInteraction.Ignore), patrol[i].name);
                }
            }
            finally { Object.DestroyImmediate(room); }
        }

        static void CheckDoor(Transform room, Transform marker)
        {
            Assert.AreEqual(0f, marker.localPosition.y);
            var leaf = room.Find(marker.name);
            Assert.IsNotNull(leaf);
            Vector3 start = marker.position + marker.forward * 0.95f;
            Assert.IsTrue(Physics.Raycast(start + Vector3.up * 1.08f, -marker.forward, out var hit, 1.7f, Solids));
            Assert.IsTrue(hit.transform.IsChildOf(leaf));
            leaf.Rotate(0, 90, 0);
            Physics.SyncTransforms();
            Assert.IsFalse(Physics.CapsuleCast(start + Vector3.up * 0.63f, start + Vector3.up * 1.15f,
                0.6f, -marker.forward, 1.7f, Solids, QueryTriggerInteraction.Ignore), marker.name);
        }

        [Test]
        public void CorridorDirectionsAndCameraPrefabFollowTheContract()
        {
            var corridor = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Environments/Corridor.prefab");
            var text = corridor.GetComponentsInChildren<TextMesh>();
            Assert.AreEqual("FACULTY  |  ROOM 4", text.Single(t => t.name == "Room Number").text);
            Assert.AreEqual("FACULTY BLOCK  >", text.Single(t => t.name == "Directory Label").text);
            Assert.IsTrue(text.Any(t => t.name == "Notice Text" && t.text.Contains("faculty")));

            var camera = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Guard/SecurityCamera.prefab");
            Assert.IsNotNull(camera);
            Assert.IsNotNull(camera.GetComponent<SecurityCamera>());
            Assert.AreEqual(LightType.Spot, camera.transform.Find("Head/Viewing Light").GetComponent<Light>().type);
        }
    }
}
