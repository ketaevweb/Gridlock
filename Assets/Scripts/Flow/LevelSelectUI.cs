using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System.Collections.Generic;
using Gridlock.Data;

namespace Gridlock.Flow
{
    /// <summary>
    /// Менеджер экрана выбора уровней: отображает сетку уровней с кнопками.
    /// Показывает разблокированные уровни, звёзды, заблокированные уровни.
    /// </summary>
    public class LevelSelectUI : MonoBehaviour
    {
        [Header("References")]
        public Transform levelsContainer;
        public GameObject levelButtonPrefab;
        public Button backButton;
        public Text levelsTitle;

        [Header("Settings")]
        public int columns = 5;
        public int maxLevels = 15;

        private List<Button> _levelButtons = new();
        private List<LevelData> _allLevels = new();

        private void Start()
        {
            if (backButton != null)
                backButton.onClick.AddListener(OnBackClicked);

            LoadLevels();
            BuildLevelGrid();
        }

        /// <summary>
        /// Загрузка всех LevelData ассетов.
        /// </summary>
        private void LoadLevels()
        {
            _allLevels.Clear();

#if UNITY_EDITOR
            var guids = UnityEditor.AssetDatabase.FindAssets("t:LevelData");
            foreach (var guid in guids)
            {
                string path = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
                var level = UnityEditor.AssetDatabase.LoadAssetAtPath<LevelData>(path);
                if (level != null)
                    _allLevels.Add(level);
            }
#endif

            // Сортируем по levelId
            _allLevels.Sort((a, b) => a.levelId.CompareTo(b.levelId));

            levelsTitle.text = $"Уровни ({_allLevels.Count})";
        }

        /// <summary>
        /// Построение сетки кнопок уровней.
        /// </summary>
        private void BuildLevelGrid()
        {
            // Очищаем старые кнопки
            foreach (Transform child in levelsContainer)
                Destroy(child.gameObject);

            _levelButtons.Clear();

            int row = 0;
            int col = 0;

            for (int i = 0; i < maxLevels; i++)
            {
                LevelData levelData = null;
                bool isUnlocked = i < ProgressSaver.Instance.TotalUnlockedLevels;

                // Ищем уровень по ID
                foreach (var lvl in _allLevels)
                {
                    if (lvl.levelId == i)
                    {
                        levelData = lvl;
                        break;
                    }
                }

                // Создаём кнопку
                GameObject buttonGO = Instantiate(levelButtonPrefab, levelsContainer);
                Button button = buttonGO.GetComponent<Button>();

                if (levelData != null)
                {
                    // Уровень существует
                    SetupLevelButton(button, levelData, isUnlocked);
                }
                else
                {
                    // Уровень ещё не создан — показываем как "coming soon"
                    SetupLockedButton(button, i, isUnlocked);
                }

                _levelButtons.Add(button);

                col++;
                if (col >= columns)
                {
                    col = 0;
                    row++;
                }
            }
        }

        /// <summary>
        /// Настройка кнопки существующего уровня.
        /// </summary>
        private void SetupLevelButton(Button button, LevelData levelData, bool isUnlocked)
        {
            // Получаем или добавляем LevelButton component
            LevelButton levelBtn = button.GetComponent<LevelButton>();
            if (levelBtn == null)
                levelBtn = button.gameObject.AddComponent<LevelButton>();

            levelBtn.Initialize(levelData, isUnlocked);

            if (isUnlocked)
            {
                button.interactable = true;
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(() => OnLevelClicked(levelData));
            }
            else
            {
                button.interactable = false;
            }
        }

        /// <summary>
        /// Настройка заблокированной кнопки.
        /// </summary>
        private void SetupLockedButton(Button button, int levelId, bool isUnlocked)
        {
            if (isUnlocked)
            {
                // Уровень разблокирован, но LevelData ещё не создан
                button.interactable = true;
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(() => OnLevelClicked(levelId));
            }
            else
            {
                button.interactable = false;
            }
        }

        private void OnLevelClicked(LevelData levelData)
        {
            SceneManager.Instance.LoadGame(levelData);
        }

        private void OnLevelClicked(int levelId)
        {
            SceneManager.Instance.LoadGame(levelId);
        }

        private void OnBackClicked()
        {
            SceneManager.Instance.LoadMainMenu();
        }

        /// <summary>
        /// Обновление отображения звёзд и состояния (вызывать после завершения уровня).
        /// </summary>
        public void RefreshAll()
        {
            BuildLevelGrid();
        }
    }

    /// <summary>
    /// Компонент кнопки уровня: отображает номер, имя, звёзды.
    /// </summary>
    [RequireComponent(typeof(Button))]
    public class LevelButton : MonoBehaviour
    {
        [Header("UI Elements")]
        public Text levelNumberText;
        public Text levelNameText;
        public Transform starsContainer;
        public GameObject lockIcon;
        public GameObject[] starPrefabs;

        private LevelData _levelData;
        private bool _isUnlocked;

        public void Initialize(LevelData levelData, bool isUnlocked)
        {
            _levelData = levelData;
            _isUnlocked = isUnlocked;

            if (levelNumberText != null)
                levelNumberText.text = (levelData.levelId + 1).ToString();

            if (levelNameText != null)
                levelNameText.text = levelData.levelName;

            if (starsContainer != null)
            {
                foreach (Transform child in starsContainer)
                    Destroy(child.gameObject);

                if (_isUnlocked)
                {
                    int stars = ProgressSaver.Instance.GetStars(levelData.levelId, levelData.optimalMoves);
                    for (int i = 0; i < stars && i < starPrefabs.Length; i++)
                    {
                        if (starPrefabs[i] != null)
                        {
                            var go = Instantiate(starPrefabs[i], starsContainer.transform);
                            go.SetActive(true);
                        }
                    }
                }
            }

            if (lockIcon != null)
                lockIcon.SetActive(!_isUnlocked);
        }
    }
}
