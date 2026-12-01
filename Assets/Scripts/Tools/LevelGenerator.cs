#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using Gridlock.Core;
using Gridlock.Data;
using System.Text;

namespace Gridlock.Tools
{
    /// <summary>
    /// Генератор уровней — создаёт валидные уровни со случайным расстановкой блоков.
    /// Меню: Tools > Gridlock > Level Generator
    /// </summary>
    public class LevelGenerator : EditorWindow
    {
        private const int BoardSize = 6;

        [Header("Generation Settings")]
        [Tooltip("Минимальное количество блоков (включая главный M)")]
        public int minBlocks = 2;
        [Tooltip("Максимальное количество блоков (включая главный M)")]
        public int maxBlocks = 6;
        [Tooltip("Максимальная длина блока (2 или 3)")]
        public int maxBlockLength = 3;
        [Tooltip("Шанс вертикальной ориентации в процентах (0-100)")]
        public int verticalChance = 50;
        [Tooltip("Количество попыток генерации перед отказом")]
        public int maxAttempts = 1000;
        [Tooltip("Требовать наличие хотя бы одного хода")]
        public bool requireMoves = true;

        [Header("Export Settings")]
        [Tooltip("Имя генерируемого уровня")]
        public string levelName = "Generated Level";
        [Tooltip("Оптимальное число ходов (примерная оценка)")]
        public int optimalMoves = 5;

        private char[,] _grid;
        private char _nextLetter = 'A';
        private StringBuilder _output;
        private string _lastGeneratedLevel;
        private string _statusMessage;
        private bool _hasValidLevel;

        private enum GenerationMode { Random, Custom }
        private GenerationMode _mode;

        [MenuItem("Tools/Gridlock/Level Generator")]
        public static void ShowWindow()
        {
            var window = GetWindow<LevelGenerator>("Level Generator");
            window.minSize = new Vector2(400, 500);
            window.Show();
        }

        private void OnEnable()
        {
            ResetGrid();
        }

        private void ResetGrid()
        {
            _grid = new char[BoardSize, BoardSize];
            for (int y = 0; y < BoardSize; y++)
                for (int x = 0; x < BoardSize; x++)
                    _grid[y, x] = '.';
            _nextLetter = 'A';
            _lastGeneratedLevel = null;
            _statusMessage = "Нажмите 'Generate' для создания нового уровня.";
            _hasValidLevel = false;
        }

        private void OnGUI()
        {
            GUILayout.Space(10);
            EditorGUILayout.LabelField("Level Generator", EditorStyles.boldLabel);
            GUILayout.Space(10);

            // Режим генерации
            _mode = (GenerationMode)EditorGUILayout.EnumPopup("Mode", _mode);

            GUILayout.Space(5);
            EditorGUILayout.LabelField("Generation Settings", EditorStyles.boldLabel);

            EditorGUI.indentLevel++;
            minBlocks = EditorGUILayout.IntSlider("Min Blocks", minBlocks, 2, maxBlocks);
            maxBlocks = EditorGUILayout.IntSlider("Max Blocks", maxBlocks, minBlocks, 7);
            maxBlockLength = EditorGUILayout.IntSlider("Max Block Length", maxBlockLength, 2, 3);
            verticalChance = EditorGUILayout.IntSlider("Vertical Chance %", verticalChance, 0, 100);
            maxAttempts = EditorGUILayout.IntSlider("Max Attempts", maxAttempts, 100, 5000);
            requireMoves = EditorGUILayout.Toggle("Require Moves", requireMoves);
            EditorGUI.indentLevel--;

            GUILayout.Space(5);
            EditorGUILayout.LabelField("Export Settings", EditorStyles.boldLabel);

            EditorGUI.indentLevel++;
            levelName = EditorGUILayout.TextField("Level Name", levelName);
            optimalMoves = EditorGUILayout.IntSlider("Optimal Moves", optimalMoves, 1, 30);
            EditorGUI.indentLevel--;

            GUILayout.Space(10);

            // Кнопки
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Generate", GUILayout.Height(30)))
            {
                GenerateLevel();
            }
            if (GUILayout.Button("Clear", GUILayout.Height(30)))
            {
                ResetGrid();
                Repaint();
            }
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Export as LevelData", GUILayout.Height(30)))
            {
                ExportLevelData();
            }
            if (GUILayout.Button("Copy to Clipboard", GUILayout.Height(30)))
            {
                CopyToClipboard();
            }
            GUILayout.EndHorizontal();

            GUILayout.Space(10);

            // Статус
            if (!string.IsNullOrEmpty(_statusMessage))
            {
                Color statusColor = _hasValidLevel ? Color.green : (_statusMessage.Contains("fail") ? Color.red : Color.yellow);
                GUILayout.Label(_statusMessage, new GUIStyle(EditorStyles.label) { normal = { textColor = statusColor } });
            }

            GUILayout.Space(10);
            EditorGUILayout.LabelField("Board Preview", EditorStyles.boldLabel);

            // Рисуем сетку
            DrawGrid();

            // Текстовое представление
            if (!string.IsNullOrEmpty(_lastGeneratedLevel))
            {
                GUILayout.Space(5);
                EditorGUILayout.LabelField("Level Text:", EditorStyles.miniLabel);
                GUI.skin.textField.wordWrap = true;
                GUI.skin.textArea.wordWrap = true;
                _lastGeneratedLevel = EditorGUILayout.TextArea(_lastGeneratedLevel, GUILayout.Height(100));
            }
        }

        private void DrawGrid()
        {
            float cellSize = 50f;
            float totalSize = cellSize * BoardSize;
            Rect gridRect = new Rect(10, Event.current.mousePosition.y + 10, totalSize, totalSize);

            // Фон
            EditorGUI.DrawRect(gridRect, new Color(0.15f, 0.15f, 0.15f));

            for (int y = 0; y < BoardSize; y++)
            {
                for (int x = 0; x < BoardSize; x++)
                {
                    Rect cellRect = new Rect(
                        10 + x * cellSize,
                        10 + y * cellSize,
                        cellSize - 1,
                        cellSize - 1);

                    char c = _grid[y, x];
                    Color bgColor = GetCellColor(c);
                    EditorGUI.DrawRect(cellRect, bgColor);

                    // Текст символа
                    GUIContent content = new GUIContent(c == '.' ? "" : c.ToString());
                    GUIStyle style = new GUIStyle(EditorStyles.centeredGreyMiniLabel);
                    style.alignment = TextAnchor.MiddleCenter;
                    style.fontSize = 14;
                    style.fontStyle = _grid[y, x] == 'M' ? FontStyle.Bold : FontStyle.Normal;
                    EditorGUI.LabelField(cellRect, content, style);
                }
            }

            // Сетка
            for (int i = 0; i <= BoardSize; i++)
            {
                Handles.color = new Color(0.3f, 0.3f, 0.3f);
                // Горизонтальные линии
                Handles.DrawLine(
                    new Vector3(10, 10 + i * cellSize, 0),
                    new Vector3(10 + totalSize, 10 + i * cellSize, 0));
                // Вертикальные линии
                Handles.DrawLine(
                    new Vector3(10 + i * cellSize, 10, 0),
                    new Vector3(10 + i * cellSize, 10 + totalSize, 0));
            }

            // Подсветка выхода (правый край)
            Rect exitRect = new Rect(
                10 + (BoardSize - 1) * cellSize + cellSize - 2,
                10,
                4,
                cellSize);
            EditorGUI.DrawRect(exitRect, new Color(0.2f, 0.8f, 0.2f, 0.5f));
            GUIContent exitLabel = new GUIContent("EXIT");
            GUIStyle exitStyle = new GUIStyle(EditorStyles.miniLabel);
            exitStyle.alignment = TextAnchor.MiddleCenter;
            exitStyle.fontSize = 7;
            exitStyle.wordWrap = true;
            EditorGUI.LabelField(new Rect(10 + (BoardSize - 1) * cellSize + cellSize + 2, 10, 20, cellSize), exitLabel, exitStyle);
        }

        private Color GetCellColor(char c)
        {
            switch (c)
            {
                case '.': return new Color(0.2f, 0.2f, 0.2f);
                case 'M': return new Color(0.9f, 0.2f, 0.2f); // красный
                default:
                    // Цвета для других блоков
                    int hash = c.GetHashCode();
                    float r = Mathf.Repeat(hash * 0.1f, 1f);
                    float g = Mathf.Repeat(hash * 0.3f, 1f);
                    float b = Mathf.Repeat(hash * 0.5f, 1f);
                    return new Color(0.3f + r * 0.4f, 0.3f + g * 0.4f, 0.3f + b * 0.4f);
            }
        }

        private void GenerateLevel()
        {
            ResetGrid();
            _statusMessage = "Generating...";
            Repaint();

            int targetBlocks = Random.Range(minBlocks, maxBlocks + 1);

            for (int attempt = 0; attempt < maxAttempts; attempt++)
            {
                ResetGrid();
                _nextLetter = 'A';

                // Размещаем главный блок M (горизонтальный, у правого края)
                if (!PlaceMainBlock())
                    continue;

                // Размещаем остальные блоки
                bool allPlaced = true;
                for (int i = 1; i < targetBlocks; i++)
                {
                    if (!PlaceRandomBlock())
                    {
                        allPlaced = false;
                        break;
                    }
                }

                if (!allPlaced)
                    continue;

                // Преобразуем сетку в строку уровня
                _lastGeneratedLevel = GridToString();

                // Проверяем валидность через LevelParser
                try
                {
                    var state = LevelParser.Parse(_lastGeneratedLevel);

                    // Проверяем, что есть ходы
                    if (requireMoves && !MoveValidator.HasAnyMove(state))
                        continue;

                    _hasValidLevel = true;
                    _statusMessage = $"Level generated successfully! Blocks: {state.Blocks.Count}, Moves available: {requireMoves}";
                    Repaint();
                    return;
                }
                catch
                {
                    // Невалидный уровень — пробуем снова
                }
            }

            _hasValidLevel = false;
            _statusMessage = $"Failed to generate valid level after {maxAttempts} attempts. Try increasing maxAttempts or reducing block count.";
            Repaint();
        }

        private bool PlaceMainBlock()
        {
            // Главный блок M — горизонтальный, длина 2-3
            int length = Random.Range(2, maxBlockLength + 1);

            // Размещаем ближе к правому краю (выходу)
            int maxX = BoardSize - length;
            int x = Random.Range(0, maxX + 1);
            int y = Random.Range(0, BoardSize - 1);

            for (int i = 0; i < length; i++)
            {
                if (_grid[y, x + i] != '.') return false;
            }

            for (int i = 0; i < length; i++)
                _grid[y, x + i] = 'M';

            return true;
        }

        private bool PlaceRandomBlock()
        {
            // Случайная ориентация
            bool isVertical = Random.Range(0, 100) < verticalChance;
            int length = Random.Range(2, maxBlockLength + 1);

            // Случайная позиция
            for (int attempt = 0; attempt < 50; attempt++)
            {
                int x = Random.Range(0, BoardSize);
                int y = Random.Range(0, BoardSize);

                // Проверяем, помещается ли блок
                if (!CanPlaceBlock(x, y, length, isVertical))
                    continue;

                // Размещаем блок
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
            // Проверяем границы
            if (isVertical)
            {
                if (y + length > BoardSize) return false;
            }
            else
            {
                if (x + length > BoardSize) return false;
            }

            // Проверяем, что все клетки свободны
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
            for (int y = 0; y < BoardSize; y++)
            {
                for (int x = 0; x < BoardSize; x++)
                {
                    sb.Append(_grid[y, x]);
                }
                if (y < BoardSize - 1) sb.AppendLine();
            }
            return sb.ToString();
        }

        private void ExportLevelData()
        {
            if (string.IsNullOrEmpty(_lastGeneratedLevel))
            {
                EditorUtility.DisplayDialog("Export Failed",
                    "No level to export. Generate a level first.",
                    "OK");
                return;
            }

            var level = ScriptableObject.CreateInstance<LevelData>();
            level.levelId = GetNextLevelId();
            level.levelName = levelName;
            level.optimalMoves = optimalMoves;
            level.levelText = _lastGeneratedLevel;

            string path = EditorUtility.SaveFilePanelInProject(
                "Save Level",
                $"Level_{level.levelId + 1}_{levelName.Replace(" ", "_")}",
                "asset",
                "Save level data");

            if (string.IsNullOrEmpty(path)) return;

            UnityEditor.AssetDatabase.CreateAsset(level, path);
            UnityEditor.AssetDatabase.SaveAssets();

            EditorUtility.DisplayDialog("Export Successful",
                $"Level '{levelName}' exported to:\n{path}",
                "OK");

            // Открываем созданный файл в Inspector
            Selection.activeObject = level;
        }

        private int GetNextLevelId()
        {
            // Ищем максимальный levelId среди существующих уровней
            var guids = UnityEditor.AssetDatabase.FindAssets("t:LevelData");
            int maxId = -1;

            foreach (var guid in guids)
            {
                string path = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
                var level = UnityEditor.AssetDatabase.LoadAssetAtPath<LevelData>(path);
                if (level != null && level.levelId > maxId)
                    maxId = level.levelId;
            }

            return maxId + 1;
        }

        private void CopyToClipboard()
        {
            if (string.IsNullOrEmpty(_lastGeneratedLevel))
            {
                EditorUtility.DisplayDialog("Copy Failed",
                    "No level to copy. Generate a level first.",
                    "OK");
                return;
            }

            EditorGUIUtility.systemCopyBuffer = _lastGeneratedLevel;
            _statusMessage = "Level text copied to clipboard!";
            Repaint();
        }
    }
}
#endif
