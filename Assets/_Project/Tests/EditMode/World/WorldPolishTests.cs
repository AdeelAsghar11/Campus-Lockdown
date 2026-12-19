using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace CampusLockdown.Tests
{
    public class WorldPolishTests
    {
        [TestCase("Level1_Classroom", "Classroom")]
        [TestCase("Level2_Corridor", "Corridor")]
        [TestCase("Level3_Lab", "Lab")]
        [TestCase("Level4_Gate", "Ground")]
        public void ExistingLevelsRetainTheirEnvironmentBindings(string sceneName, string environmentName)
        {
            var scene = EditorSceneManager.OpenPreviewScene($"Assets/_Project/Scenes/{sceneName}.unity");
            try
            {
                var roots = scene.GetRootGameObjects();
                var environment = roots.Single(root => root.name == environmentName).transform;
                var markers = environment.Find("Markers");
                Assert.IsNotNull(markers);

                foreach (var door in roots.SelectMany(root => root.GetComponentsInChildren<Door>()))
                {
                    Assert.IsNotNull(door.leaf, door.name);
                    Assert.AreSame(environment.Find(door.leaf.name), door.leaf, door.name);
                }
                foreach (var cabinet in roots.SelectMany(root => root.GetComponentsInChildren<UsbCabinet>()))
                    Assert.AreSame(environment.Find("CabinetDoor"), cabinet.leaf);
                foreach (var hide in roots.SelectMany(root => root.GetComponentsInChildren<HidingSpot>()))
                    Assert.AreSame(markers.Find(hide.name), hide.hidePoint, hide.name);
                foreach (var guard in roots.SelectMany(root => root.GetComponentsInChildren<GuardAI>()))
                    for (int i = 0; i < guard.waypoints.Length; i++)
                        Assert.AreSame(markers.Find("Patrol_" + (i + 1)), guard.waypoints[i]);

                var surface = environment.Find(environmentName == "Ground" ? "Main Path" : "Floor");
                var texture = surface.GetComponent<MeshRenderer>().sharedMaterial.GetTexture("_BaseMap") as Texture2D;
                Assert.IsNotNull(texture, "The rebuilt floor uses its procedural surface texture.");
                Assert.Greater(texture.mipmapCount, 1);
            }
            finally { EditorSceneManager.ClosePreviewScene(scene); }
        }
    }
}
