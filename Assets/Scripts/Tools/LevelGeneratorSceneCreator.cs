using UnityEngine;
using UnityEngine.EventSystems;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Gridlock.Tools
{
    /// <summary>
    /// Создаёт сцену генератора уровней с настройками и превью.
    /// Меню: Tools > Gridlock > Create Level Generator Scene
    /// </summary>
    public class LevelGeneratorSceneCreator : EditorWindow
    {
        private const string ScenePath = "Assets/Scenes/LevelGenerator.unity";

        [MenuItem("Tools/Gridlock/Create Level Generator Scene")]
        public static void CreateScene()
        {
            if (System.IO.File.Exists(ScenePath))
            {
                EditorUtility.DisplayDialog("Scene Exists", "LevelGenerator scene already exists!", "OK");
                return;
            }

            string dir = System.IO.Path.GetDirectoryName(ScenePath);
            if (!System.IO.Directory.Exists(dir))
                System.IO.Directory.CreateDirectory(dir);

            Scene newScene = EditorSceneManager.NewScene(new NewSceneSetup(), NewSceneMode.Single);
            EditorSceneManager.SaveScene(newScene, ScenePath);
            EditorSceneManager.OpenScene(ScenePath);

            SetupLevelGeneratorScene();
            EditorSceneManager.SaveScene(newScene);

            Debug.Log("LevelGenerator scene created successfully!");
            EditorUtility.DisplayDialog("Success", "LevelGenerator scene created!", "OK");
        }

        private static void SetupLevelGeneratorScene()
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
            bgImage.color = new Color(0.15f, 0.2f, 0.3f);
            RectTransform bgRect = bgGO.GetComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.offsetMin = Vector2.zero;
            bgRect.offsetMax = Vector2.zero;

            // 4. Title
            GameObject titleGO = new GameObject("Title");
            titleGO.transform.SetParent(canvasGO.transform);
            Text titleText = titleGO.AddComponent<Text>();
            titleText.text = "Level Generator";
            titleText.fontSize = 32;
            titleText.color = Color.white;
            RectTransform titleRect = titleGO.GetComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0.5f, 1f);
            titleRect.anchorMax = new Vector2(0.5f, 1f);
            titleRect.anchoredPosition = new Vector2(0, -30);
            titleRect.sizeDelta = new Vector2(400, 50);

            // 5. Settings Panel (left)
            GameObject settingsPanelGO = new GameObject("SettingsPanel");
            settingsPanelGO.transform.SetParent(canvasGO.transform);
            RectTransform settingsRect = settingsPanelGO.AddComponent<RectTransform>();
            settingsRect.anchorMin = new Vector2(0.02f, 0.1f);
            settingsRect.anchorMax = new Vector2(0.45f, 0.9f);
            settingsRect.offsetMin = new Vector2(5, 5);
            settingsRect.offsetMax = new Vector2(-5, -5);

            Image settingsImage = settingsPanelGO.AddComponent<Image>();
            settingsImage.color = new Color(0.1f, 0.15f, 0.25f, 0.9f);

            AddLabel(settingsPanelGO, "Settings", 100);
            AddSliderWithLabel(settingsPanelGO, "Min Blocks:", 70, 2, 7, 2);
            AddSliderWithLabel(settingsPanelGO, "Max Blocks:", 40, 2, 7, 5);
            AddSliderWithLabel(settingsPanelGO, "Max Length:", 10, 2, 3, 3);
            AddSliderWithLabel(settingsPanelGO, "Vertical %:", -20, 0, 100, 50);
            AddSliderWithLabel(settingsPanelGO, "Max Attempts:", -50, 100, 5000, 1000);
            AddInputField(settingsPanelGO, "Level Name:", -80, "Generated Level");
            AddInputField(settingsPanelGO, "Optimal Moves:", -110, "5");
            AddToggle(settingsPanelGO, "Require Moves", -140, true);

            // 6. Output Panel (right)
            GameObject outputPanelGO = new GameObject("OutputPanel");
            outputPanelGO.transform.SetParent(canvasGO.transform);
            RectTransform outputRect = outputPanelGO.AddComponent<RectTransform>();
            outputRect.anchorMin = new Vector2(0.5f, 0.1f);
            outputRect.anchorMax = new Vector2(0.98f, 0.9f);
            outputRect.offsetMin = new Vector2(5, 5);
            outputRect.offsetMax = new Vector2(-5, -5);

            Image outputImage = outputPanelGO.AddComponent<Image>();
            outputImage.color = new Color(0.08f, 0.1f, 0.15f, 0.9f);

            AddLabel(outputPanelGO, "Status: Press Generate", 130);

            // Grid Preview
            GameObject gridPreviewGO = new GameObject("GridPreview");
            gridPreviewGO.transform.SetParent(outputPanelGO.transform);
            RectTransform gridRect = gridPreviewGO.AddComponent<RectTransform>();
            gridRect.anchorMin = new Vector2(0.5f, 0.5f);
            gridRect.anchorMax = new Vector2(0.5f, 0.5f);
            gridRect.anchoredPosition = new Vector2(0, 20);
            gridRect.sizeDelta = new Vector2(240, 240);

            Image gridImage = gridPreviewGO.AddComponent<Image>();
            gridImage.color = new Color(0.2f, 0.2f, 0.25f);

            // Level Text
            GameObject levelTextGO = new GameObject("LevelText");
            levelTextGO.transform.SetParent(outputPanelGO.transform);
            Text levelText = levelTextGO.AddComponent<Text>();
            levelText.text = "";
            levelText.fontSize = 12;
            levelText.color = new Color(0.8f, 0.9f, 0.8f);
            RectTransform levelTextRect = levelTextGO.GetComponent<RectTransform>();
            levelTextRect.anchorMin = new Vector2(0.05f, 0.05f);
            levelTextRect.anchorMax = new Vector2(0.95f, 0.35f);
            levelTextRect.offsetMin = new Vector2(5, 5);
            levelTextRect.offsetMax = new Vector2(-5, -5);

            // 7. Buttons
            GameObject generateGO = CreateButton(canvasGO, "Generate", new Vector3(-200, -180, 0), 150, 45);
            GameObject saveGO = CreateButton(canvasGO, "Save", new Vector3(0, -180, 0), 150, 45);
            GameObject copyGO = CreateButton(canvasGO, "Copy", new Vector3(200, -180, 0), 150, 45);
            GameObject cancelGO = CreateButton(canvasGO, "Cancel", new Vector3(0, -240, 0), 150, 40);

            // 8. LevelGeneratorUI
            GameObject uiGO = new GameObject("LevelGeneratorUI");
            Gridlock.Flow.LevelGeneratorUI genUI = uiGO.AddComponent<Gridlock.Flow.LevelGeneratorUI>();
            genUI.settingsPanel = settingsPanelGO;
            genUI.outputPanel = outputPanelGO;
            genUI.statusText = outputPanelGO.transform.Find("StatusText")?.GetComponent<Text>();
            genUI.levelTextOutput = levelText;
            genUI.gridPreview = gridRect;
            genUI.generateButton = generateGO.GetComponent<Button>();
            genUI.saveButton = saveGO.GetComponent<Button>();
            genUI.copyButton = copyGO.GetComponent<Button>();
            genUI.cancelButton = cancelGO.GetComponent<Button>();
            genUI.cellSize = 40f;
            genUI.previewSize = 6;

            // 9. Managers
            GameObject gmGO = new GameObject("GameManager");
            gmGO.AddComponent<Gridlock.Flow.GameManager>();

            GameObject smGO = new GameObject("SceneManager");
            smGO.AddComponent<Gridlock.Flow.SceneManager>();
        }

        private static void AddLabel(GameObject parent, string text, float yPos)
        {
            GameObject labelGO = new GameObject("StatusText");
            labelGO.transform.SetParent(parent.transform);
            Text label = labelGO.AddComponent<Text>();
            label.text = text;
            label.fontSize = 16;
            label.color = Color.white;
            RectTransform rect = labelGO.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector3(0, yPos);
            rect.sizeDelta = new Vector2(300, 30);
        }

        private static void AddSliderWithLabel(GameObject parent, string labelText, float yPos, int min, int max, int defaultValue)
        {
            GameObject sliderGO = new GameObject($"{labelText} Slider");
            sliderGO.transform.SetParent(parent.transform);
            Slider slider = sliderGO.AddComponent<Slider>();
            slider.minValue = min;
            slider.maxValue = max;
            slider.value = defaultValue;

            RectTransform rect = sliderGO.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.05f, 0.5f);
            rect.anchorMax = new Vector2(0.95f, 0.5f);
            rect.anchoredPosition = new Vector3(0, yPos);
            rect.sizeDelta = new Vector2(0, 30);

            GameObject labelGO = new GameObject($"{labelText} Label");
            labelGO.transform.SetParent(parent.transform);
            Text label = labelGO.AddComponent<Text>();
            label.text = labelText;
            label.fontSize = 14;
            label.color = new Color(0.8f, 0.8f, 0.8f);
            RectTransform labelRect = labelGO.GetComponent<RectTransform>();
            labelRect.anchorMin = new Vector2(0, 0.5f);
            labelRect.anchorMax = new Vector2(0.3f, 0.5f);
            labelRect.anchoredPosition = new Vector3(-10, yPos);
            labelRect.sizeDelta = new Vector2(120, 30);
        }

        private static void AddInputField(GameObject parent, string labelText, float yPos, string defaultValue)
        {
            GameObject labelGO = new GameObject($"{labelText} Label");
            labelGO.transform.SetParent(parent.transform);
            Text label = labelGO.AddComponent<Text>();
            label.text = labelText;
            label.fontSize = 14;
            label.color = new Color(0.8f, 0.8f, 0.8f);
            RectTransform labelRect = labelGO.GetComponent<RectTransform>();
            labelRect.anchorMin = new Vector2(0, 0.5f);
            labelRect.anchorMax = new Vector2(0.3f, 0.5f);
            labelRect.anchoredPosition = new Vector3(-10, yPos);
            labelRect.sizeDelta = new Vector2(120, 30);

            GameObject inputGO = new GameObject($"{labelText} Input");
            inputGO.transform.SetParent(parent.transform);
            inputGO.AddComponent<RectTransform>();
            InputField input = inputGO.AddComponent<InputField>();
            input.text = defaultValue;
            RectTransform inputRect = inputGO.GetComponent<RectTransform>();
            inputRect.anchorMin = new Vector2(0.35f, 0.5f);
            inputRect.anchorMax = new Vector2(0.95f, 0.5f);
            inputRect.anchoredPosition = new Vector3(0, yPos);
            inputRect.sizeDelta = new Vector2(0, 30);
        }

        private static void AddToggle(GameObject parent, string labelText, float yPos, bool defaultValue)
        {
            GameObject toggleGO = new GameObject($"{labelText} Toggle");
            toggleGO.transform.SetParent(parent.transform);
            Toggle toggle = toggleGO.AddComponent<Toggle>();
            toggle.isOn = defaultValue;
            RectTransform toggleRect = toggleGO.GetComponent<RectTransform>();
            toggleRect.anchorMin = new Vector2(0.05f, 0.5f);
            toggleRect.anchorMax = new Vector2(0.95f, 0.5f);
            toggleRect.anchoredPosition = new Vector3(0, yPos);
            toggleRect.sizeDelta = new Vector2(200, 30);

            GameObject labelGO = new GameObject($"{labelText} Label");
            labelGO.transform.SetParent(toggleGO.transform);
            Text label = labelGO.AddComponent<Text>();
            label.text = labelText;
            label.fontSize = 14;
            label.color = new Color(0.8f, 0.8f, 0.8f);
            RectTransform labelRect = labelGO.GetComponent<RectTransform>();
            labelRect.anchorMin = new Vector2(0, 0.5f);
            labelRect.anchorMax = new Vector2(1, 0.5f);
            labelRect.anchoredPosition = new Vector3(20, 0);
            labelRect.sizeDelta = new Vector2(150, 30);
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
