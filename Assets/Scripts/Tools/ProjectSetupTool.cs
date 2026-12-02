using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;
using System.Linq;

namespace Gridlock.Tools
{
    /// <summary>
    /// Мастер-утилита для полной настройки проекта Gridlock.
    /// Создаёт все сцены, префабы, регистрирует их в EditorBuildSettings.
    /// Меню: Tools > Gridlock > Setup Project
    /// </summary>
    public class ProjectSetupTool : EditorWindow
    {
        private bool _createScenes = true;
        private bool _createPrefabs = true;
        private bool _registerScenes = true;
        private bool _createLevelFolder = true;

        [MenuItem("Tools/Gridlock/Setup Project")]
        public static void ShowWindow()
        {
            var window = GetWindow<ProjectSetupTool>("Project Setup");
            window.minSize = new Vector2(400, 350);
            window.Show();
        }

        private void OnGUI()
        {
            GUILayout.Space(10);
            EditorGUILayout.LabelField("Project Setup", EditorStyles.boldLabel);
            GUILayout.Label("Full project setup: scenes, prefabs, registration.", EditorStyles.wordWrappedLabel);
            GUILayout.Space(10);

            _createScenes = EditorGUILayout.Toggle("Create Scenes", _createScenes);
            _createPrefabs = EditorGUILayout.Toggle("Create Prefabs", _createPrefabs);
            _registerScenes = EditorGUILayout.Toggle("Register Scenes", _registerScenes);
            _createLevelFolder = EditorGUILayout.Toggle("Create Levels Folder", _createLevelFolder);

            GUILayout.Space(15);

            if (GUILayout.Button("SETUP EVERYTHING", GUILayout.Height(40)))
            {
                SetupEverything();
            }

            GUILayout.Space(10);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Create Scenes Only"))
            {
                CreateScenesOnly();
            }
            if (GUILayout.Button("Create Prefabs Only"))
            {
                CreatePrefabsOnly();
            }
            GUILayout.EndHorizontal();

            GUILayout.Space(10);
            GUILayout.Label("Scenes:\n- MainMenu: Main menu\n- LevelSelect: Level selection\n- Game: Gameplay scene\n- LevelGenerator: Level generator", EditorStyles.wordWrappedMiniLabel);
        }

        private void SetupEverything()
        {
            if (_createLevelFolder)
                CreateLevelsFolder();

            if (_createPrefabs)
                CreatePrefabsOnly();

            if (_createScenes)
                CreateScenesOnly();

            if (_registerScenes)
                RegisterAllScenes();

            EditorUtility.DisplayDialog("Setup Complete",
                "Project setup complete!\n\n" +
                "Scenes created:\n" +
                "- MainMenu\n" +
                "- LevelSelect\n" +
                "- Game\n" +
                "- LevelGenerator\n\n" +
                "Now open MainMenu scene and play!",
                "OK");
        }

        private void CreateLevelsFolder()
        {
            string path = "Assets/Levels";
            if (!AssetDatabase.IsValidFolder(path))
            {
                AssetDatabase.CreateFolder("Assets", "Levels");
                Debug.Log($"Created folder: {path}");
            }
        }

        private void CreateScenesOnly()
        {
            CreateLevelsFolder();

            MainMenuSceneCreator.CreateScene();
            LevelSelectSceneCreator.CreateScene();
            GameSceneCreator.CreateScene();
            LevelGeneratorSceneCreator.CreateScene();

            RegisterAllScenes();

            Debug.Log("All scenes created!");
        }

        private void CreatePrefabsOnly()
        {
            AllPrefabsCreator.CreateAll();
            Debug.Log("All prefabs created!");
        }

        private void RegisterAllScenes()
        {
            SceneSetupTool.RegisterScenesInBuildSettings();
            Debug.Log("All scenes registered in EditorBuildSettings!");
        }
    }
}
