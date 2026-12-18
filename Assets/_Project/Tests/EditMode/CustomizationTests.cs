using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using Manager = CampusLockdown.CharacterCustomizationManager;

namespace CampusLockdown.Tests
{
    public class CustomizationTests
    {
        string saved;
        CharacterRig rig;

        [SetUp]
        public void SetUp()
        {
            saved = PlayerPrefs.HasKey(Manager.Key) ? PlayerPrefs.GetString(Manager.Key) : null;
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Character.prefab");
            rig = Object.Instantiate(prefab).GetComponent<CharacterRig>();
        }

        [TearDown]
        public void TearDown()
        {
            if (saved == null) PlayerPrefs.DeleteKey(Manager.Key);
            else PlayerPrefs.SetString(Manager.Key, saved);
            Object.DestroyImmediate(rig.gameObject);
        }

        // What the character looks like: every mesh, material and colour on it.
        string Look()
        {
            var block = new MaterialPropertyBlock();
            return string.Join("|", rig.GetComponentsInChildren<Renderer>().SelectMany(r =>
                r.sharedMaterials.Select((material, i) =>
                {
                    r.GetPropertyBlock(block, i);
                    var mesh = r is SkinnedMeshRenderer skinned ? skinned.sharedMesh : r.GetComponent<MeshFilter>().sharedMesh;
                    return $"{(mesh ? mesh.name : "-")}:{material.name}:{(block.isEmpty ? "" : block.GetColor("_BaseColor").ToString())}";
                })));
        }

        [Test]
        public void EveryCategoryOffersAtLeastTwoDistinctLooks()
        {
            foreach (var category in Manager.Categories)
            {
                var options = Manager.Options(category);
                Assert.GreaterOrEqual(options.Length, 2, category.ToString());
                var looks = options.Select(option =>
                {
                    var look = Manager.Defaults();
                    look[(int)category] = option;
                    Manager.Apply(rig, look);
                    return Look();
                }).ToArray();
                Assert.AreEqual(looks.Length, looks.Distinct().Count(), category + " has options that look the same");
            }
        }

        [Test]
        public void EveryOptionFitsTheRig()
        {
            foreach (var category in Manager.Categories)
            foreach (var option in Manager.Options(category))
            {
                var look = Manager.Defaults();
                look[(int)category] = option;
                Manager.Apply(rig, look);
                foreach (var slot in rig.slots.Where(s => s.sharedMesh != null))
                {
                    Assert.AreEqual(slot.bones.Length, slot.sharedMesh.bindposes.Length, option.name);
                    Assert.AreEqual(slot.sharedMesh.subMeshCount, slot.sharedMaterials.Length, option.name);
                }
                foreach (var point in rig.attachPoints) Assert.LessOrEqual(point.childCount, 1, option.name);
            }
        }

        [Test]
        public void ASavedLookComesBack()
        {
            var chosen = Manager.Categories.Select(c => Manager.Options(c)[1]).ToArray();
            Manager.Save(chosen);
            CollectionAssert.AreEqual(chosen, Manager.Load());
        }

        [Test]
        public void MissingOrDamagedSavesGiveTheDefault()
        {
            PlayerPrefs.DeleteKey(Manager.Key);
            CollectionAssert.AreEqual(Manager.Defaults(), Manager.Load());
            PlayerPrefs.SetString(Manager.Key, "not json");
            CollectionAssert.AreEqual(Manager.Defaults(), Manager.Load());
        }
    }
}
