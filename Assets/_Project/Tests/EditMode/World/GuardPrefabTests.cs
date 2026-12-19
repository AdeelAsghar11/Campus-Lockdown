using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace CampusLockdown.Tests
{
    public class GuardPrefabTests
    {
        [Test]
        public void GuardUsesSharedCharacterAndHasTorch()
        {
            const string path = "Assets/_Project/Prefabs/Guard/Guard.prefab";
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            Assert.IsNotNull(prefab);
            var root = PrefabUtility.LoadPrefabContents(path);
            try
            {
                var guard = root.GetComponent<GuardAI>();
                Assert.IsNotNull(guard);
                Assert.AreEqual(20f, guard.cycleSeconds);
                Assert.AreEqual(ThirdPersonCamera.CharacterLayer, root.layer);
                Assert.IsEmpty(root.GetComponentsInChildren<PlayerController>());
                var character = root.transform.Find("Character").gameObject;
                Assert.IsTrue(PrefabUtility.IsAnyPrefabInstanceRoot(character));
                var source = PrefabUtility.GetCorrespondingObjectFromSource(character);
                Assert.AreEqual("Assets/_Project/Prefabs/Character.prefab", AssetDatabase.GetAssetPath(source));
                Assert.IsFalse(PrefabUtility.HasPrefabInstanceAnyOverrides(character, false));
                Assert.IsNotNull(character.GetComponent<ProceduralAnimator>());

                var torch = root.transform.Find("Torch/Torch Light").GetComponent<Light>();
                Assert.AreEqual(LightType.Spot, torch.type);
                Assert.IsTrue(torch.enabled);
                Assert.AreEqual(guard.visionRange, torch.range);
                Assert.AreEqual(guard.fieldOfView, torch.spotAngle);
                Assert.AreNotEqual(LightShadows.None, torch.shadows);
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }
    }
}
