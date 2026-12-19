using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace CampusLockdown.EditorTools
{
    /// <summary>Regenerates all content from code.</summary>
    public static class ProjectBuilder
    {
        [MenuItem("Campus Lockdown/Rebuild All")]
        public static void RebuildAll()
        {
            var character = CharacterFactory.BuildPrefab();
            var player = BuildPlayer(character);
            ItemBuilder.Build();
            MenuScene.Build(character);   // saved first, so it is the scene the build starts in
            var visitor = CharacterFactory.BuildVisitor(character);
            LevelBuilder.Build(player, visitor);
            SandboxScene.Build(player, visitor);
            AssetDatabase.SaveAssets();
            EditorSceneManager.OpenScene($"{AssetStore.Root}/Scenes/MainMenu.unity");
        }

        static GameObject BuildPlayer(GameObject character)
        {
            var root = new GameObject("Player") { layer = ThirdPersonCamera.CharacterLayer };
            var body = root.AddComponent<CharacterController>();
            body.height = 1.75f;
            body.radius = 0.28f;
            body.center = new Vector3(0f, 0.9f, 0f);
            var model = (GameObject)PrefabUtility.InstantiatePrefab(character, root.transform);
            var controller = root.AddComponent<PlayerController>();
            controller.animator = model.GetComponent<ProceduralAnimator>();
            return AssetStore.SavePrefab(root, "Prefabs", "Player");
        }

        /// <summary>Puts a player, its camera and the HUD into the open scene.</summary>
        public static PlayerController AddPlayer(GameObject prefab, Vector3 position, float yaw)
        {
            var player = ((GameObject)PrefabUtility.InstantiatePrefab(prefab)).GetComponent<PlayerController>();
            player.transform.SetPositionAndRotation(position, Quaternion.Euler(0, yaw, 0));

            var camera = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener)) { tag = "MainCamera" };
            camera.GetComponent<Camera>().nearClipPlane = 0.08f;
            camera.GetComponent<Camera>().GetUniversalAdditionalCameraData().renderPostProcessing = true;
            var view = camera.AddComponent<ThirdPersonCamera>();
            view.target = player.transform;
            view.yaw = yaw;
            view.Place();
            player.view = view;

            new GameObject("Hud").AddComponent<Hud>().player = player;
            return player;
        }

        public static void SaveScene(string name)
        {
            AssetStore.Folder("Scenes");
            string path = $"{AssetStore.Root}/Scenes/{name}.unity";
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), path);
            var scenes = EditorBuildSettings.scenes.Where(s => s.path != path && s.path.StartsWith(AssetStore.Root)).ToList();
            scenes.Add(new EditorBuildSettingsScene(path, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }
    }
}
