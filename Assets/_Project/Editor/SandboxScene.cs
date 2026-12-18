using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace CampusLockdown.EditorTools
{
    /// <summary>A plain test room for movement, camera and interaction. Not part of the story.</summary>
    public static class SandboxScene
    {
        public static void Build(GameObject playerPrefab)
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var floor = AssetStore.Material("SandboxFloor", AssetStore.Hex("3C4250"));
            var wall = AssetStore.Material("SandboxWall", AssetStore.Hex("7D8294"));
            var accent = AssetStore.Material("SandboxAccent", AssetStore.Hex("C7651D"));

            GameObject Box(string name, Vector3 centre, Vector3 size, Material material)
            {
                var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
                box.name = name;
                box.transform.position = centre;
                box.transform.localScale = size;
                box.GetComponent<Renderer>().sharedMaterial = material;
                return box;
            }

            Box("Floor", new Vector3(0, -0.1f, 0), new Vector3(12, 0.2f, 12), floor);
            Box("WallNorth", new Vector3(0, 1.6f, 6), new Vector3(12, 3.2f, 0.3f), wall);
            Box("WallSouth", new Vector3(0, 1.6f, -6), new Vector3(12, 3.2f, 0.3f), wall);
            Box("WallEast", new Vector3(6, 1.6f, 0), new Vector3(0.3f, 3.2f, 12), wall);
            Box("WallWest", new Vector3(-6, 1.6f, 0), new Vector3(0.3f, 3.2f, 12), wall);
            var crate = Box("Crate", new Vector3(2.5f, 0.4f, 1f), Vector3.one * 0.8f, accent).AddComponent<Inspectable>();
            crate.line = "Just a crate. My laptop is definitely not in here.";

            var sun = new GameObject("Moonlight").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = AssetStore.Hex("C9D4FF");
            sun.intensity = 1.1f;
            sun.shadows = LightShadows.Soft;
            sun.transform.rotation = Quaternion.Euler(48, -30, 0);
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = AssetStore.Hex("565C70");

            ProjectBuilder.AddPlayer(playerPrefab, new Vector3(0, 0.02f, -2f), 0f);
            ProjectBuilder.SaveScene("Sandbox");
        }
    }
}
