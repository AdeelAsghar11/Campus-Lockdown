using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace CampusLockdown.Tests
{
    public class CharacterTests
    {
        static GameObject Prefab => AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Character.prefab");

        [Test]
        public void AvatarIsAValidHumanoid()
        {
            var avatar = Prefab.GetComponent<Animator>().avatar;
            Assert.IsTrue(avatar.isValid);
            Assert.IsTrue(avatar.isHuman);
        }

        [Test]
        public void DefaultLookIsFullySkinned()
        {
            var rig = Prefab.GetComponent<CharacterRig>();
            foreach (var slot in new[] { "Skin", "Face", "Hair", "Beard", "Top", "Bottom", "Waistcoat", "Shoes" })
            {
                var renderer = rig.Slot(slot);
                Assert.IsNotNull(renderer.sharedMesh, slot);
                Assert.AreEqual(renderer.bones.Length, renderer.sharedMesh.bindposes.Length, slot);
                Assert.AreEqual(renderer.sharedMesh.subMeshCount, renderer.sharedMaterials.Length, slot);
                foreach (var w in renderer.sharedMesh.boneWeights)
                    Assert.AreEqual(1f, w.weight0 + w.weight1, 0.001f, slot);
            }
        }

        [Test]
        public void HasAllAttachmentPoints()
        {
            var rig = Prefab.GetComponent<CharacterRig>();
            foreach (var point in new[] { "Head", "Face", "Wrist" }) Assert.IsNotNull(rig.AttachPoint(point), point);
        }
    }
}
