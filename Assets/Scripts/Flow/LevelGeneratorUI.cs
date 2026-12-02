using UnityEngine;
using UnityEngine.UI;
using System.Text;
using Gridlock.Core;
using Gridlock.Data;

namespace Gridlock.Flow
{
    /// <summary>
    /// Менеджер генератора уровней: позволяет создавать уровни прямо из меню,
    /// настраивать параметры, валидировать и сохранять.
    /// </summary>
    public class LevelGeneratorUI : MonoBehaviour
    {
        public static LevelGeneratorUI Instance { get; private set; }

        [Header("Settings Panel")]
        public GameObject settingsPanel;
        public Slider minBlocksSlider;
        public Slider maxBlocksSlider;
        public Slider maxBlockLengthSlider;
        public Slider verticalChanceSlider;
        public Slider maxAttemptsSlider;
        public Toggle requireMovesToggle;
        public InputField levelNameInput;
        public InputField optimalMovesInput;

        [Header("Output Panel")]
        public GameObject outputPanel;
        public Text statusText;
        public Text levelTextOutput;
        public RectTransform gridPreview;

        [Header("Buttons")]
        public Button generateButton;
        public Button saveButton;
        public Button cancelButton;
        public Button copyButton;

        [Header("Preview Settings")]
        public int previewSize = 6;
        public float cellSize = 40f;

        private char[,] _grid;
        private char _nextLetter = 'A';
        private string _lastGeneratedLevel;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Start()
        {
            ResetGrid();
            SetupUI();
        }

        private void SetupUI()
        {
            if (minBlocksSlider != null) minBlocksSlider.value = 2;
            if (maxBlocksSlider != null) maxBlocksSlider.value = 5;
            if (maxBlockLengthSlider != null) maxBlockLengthSlider.value = 3;
            if (verticalChanceSlider != null) verticalChanceSlider.value = 50;
            if (maxAttemptsSlider != null) maxAttemptsSlider.value = 1000;
            if (requireMovesToggle != null) requireMovesToggle.isOn = true;
            if (levelNameInput != null) levelNameInput.text = "Generated Level";
            if (optimalMovesInput != null) optimalMovesInput.text = "5";

            if (generateButton != null)
                generateButton.onClick.AddListener(OnGenerateClicked);
            if (saveButton != null)
                saveButton.onClick.AddListener(OnSaveClicked);
            if (cancelButton != null)
                cancelButton.onClick.AddListener(OnCancelClicked);
            if (copyButton != null)
                copyButton.onClick.AddListener(OnCopyClicked);

            if (settingsPanel != null)
                settingsPanel.SetActive(false);
            if (outputPanel != null)
                outputPanel.SetActive(false);

            UpdateStatus("Press 'Generate' to create a new level.");
        }

        private void ResetGrid()
        {
            _grid = new char[previewSize, previewSize];
            for (int y = 0; y < previewSize; y++)
                for (int x = 0; x < previewSize; x++)
                    _grid[y, x] = '.';
            _nextLetter = 'A';
            _lastGeneratedLevel = null;
        }

        private void OnGenerateClicked()
        {
            int minBlocks = Mathf.RoundToInt(minBlocksSlider?.value ?? 2);
            int maxBlocks = Mathf.RoundToInt(maxBlocksSlider?.value ?? 5);
            int maxBlockLength = Mathf.RoundToInt(maxBlockLengthSlider?.value ?? 3);
            int verticalChance = Mathf.RoundToInt(verticalChanceSlider?.value ?? 50);
            int maxAttempts = Mathf.RoundToInt(maxAttemptsSlider?.value ?? 1000);
            bool requireMoves = requireMovesToggle?.isOn ?? true;

            if (minBlocks > maxBlocks)
            {
                minBlocks = maxBlocks;
                if (minBlocksSlider != null) minBlocksSlider.value = maxBlocks;
            }

            UpdateStatus("Generating...");
            GenerateLevel(minBlocks, maxBlocks, maxBlockLength, verticalChance, maxAttempts, requireMoves);
        }

        private void OnSaveClicked()
        {
            if (string.IsNullOrEmpty(_lastGeneratedLevel))
            {
                UpdateStatus("No level to save! Generate a level first.");
                return;
            }

            string levelName = levelNameInput?.text ?? "Generated Level";
            int optimalMoves = 5;
            int.TryParse(optimalMovesInput?.text, out optimalMoves);
            if (optimalMoves <= 0) optimalMoves = 5;

            var level = ScriptableObject.CreateInstance<LevelData>();
            int nextId = GetNextLevelId();
            level.levelId = nextId;
            level.levelName = levelName;
            level.optimalMoves = optimalMoves;
            level.levelText = _lastGeneratedLevel;

            string path = $"Assets/Levels/Level_{nextId + 1}_{levelName.Replace(" ", "_")}.asset";

#if UNITY_EDITOR
            string directory = "Assets/Levels";
            if (!UnityEditor.AssetDatabase.IsValidFolder(directory))
            {
                UnityEditor.AssetDatabase.CreateFolder("Assets", "Levels");
            }

            UnityEditor.AssetDatabase.CreateAsset(level, path);
            UnityEditor.AssetDatabase.SaveAssets();
            UnityEditor.AssetDatabase.Refresh();

            UpdateStatus($"Level '{levelName}' saved!");
            Debug.Log($"Level saved to: {path}");
#endif
        }

        private void OnCancelClicked()
        {
            Gridlock.Flow.SceneManager.Instance.LoadLevelSelect();
        }

        private void OnCopyClicked()
        {
            if (string.IsNullOrEmpty(_lastGeneratedLevel))
            {
                UpdateStatus("No level to copy!");
                return;
            }
            GUIUtility.systemCopyBuffer = _lastGeneratedLevel;
            UpdateStatus("Level copied to clipboard!");
        }

        private void GenerateLevel(int minBlocks, int maxBlocks, int maxBlockLength,
            int verticalChance, int maxAttempts, bool requireMoves)
        {
            ResetGrid();
            int targetBlocks = Random.Range(minBlocks, maxBlocks + 1);

            for (int attempt = 0; attempt < maxAttempts; attempt++)
            {
                ResetGrid();
                _nextLetter = 'A';

                if (!PlaceMainBlock(targetBlocks, maxBlockLength))
                    continue;

                bool allPlaced = true;
                for (int i = 1; i < targetBlocks; i++)
                {
                    if (!PlaceRandomBlock(maxBlockLength, verticalChance))
                    {
                        allPlaced = false;
                        break;
                    }
                }

                if (!allPlaced)
                    continue;

                _lastGeneratedLevel = GridToString();

                try
                {
                    var state = LevelParser.Parse(_lastGeneratedLevel);
                    if (requireMoves && !MoveValidator.HasAnyMove(state))
                        continue;

                    UpdateStatus($"Level created! Blocks: {state.Blocks.Count}");
                    levelTextOutput.text = _lastGeneratedLevel;
                    if (outputPanel != null)
                        outputPanel.SetActive(true);
                    DrawGridPreview();
                    return;
                }
                catch
                {
                    // Invalid level — try again
                }
            }

            UpdateStatus($"Failed to generate valid level after {maxAttempts} attempts.");
        }

        private bool PlaceMainBlock(int targetBlocks, int maxBlockLength)
        {
            int length = Random.Range(2, maxBlockLength + 1);
            int maxX = previewSize - length;
            int x = Random.Range(0, maxX + 1);
            int y = Random.Range(0, previewSize - 1);

            for (int i = 0; i < length; i++)
            {
                if (_grid[y, x + i] != '.') return false;
            }
            for (int i = 0; i < length; i++)
                _grid[y, x + i] = 'M';
            return true;
        }

        private bool PlaceRandomBlock(int maxBlockLength, int verticalChance)
        {
            bool isVertical = Random.Range(0, 100) < verticalChance;
            int length = Random.Range(2, maxBlockLength + 1);

            for (int attempt = 0; attempt < 50; attempt++)
            {
                int x = Random.Range(0, previewSize);
                int y = Random.Range(0, previewSize);

                if (!CanPlaceBlock(x, y, length, isVertical))
                    continue;

                char letter = _nextLetter++;
                if (_nextLetter > 'Z') _nextLetter = 'A';

                for (int i = 0; i < length; i++)
                {
                    if (isVertical)
                        _grid[y + i, x] = letter;
                    else
                        _grid[y, x + i] = letter;
                }
                return true;
            }
            return false;
        }

        private bool CanPlaceBlock(int x, int y, int length, bool isVertical)
        {
            if (isVertical)
            {
                if (y + length > previewSize) return false;
            }
            else
            {
                if (x + length > previewSize) return false;
            }

            for (int i = 0; i < length; i++)
            {
                int cx = isVertical ? x : x + i;
                int cy = isVertical ? y + i : y;
                if (_grid[cy, cx] != '.') return false;
            }
            return true;
        }

        private string GridToString()
        {
            var sb = new StringBuilder();
            for (int y = 0; y < previewSize; y++)
            {
                for (int x = 0; x < previewSize; x++)
                    sb.Append(_grid[y, x]);
                if (y < previewSize - 1) sb.AppendLine();
            }
            return sb.ToString();
        }

        private void DrawGridPreview()
        {
            if (gridPreview == null) return;

            foreach (Transform child in gridPreview)
                Destroy(child.gameObject);

            float totalSize = cellSize * previewSize;
            gridPreview.sizeDelta = new Vector2(totalSize, totalSize);

            for (int y = 0; y < previewSize; y++)
            {
                for (int x = 0; x < previewSize; x++)
                {
                    GameObject cell = new GameObject($"Cell_{x}_{y}");
                    cell.transform.SetParent(gridPreview);
                    cell.transform.localPosition = new Vector3(
                        x * cellSize - totalSize / 2 + cellSize / 2,
                        -y * cellSize + totalSize / 2 - cellSize / 2,
                        0
                    );
                    cell.transform.localScale = Vector3.one * cellSize;

                    Image cellImage = cell.AddComponent<Image>();
                    cellImage.color = GetCellColor(_grid[y, x]);

                    Text cellText = cell.AddComponent<Text>();
                    char c = _grid[y, x];
                    cellText.text = c == '.' ? "" : c.ToString();
                    cellText.color = c == 'M' ? Color.white : new Color(0.9f, 0.9f, 0.9f);
                    cellText.fontSize = 16;
                    RectTransform textRect = cellText.GetComponent<RectTransform>();
                    textRect.anchorMin = Vector2.zero;
                    textRect.anchorMax = Vector2.one;
                    textRect.offsetMin = Vector2.zero;
                    textRect.offsetMax = Vector2.zero;
                }
            }
        }

        private Color GetCellColor(char c)
        {
            switch (c)
            {
                case '.': return new Color(0.2f, 0.2f, 0.2f);
                case 'M': return new Color(0.9f, 0.2f, 0.2f);
                default:
                    int hash = c.GetHashCode();
                    float r = Mathf.Repeat(hash * 0.1f, 1f);
                    float g = Mathf.Repeat(hash * 0.3f, 1f);
                    float b = Mathf.Repeat(hash * 0.5f, 1f);
                    return new Color(0.3f + r * 0.4f, 0.3f + g * 0.4f, 0.3f + b * 0.4f);
            }
        }

        private void UpdateStatus(string message)
        {
            if (statusText != null)
                statusText.text = message;
        }

        private int GetNextLevelId()
        {
            int maxId = -1;
#if UNITY_EDITOR
            var guids = UnityEditor.AssetDatabase.FindAssets("t:LevelData");
            foreach (var guid in guids)
            {
                string path = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
                var level = UnityEditor.AssetDatabase.LoadAssetAtPath<LevelData>(path);
                if (level != null && level.levelId > maxId)
                    maxId = level.levelId;
            }
#endif
            return maxId + 1;
        }
    }
}
