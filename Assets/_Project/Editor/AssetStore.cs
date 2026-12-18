using System.IO;
using UnityEditor;
using UnityEngine;

namespace CampusLockdown.EditorTools
{
    /// <summary>Creates or updates generated assets in place, so their GUIDs survive a rebuild.</summary>
    public static class AssetStore
    {
        public const string Root = "Assets/_Project";

        public static void Folder(string relative)
        {
            string path = Root + "/" + relative;
            if (AssetDatabase.IsValidFolder(path)) return;
            Directory.CreateDirectory(path);
            AssetDatabase.Refresh();
        }

        public static T Save<T>(T source, string folder, string fileName) where T : Object
        {
            Folder(folder);
            string path = $"{Root}/{folder}/{fileName}";
            source.name = Path.GetFileNameWithoutExtension(fileName);
            var existing = AssetDatabase.LoadAssetAtPath<T>(path);
            if (existing == null)
            {
                AssetDatabase.CreateAsset(source, path);
                return source;
            }
            // CopySerialized leaves stale skinning data when a mesh changes size, so meshes are rewritten.
            if (source is Mesh mesh) Overwrite((Mesh)(Object)existing, mesh);
            else EditorUtility.CopySerialized(source, existing);
            EditorUtility.SetDirty(existing);
            return existing;
        }

        static void Overwrite(Mesh target, Mesh source)
        {
            target.Clear();
            target.SetVertices(source.vertices);
            target.subMeshCount = source.subMeshCount;
            for (int i = 0; i < source.subMeshCount; i++) target.SetTriangles(source.GetTriangles(i), i);
            target.boneWeights = source.boneWeights;
            target.bindposes = source.bindposes;
            target.normals = source.normals;
            target.bounds = source.bounds;
        }

        public static GameObject SavePrefab(GameObject instance, string folder, string name)
        {
            Folder(folder);
            var prefab = PrefabUtility.SaveAsPrefabAsset(instance, $"{Root}/{folder}/{name}.prefab");
            Object.DestroyImmediate(instance);
            return prefab;
        }

        public static Material Material(string name, Color color, float smoothness = 0.1f, Color? emission = null)
        {
            // Edited in place: a fresh material would drop what Unity adds on import and churn the file.
            var existing = AssetDatabase.LoadAssetAtPath<Material>($"{Root}/Art/Materials/{name}.mat");
            var material = existing != null ? existing : new Material(Shader.Find("Universal Render Pipeline/Lit"));
            material.SetColor("_BaseColor", color);
            material.SetFloat("_Smoothness", smoothness);
            if (emission.HasValue)
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", emission.Value);
            }
            if (existing == null) return Save(material, "Art/Materials", name + ".mat");
            EditorUtility.SetDirty(existing);
            return existing;
        }

        public static Color Hex(string hex)
        {
            ColorUtility.TryParseHtmlString("#" + hex, out var color);
            return color;
        }
    }
}
