using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace CampusLockdown.EditorTools
{
    /// <summary>The first scene: a lit character in front of the campus, menus built at runtime on the left.</summary>
    public static class MenuScene
    {
        public static void Build(GameObject characterPrefab)
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var floor = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            floor.name = "Podium";
            floor.transform.position = new Vector3(0f, -0.05f, 0f);
            floor.transform.localScale = new Vector3(1.3f, 0.05f, 1.3f);
            floor.GetComponent<Renderer>().sharedMaterial = AssetStore.Material("Podium", AssetStore.Hex("2A3048"), 0.3f);

            var character = (GameObject)PrefabUtility.InstantiatePrefab(characterPrefab);
            character.transform.rotation = Quaternion.Euler(0f, 180f, 0f);   // facing the camera

            var camera = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener)) { tag = "MainCamera" }
                .GetComponent<Camera>();
            camera.transform.position = CustomizationScreen.FullBody;
            camera.fieldOfView = 40f;
            camera.nearClipPlane = 0.08f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = AssetStore.Hex("0B0E1A");

            void Sun(string name, string hex, float intensity, Vector3 euler, LightShadows shadows)
            {
                var light = new GameObject(name).AddComponent<Light>();
                light.type = LightType.Directional;
                light.color = AssetStore.Hex(hex);
                light.intensity = intensity;
                light.shadows = shadows;
                light.transform.rotation = Quaternion.Euler(euler);
            }
            Sun("Key", "FFE6C8", 1.3f, new Vector3(30f, 25f, 0f), LightShadows.Soft);
            Sun("Rim", "7F9BFF", 0.9f, new Vector3(20f, -140f, 0f), LightShadows.None);
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = AssetStore.Hex("5A6074");

            CampusBackdrop.Build();
            // distance fades into the night sky
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = camera.backgroundColor;
            RenderSettings.fogStartDistance = 18f;
            RenderSettings.fogEndDistance = 75f;

            var menu = new GameObject("Menu").AddComponent<MainMenu>();
            menu.character = character.GetComponent<CharacterRig>();
            menu.view = camera;
            ProjectBuilder.SaveScene("MainMenu");
        }
    }
}
