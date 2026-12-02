using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.Linq;

namespace Gridlock.Tools
{
    /// <summary>
    /// Editor-утилита для регистрации всех сцен проекта в EditorBuildSettings.
    /// Меню: Tools > Gridlock > Setup Scenes
    /// </summary>
    public class SceneSetupTool : EditorWindow
    {
        private const string MainMenuPath = "Assets/Scenes/MainMenu.unity";
        private const string LevelSelectPath = "Assets/Scenes/LevelSelect.unity";
        private const string GamePath = "Assets/Scenes/Game.unity";
        private const string LevelGeneratorPath = "Assets/Scenes/LevelGenerator.unity";

        [MenuItem("Tools/Gridlock/Setup Scenes")]
        public static void ShowWindow()
        {
            var window = GetWindow<SceneSetupTool>("Scene Setup");
            window.minSize = new Vector2(400, 300);
            window.Show();
        }

        private void OnGUI()
        {
            GUILayout.Space(10);
            EditorGUILayout.LabelField("Scene Setup", EditorStyles.boldLabel);
            GUILayout.Label("Register scenes in EditorBuildSettings", EditorStyles.wordWrappedLabel);
            GUILayout.Space(10);

            if (GUILayout.Button("Create All Scenes", GUILayout.Height(30)))
            {
                CreateAllScenes();
            }

            if (GUILayout.Button("Register Scenes", GUILayout.Height(30)))
            {
                RegisterScenes();
            }

            GUILayout.Space(10);
            EditorGUILayout.LabelField("Scene Status:", EditorStyles.boldLabel);

            string[] scenePaths = { MainMenuPath, LevelSelectPath, GamePath, LevelGeneratorPath };
            string[] sceneNames = { "MainMenu", "LevelSelect", "Game", "LevelGenerator" };

            for (int i = 0; i < scenePaths.Length; i++)
            {
                bool exists = System.IO.File.Exists(scenePaths[i]);
                bool registered = IsSceneRegistered(scenePaths[i]);

                GUILayout.BeginHorizontal();
                GUILayout.Label(sceneNames[i], GUILayout.Width(100));
                GUILayout.Label(exists ? "OK Exists" : "Missing", GUILayout.Width(80));
                GUILayout.Label(registered ? "Registered" : "Not Registered", GUILayout.Width(120));
                GUILayout.EndHorizontal();
            }
        }

        private void CreateAllScenes()
        {
            string[] paths = { MainMenuPath, LevelSelectPath, GamePath, LevelGeneratorPath };

            foreach (var path in paths)
            {
                string dir = System.IO.Path.GetDirectoryName(path);
                if (!System.IO.Directory.Exists(dir))
                    System.IO.Directory.CreateDirectory(dir);

                if (!System.IO.File.Exists(path))
                {
                    Scene scene = EditorSceneManager.NewScene(new NewSceneSetup(), NewSceneMode.Single);
                    EditorSceneManager.SaveScene(scene, path);
                    Debug.Log($"Created scene: {path}");
                }
            }

            RegisterScenes();
            EditorUtility.DisplayDialog("Scene Setup", "All scenes created and registered!", "OK");
        }

        private void RegisterScenes()
        {
            RegisterScenesInBuildSettings();
        }

        private bool IsSceneRegistered(string path)
        {
            foreach (var scene in EditorBuildSettings.scenes)
            {
                if (scene.path == path)
                    return true;
            }
            return false;
        }

        public static void RegisterScenesInBuildSettings()
        {
            string[] scenePaths = { MainMenuPath, LevelSelectPath, GamePath, LevelGeneratorPath };

            var scenes = new System.Collections.Generic.List<EditorBuildSettingsScene>();

            foreach (var scene in EditorBuildSettings.scenes)
            {
                if (!scenePaths.Any(p => p == scene.path))
                    scenes.Add(scene);
            }

            foreach (var path in scenePaths)
            {
                scenes.Add(new EditorBuildSettingsScene(path, true));
            }

            EditorBuildSettings.scenes = scenes.ToArray();
            EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();

            Debug.Log("Scenes registered in EditorBuildSettings!");
        }
    }
}
