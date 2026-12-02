using UnityEngine;
using UnityEngine.EventSystems;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Gridlock.Tools
{
    /// <summary>
    /// Создаёт сцену главного меню с UI элементами.
    /// Меню: Tools > Gridlock > Create Main Menu Scene
    /// </summary>
    public class MainMenuSceneCreator : EditorWindow
    {
        private const string ScenePath = "Assets/Scenes/MainMenu.unity";

        [MenuItem("Tools/Gridlock/Create Main Menu Scene")]
        public static void CreateScene()
        {
            if (System.IO.File.Exists(ScenePath))
            {
                EditorUtility.DisplayDialog("Scene Exists", "MainMenu scene already exists!", "OK");
                return;
            }

            string dir = System.IO.Path.GetDirectoryName(ScenePath);
            if (!System.IO.Directory.Exists(dir))
                System.IO.Directory.CreateDirectory(dir);

            Scene newScene = EditorSceneManager.NewScene(new NewSceneSetup(), NewSceneMode.Single);
            EditorSceneManager.SaveScene(newScene, ScenePath);
            EditorSceneManager.OpenScene(ScenePath);

            SetupMainMenuScene();
            EditorSceneManager.SaveScene(newScene);

            Debug.Log("MainMenu scene created successfully!");
            EditorUtility.DisplayDialog("Success", "MainMenu scene created!\nDon't forget to register it in EditorBuildSettings.", "OK");
        }

        private static void SetupMainMenuScene()
        {
            // 1. Canvas
            GameObject canvasGO = new GameObject("Canvas");
            Canvas canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGO.AddComponent<CanvasScaler>();
            canvasGO.AddComponent<GraphicRaycaster>();

            // 2. EventSystem
            GameObject eventSystemGO = new GameObject("EventSystem");
            eventSystemGO.AddComponent<EventSystem>();

            // 3. Background
            GameObject bgGO = new GameObject("Background");
            bgGO.transform.SetParent(canvasGO.transform);
            bgGO.transform.localScale = Vector3.one;
            Image bgImage = bgGO.AddComponent<Image>();
            bgImage.color = new Color(0.19f, 0.3f, 0.48f);

            RectTransform bgRect = bgGO.GetComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.offsetMin = Vector2.zero;
            bgRect.offsetMax = Vector2.zero;

            // 4. Title
            GameObject titleGO = CreateText("Title", "GRIDLOCK", new Vector3(0, 200, 0), 48, FontStyle.Bold);
            titleGO.transform.SetParent(canvasGO.transform);
            GetRect(titleGO).anchoredPosition = new Vector2(0, 200);
            GetRect(titleGO).sizeDelta = new Vector2(400, 80);
            titleGO.GetComponent<Text>().color = Color.white;

            // 5. Buttons
            CreateMenuButton(canvasGO, "Play", new Vector3(0, 50, 0));
            CreateMenuButton(canvasGO, "Generate Levels", new Vector3(0, -30, 0));
            CreateMenuButton(canvasGO, "Settings", new Vector3(0, -110, 0));

#if !UNITY_EDITOR
            CreateMenuButton(canvasGO, "Quit", new Vector3(0, -190, 0));
#endif

            // 6. Settings Panel
            GameObject settingsPanel = CreateSettingsPanel(canvasGO);

            // 7. Managers
            GameObject gmGO = new GameObject("GameManager");
            gmGO.AddComponent<Gridlock.Flow.GameManager>();

            GameObject smGO = new GameObject("SceneManager");
            smGO.AddComponent<Gridlock.Flow.SceneManager>();

            // 8. MainMenuUI
            GameObject menuUIGO = new GameObject("MainMenuUI");
            Gridlock.Flow.MainMenuUI menuUI = menuUIGO.AddComponent<Gridlock.Flow.MainMenuUI>();

            // Find buttons
            foreach (Transform child in canvasGO.transform)
            {
                if (child.name.Contains("Play")) menuUI.playButton = child.GetComponent<Button>();
                if (child.name.Contains("Generate")) menuUI.generateButton = child.GetComponent<Button>();
                if (child.name.Contains("Settings")) menuUI.settingsButton = child.GetComponent<Button>();
                if (child.name.Contains("Quit")) menuUI.quitButton = child.GetComponent<Button>();
                if (child.name == "SettingsPanel") menuUI.settingsPanel = child.gameObject;
            }
        }

        private static GameObject CreateMenuButton(GameObject parent, string name, Vector3 position)
        {
            GameObject buttonGO = new GameObject($"{name} Button");
            buttonGO.transform.SetParent(parent.transform);
            buttonGO.transform.localScale = Vector3.one;

            RectTransform rect = buttonGO.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(250, 50);

            Button button = buttonGO.AddComponent<Button>();
            button.colors = new ColorBlock()
            {
                normalColor = new Color(0.3f, 0.5f, 0.8f),
                highlightedColor = new Color(0.4f, 0.6f, 0.9f),
                pressedColor = new Color(0.2f, 0.4f, 0.7f),
                disabledColor = new Color(0.5f, 0.5f, 0.5f)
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
            text.fontSize = 20;
            text.color = Color.white;

            RectTransform textRect = textGO.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = new Vector2(10, 0);
            textRect.offsetMax = new Vector2(-10, 0);

            return buttonGO;
        }

        private static GameObject CreateText(string name, string text, Vector3 position, int fontSize, FontStyle fontStyle = FontStyle.Normal)
        {
            GameObject textGO = new GameObject(name);
            Text textComp = textGO.AddComponent<Text>();
            textComp.text = text;
            textComp.fontSize = fontSize;
            textComp.fontStyle = fontStyle;
            textComp.color = Color.white;

            RectTransform rect = textGO.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.zero;
            rect.sizeDelta = new Vector2(300, 60);
            rect.anchoredPosition = position;

            return textGO;
        }

        private static GameObject CreateSettingsPanel(GameObject parent)
        {
            GameObject panelGO = new GameObject("SettingsPanel");
            panelGO.transform.SetParent(parent.transform);
            panelGO.transform.localScale = Vector3.one;
            panelGO.SetActive(false);

            RectTransform rect = panelGO.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector3(0, -200);
            rect.sizeDelta = new Vector2(300, 200);

            Image panelImage = panelGO.AddComponent<Image>();
            panelImage.color = new Color(0.1f, 0.15f, 0.25f, 0.9f);

            GameObject titleGO = CreateText("SettingsTitle", "Settings", new Vector3(0, 80, 0), 24);
            titleGO.transform.SetParent(panelGO.transform);
            GetRect(titleGO).anchoredPosition = new Vector2(0, 80);

            CreateMenuButton(panelGO, "Close", new Vector3(0, -70, 0));

            return panelGO;
        }

        private static RectTransform GetRect(GameObject go)
        {
            RectTransform rect = go.GetComponent<RectTransform>();
            if (rect == null)
                rect = go.AddComponent<RectTransform>();
            return rect;
        }
    }
}
