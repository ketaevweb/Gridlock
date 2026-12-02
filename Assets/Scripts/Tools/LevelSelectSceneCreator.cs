using UnityEngine;
using UnityEngine.EventSystems;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Gridlock.Tools
{
    /// <summary>
    /// Создаёт сцену выбора уровней с сеткой кнопок.
    /// Меню: Tools/Gridlock/Create Level Select Scene
    /// </summary>
    public class LevelSelectSceneCreator : EditorWindow
    {
        private const string ScenePath = "Assets/Scenes/LevelSelect.unity";

        [MenuItem("Tools/Gridlock/Create Level Select Scene")]
        public static void CreateScene()
        {
            if (System.IO.File.Exists(ScenePath))
            {
                EditorUtility.DisplayDialog("Scene Exists", "LevelSelect scene already exists!", "OK");
                return;
            }

            string dir = System.IO.Path.GetDirectoryName(ScenePath);
            if (!System.IO.Directory.Exists(dir))
                System.IO.Directory.CreateDirectory(dir);

            Scene newScene = EditorSceneManager.NewScene(new NewSceneSetup(), NewSceneMode.Single);
            EditorSceneManager.SaveScene(newScene, ScenePath);
            EditorSceneManager.OpenScene(ScenePath);

            SetupLevelSelectScene();
            EditorSceneManager.SaveScene(newScene);

            Debug.Log("LevelSelect scene created successfully!");
            EditorUtility.DisplayDialog("Success", "LevelSelect scene created!", "OK");
        }

        private static void SetupLevelSelectScene()
        {
            // 1. Canvas
            GameObject canvasGO = new GameObject("Canvas");
            Canvas canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGO.AddComponent<CanvasScaler>();
            canvasGO.AddComponent<GraphicRaycaster>();

            // 2. EventSystem
            GameObject esGO = new GameObject("EventSystem");
            esGO.AddComponent<EventSystem>();

            // 3. Background
            GameObject bgGO = new GameObject("Background");
            bgGO.transform.SetParent(canvasGO.transform);
            Image bgImage = bgGO.AddComponent<Image>();
            bgImage.color = new Color(0.19f, 0.3f, 0.48f);
            RectTransform bgRect = bgGO.GetComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.offsetMin = Vector2.zero;
            bgRect.offsetMax = Vector2.zero;

            // 4. Title
            GameObject titleGO = new GameObject("Title");
            titleGO.transform.SetParent(canvasGO.transform);
            Text titleText = titleGO.AddComponent<Text>();
            titleText.text = "Уровни";
            titleText.fontSize = 36;
            titleText.color = Color.white;
            RectTransform titleRect = titleGO.GetComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0.5f, 1f);
            titleRect.anchorMax = new Vector2(0.5f, 1f);
            titleRect.anchoredPosition = new Vector2(0, -30);
            titleRect.sizeDelta = new Vector2(400, 60);

            // 5. Container
            GameObject containerGO = new GameObject("LevelsContainer");
            containerGO.transform.SetParent(canvasGO.transform);
            RectTransform containerRect = containerGO.AddComponent<RectTransform>();
            containerRect.anchorMin = new Vector2(0.1f, 0.15f);
            containerRect.anchorMax = new Vector2(0.9f, 0.85f);
            containerRect.offsetMin = new Vector2(10, 10);
            containerRect.offsetMax = new Vector2(-10, -10);

            GridLayoutGroup gridLayout = containerGO.AddComponent<GridLayoutGroup>();
            gridLayout.cellSize = new Vector2(80, 80);
            gridLayout.spacing = new Vector2(10, 10);
            gridLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            gridLayout.constraintCount = 5;
            gridLayout.startAxis = GridLayoutGroup.Axis.Horizontal;

            // 6. Back button
            GameObject backGO = CreateButton(canvasGO, "Back", new Vector3(-350, -200, 0));

            // 7. LevelSelectUI
            GameObject uiGO = new GameObject("LevelSelectUI");
            Gridlock.Flow.LevelSelectUI levelSelectUI = uiGO.AddComponent<Gridlock.Flow.LevelSelectUI>();
            levelSelectUI.levelsContainer = containerGO.transform;
            levelSelectUI.backButton = backGO.GetComponent<Button>();
            levelSelectUI.levelsTitle = titleText;
            levelSelectUI.columns = 5;
            levelSelectUI.maxLevels = 15;

            // Load LevelButtonPrefab
            string levelButtonPath = "Assets/Prefabs/LevelButtonPrefab.prefab";
            if (System.IO.File.Exists(levelButtonPath))
            {
                levelSelectUI.levelButtonPrefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(levelButtonPath);
            }

            // 8. Managers
            GameObject gmGO = new GameObject("GameManager");
            gmGO.AddComponent<Gridlock.Flow.GameManager>();

            GameObject smGO = new GameObject("SceneManager");
            smGO.AddComponent<Gridlock.Flow.SceneManager>();
        }

        private static GameObject CreateButton(GameObject parent, string name, Vector3 position)
        {
            GameObject buttonGO = new GameObject($"{name} Button");
            buttonGO.transform.SetParent(parent.transform);
            buttonGO.transform.localScale = Vector3.one;

            RectTransform rect = buttonGO.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(120, 40);

            Button button = buttonGO.AddComponent<Button>();
            button.colors = new ColorBlock()
            {
                normalColor = new Color(0.3f, 0.5f, 0.8f),
                highlightedColor = new Color(0.4f, 0.6f, 0.9f),
                pressedColor = new Color(0.2f, 0.4f, 0.7f)
            };

            GameObject bgGO = new GameObject("Background");
            bgGO.transform.SetParent(buttonGO.transform);
            bgGO.transform.localScale = Vector3.one;
            bgGO.transform.localPosition = Vector3.zero;
            Image bgImage = bgGO.AddComponent<Image>();
            bgImage.color = new Color(0.3f, 0.5f, 0.8f);
            RectTransform bgRect = bgGO.GetComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.offsetMin = Vector2.zero;
            bgRect.offsetMax = Vector2.zero;

            GameObject textGO = new GameObject("Text");
            textGO.transform.SetParent(buttonGO.transform);
            textGO.transform.localScale = Vector3.one;
            textGO.transform.localPosition = Vector3.zero;
            Text text = textGO.AddComponent<Text>();
            text.text = name;
            text.fontSize = 16;
            text.color = Color.white;
            RectTransform textRect = textGO.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = new Vector2(5, 0);
            textRect.offsetMax = new Vector2(-5, 0);

            return buttonGO;
        }
    }
}
