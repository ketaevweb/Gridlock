using UnityEngine;
using UnityEngine.EventSystems;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Gridlock.Tools
{
    /// <summary>
    /// Создаёт игровую сцену с HUD, LevelManager, InputController и панелью победы.
    /// Меню: Tools > Gridlock > Create Game Scene
    /// </summary>
    public class GameSceneCreator : EditorWindow
    {
        private const string ScenePath = "Assets/Scenes/Game.unity";

        [MenuItem("Tools/Gridlock/Create Game Scene")]
        public static void CreateScene()
        {
            if (System.IO.File.Exists(ScenePath))
            {
                EditorUtility.DisplayDialog("Scene Exists", "Game scene already exists!", "OK");
                return;
            }

            string dir = System.IO.Path.GetDirectoryName(ScenePath);
            if (!System.IO.Directory.Exists(dir))
                System.IO.Directory.CreateDirectory(dir);

            Scene newScene = EditorSceneManager.NewScene(new NewSceneSetup(), NewSceneMode.Single);
            EditorSceneManager.SaveScene(newScene, ScenePath);
            EditorSceneManager.OpenScene(ScenePath);

            SetupGameScene();
            EditorSceneManager.SaveScene(newScene);

            Debug.Log("Game scene created successfully!");
            EditorUtility.DisplayDialog("Success", "Game scene created! Assign blockPrefab in the scene.", "OK");
        }

        private static void SetupGameScene()
        {
            // 1. Camera
            GameObject mainCamGO = new GameObject("Main Camera");
            mainCamGO.tag = "MainCamera";
            Camera cam = mainCamGO.AddComponent<Camera>();
            cam.orthographicSize = 5f;
            cam.backgroundColor = new Color(0.19f, 0.3f, 0.48f);
            mainCamGO.transform.position = new Vector3(2.5f, -2.5f, -10f);

            // 2. HUD Canvas
            GameObject canvasGO = new GameObject("HUD Canvas");
            Canvas canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGO.AddComponent<CanvasScaler>();
            canvasGO.AddComponent<GraphicRaycaster>();

            // 3. EventSystem
            GameObject esGO = new GameObject("EventSystem");
            esGO.AddComponent<EventSystem>();

            // 4. HUD Top Bar
            GameObject topBarGO = new GameObject("TopBar");
            topBarGO.transform.SetParent(canvasGO.transform);
            RectTransform topBarRect = topBarGO.AddComponent<RectTransform>();
            topBarRect.anchorMin = Vector2.zero;
            topBarRect.anchorMax = new Vector2(1f, 0.15f);
            topBarRect.offsetMin = Vector2.zero;
            topBarRect.offsetMax = new Vector2(0, 0);

            Image topBarImage = topBarGO.AddComponent<Image>();
            topBarImage.color = new Color(0.1f, 0.15f, 0.25f, 0.8f);

            // Level Name
            GameObject levelNameGO = new GameObject("LevelNameText");
            levelNameGO.transform.SetParent(topBarGO.transform);
            Text levelNameText = levelNameGO.AddComponent<Text>();
            levelNameText.text = "Level Name";
            levelNameText.fontSize = 20;
            levelNameText.color = Color.white;
            RectTransform levelNameRect = levelNameGO.GetComponent<RectTransform>();
            levelNameRect.anchorMin = new Vector2(0, 0.5f);
            levelNameRect.anchorMax = new Vector2(0, 0.5f);
            levelNameRect.anchoredPosition = new Vector3(20, 0);
            levelNameRect.sizeDelta = new Vector2(200, 40);

            // Moves Count
            GameObject movesGO = new GameObject("MovesText");
            movesGO.transform.SetParent(topBarGO.transform);
            Text movesText = movesGO.AddComponent<Text>();
            movesText.text = "Moves: 0";
            movesText.fontSize = 20;
            movesText.color = Color.white;
            RectTransform movesRect = movesGO.GetComponent<RectTransform>();
            movesRect.anchorMin = new Vector2(0.5f, 0.5f);
            movesRect.anchorMax = new Vector2(0.5f, 0.5f);
            movesRect.anchoredPosition = Vector3.zero;
            movesRect.sizeDelta = new Vector2(150, 40);

            // Undo Button
            GameObject undoGO = CreateButton(topBarGO, "Undo", new Vector3(200, 0, 0), 100, 35);

            // Restart Button
            GameObject restartGO = CreateButton(topBarGO, "Restart", new Vector3(320, 0, 0), 100, 35);

            // Back Button
            GameObject backGO = CreateButton(topBarGO, "Back", new Vector3(450, 0, 0), 80, 35);

            // 5. Win Panel
            GameObject winPanelGO = CreateWinPanel(canvasGO);

            // 6. Board Container
            new GameObject("BoardContainer");

            // 7. Level Manager
            GameObject lmGO = new GameObject("LevelManager");
            Gridlock.Gameplay.LevelManager lm = lmGO.AddComponent<Gridlock.Gameplay.LevelManager>();
            lm.cellSize = 1f;

            // 8. Input Controller
            GameObject icGO = new GameObject("InputController");
            Gridlock.Gameplay.InputController ic = icGO.AddComponent<Gridlock.Gameplay.InputController>();
            ic.levelManager = lm;
            ic.dragThresholdPixels = 15f;

            // 9. Game UI
            GameObject guiGO = new GameObject("GameUI");
            Gridlock.Flow.GameUI gameUI = guiGO.AddComponent<Gridlock.Flow.GameUI>();
            gameUI.levelNameText = levelNameText;
            gameUI.movesText = movesText;
            gameUI.undoButton = undoGO.GetComponent<Button>();
            gameUI.restartButton = restartGO.GetComponent<Button>();
            gameUI.backButton = backGO.GetComponent<Button>();
            gameUI.winPanel = winPanelGO;
            gameUI.movesFormat = "Ходы: {0}";
            gameUI.starsFormat = "Звёзды: {0}";

            // 10. Managers
            GameObject gmGO = new GameObject("GameManager");
            gmGO.AddComponent<Gridlock.Flow.GameManager>();

            GameObject smGO = new GameObject("SceneManager");
            smGO.AddComponent<Gridlock.Flow.SceneManager>();

            // 11. Auto-setup
            GameObject setupGO = new GameObject("GameSceneSetup");
            setupGO.AddComponent<Gridlock.Gameplay.GameSceneSetup>();
        }

        private static GameObject CreateButton(GameObject parent, string name, Vector3 position, int width = 100, int height = 40)
        {
            GameObject buttonGO = new GameObject($"{name} Button");
            buttonGO.transform.SetParent(parent.transform);
            buttonGO.transform.localScale = Vector3.one;

            RectTransform rect = buttonGO.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(width, height);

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
            text.fontSize = 14;
            text.color = Color.white;
            RectTransform textRect = textGO.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = new Vector2(5, 0);
            textRect.offsetMax = new Vector2(-5, 0);

            return buttonGO;
        }

        private static GameObject CreateWinPanel(GameObject parent)
        {
            GameObject panelGO = new GameObject("WinPanel");
            panelGO.transform.SetParent(parent.transform);
            panelGO.transform.localScale = Vector3.one;
            panelGO.SetActive(false);

            RectTransform rect = panelGO.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector3.zero;
            rect.sizeDelta = new Vector2(400, 300);

            Image panelImage = panelGO.AddComponent<Image>();
            panelImage.color = new Color(0.1f, 0.15f, 0.25f, 0.95f);

            // Title
            GameObject titleGO = new GameObject("TitleText");
            titleGO.transform.SetParent(panelGO.transform);
            Text titleText = titleGO.AddComponent<Text>();
            titleText.text = "Victory!";
            titleText.fontSize = 36;
            titleText.color = new Color(1f, 0.85f, 0f);
            RectTransform titleRect = titleGO.GetComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0.5f, 1f);
            titleRect.anchorMax = new Vector2(0.5f, 1f);
            titleRect.anchoredPosition = new Vector2(0, -20);
            titleRect.sizeDelta = new Vector2(300, 60);

            // Level Name
            GameObject levelNameGO = new GameObject("LevelNameText");
            levelNameGO.transform.SetParent(panelGO.transform);
            Text levelNameText = levelNameGO.AddComponent<Text>();
            levelNameText.text = "Level Name";
            levelNameText.fontSize = 20;
            levelNameText.color = Color.white;
            RectTransform levelNameRect = levelNameGO.GetComponent<RectTransform>();
            levelNameRect.anchorMin = new Vector2(0.5f, 1f);
            levelNameRect.anchorMax = new Vector2(0.5f, 1f);
            levelNameRect.anchoredPosition = new Vector2(0, -80);
            levelNameRect.sizeDelta = new Vector2(300, 40);

            // Moves
            GameObject movesGO = new GameObject("MovesText");
            movesGO.transform.SetParent(panelGO.transform);
            Text movesText = movesGO.AddComponent<Text>();
            movesText.text = "Moves: 0";
            movesText.fontSize = 18;
            movesText.color = Color.white;
            RectTransform movesRect = movesGO.GetComponent<RectTransform>();
            movesRect.anchorMin = new Vector2(0.5f, 1f);
            movesRect.anchorMax = new Vector2(0.5f, 1f);
            movesRect.anchoredPosition = new Vector2(0, -120);
            movesRect.sizeDelta = new Vector2(200, 30);

            // Stars
            GameObject starsGO = new GameObject("StarsText");
            starsGO.transform.SetParent(panelGO.transform);
            Text starsText = starsGO.AddComponent<Text>();
            starsText.text = "\u2605\u2605\u2605";
            starsText.fontSize = 24;
            starsText.color = new Color(1f, 0.85f, 0f);
            RectTransform starsRect = starsGO.GetComponent<RectTransform>();
            starsRect.anchorMin = new Vector2(0.5f, 1f);
            starsRect.anchorMax = new Vector2(0.5f, 1f);
            starsRect.anchoredPosition = new Vector2(0, -155);
            starsRect.sizeDelta = new Vector2(200, 40);

            // Buttons
            GameObject nextGO = CreateButton(panelGO, "Next", new Vector3(-80, -190, 0), 120, 40);
            GameObject replayGO = CreateButton(panelGO, "Replay", new Vector3(0, -190, 0), 120, 40);
            GameObject menuGO = CreateButton(panelGO, "Menu", new Vector3(80, -190, 0), 120, 40);

            // WinPanel component
            Gridlock.Flow.WinPanel winPanel = panelGO.AddComponent<Gridlock.Flow.WinPanel>();
            winPanel.levelNameText = levelNameText;
            winPanel.movesText = movesText;
            winPanel.starsText = starsText;
            winPanel.nextLevelButton = nextGO.GetComponent<Button>();
            winPanel.replayButton = replayGO.GetComponent<Button>();
            winPanel.mainMenuButton = menuGO.GetComponent<Button>();

            return panelGO;
        }
    }
}
