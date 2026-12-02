using UnityEngine;
using UnityEngine.UI;
using Gridlock.Gameplay;
using Gridlock.Data;

namespace Gridlock.Flow
{
    /// <summary>
    /// Менеджер игрового HUD: отображает название уровня, счётчик ходов,
    /// кнопки Undo, Restart, Back, и показывает панель победы.
    /// </summary>
    public class GameUI : MonoBehaviour
    {
        public static GameUI Instance { get; private set; }

        [Header("HUD Elements")]
        public Text levelNameText;
        public Text movesText;
        public Button undoButton;
        public Button restartButton;
        public Button backButton;

        [Header("Win Panel")]
        public GameObject winPanel;
        public Text winLevelNameText;
        public Text winMovesText;
        public Text winStarsText;
        public Button nextLevelButton;
        public Button mainMenuButton;

        [Header("Settings")]
        public string movesFormat = "Ходы: {0}";
        public string starsFormat = "Звёзды: {0}";

        private LevelManager _levelManager;
        private LevelData _currentLevelData;
        private bool _levelCompleted;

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
            _levelManager = FindObjectOfType<LevelManager>();
            _currentLevelData = GameManager.Instance?.CurrentLevelData;
            _levelCompleted = false;

            SetupUI();
            SetupLevelManagerEvents();
        }

        private void SetupUI()
        {
            // Название уровня
            if (levelNameText != null && _currentLevelData != null)
                levelNameText.text = _currentLevelData.levelName;

            // Счётчик ходов
            UpdateMovesText();

            // Кнопки
            if (undoButton != null)
                undoButton.onClick.AddListener(OnUndoClicked);

            if (restartButton != null)
                restartButton.onClick.AddListener(OnRestartClicked);

            if (backButton != null)
                backButton.onClick.AddListener(OnBackClicked);

            if (nextLevelButton != null)
                nextLevelButton.onClick.AddListener(OnNextLevelClicked);

            if (mainMenuButton != null)
                mainMenuButton.onClick.AddListener(OnMainMenuClicked);

            // Скрываем панель победы
            if (winPanel != null)
                winPanel.SetActive(false);
        }

        private void SetupLevelManagerEvents()
        {
            if (_levelManager != null)
            {
                _levelManager.OnBlockMoved += OnBlockMoved;
                _levelManager.OnWin += OnWin;
            }
        }

        private void OnBlockMoved(int blockIndex, int steps)
        {
            UpdateMovesText();
        }

        private void OnWin()
        {
            if (_levelCompleted) return;
            _levelCompleted = true;

            // Сохраняем результат
            if (_currentLevelData != null)
            {
                int moveCount = _levelManager.GetMoveCount();
                ProgressSaver.Instance.SaveBestMoves(_currentLevelData.levelId, moveCount);

                // Разблокируем следующий уровень
                ProgressSaver.Instance.UnlockLevel(_currentLevelData.levelId + 1);
            }

            // Показываем панель победы
            ShowWinPanel();
        }

        private void UpdateMovesText()
        {
            if (movesText != null && _levelManager != null)
                movesText.text = string.Format(movesFormat, _levelManager.GetMoveCount());
        }

        private void ShowWinPanel()
        {
            if (winPanel == null) return;

            winPanel.SetActive(true);

            if (winLevelNameText != null && _currentLevelData != null)
                winLevelNameText.text = _currentLevelData.levelName;

            if (winMovesText != null && _levelManager != null)
                winMovesText.text = string.Format(movesFormat, _levelManager.GetMoveCount());

            if (winStarsText != null && _currentLevelData != null)
            {
                int stars = ProgressSaver.Instance.GetStars(
                    _currentLevelData.levelId,
                    _currentLevelData.optimalMoves);
                winStarsText.text = string.Format(starsFormat, new string('★', stars) + new string('☆', 3 - stars));
            }
        }

        private void OnUndoClicked()
        {
            if (_levelManager != null)
                _levelManager.UndoLastMove();
        }

        private void OnRestartClicked()
        {
            if (_levelManager != null)
            {
                _levelCompleted = false;
                _levelManager.Restart();
                if (winPanel != null)
                    winPanel.SetActive(false);
            }
        }

        private void OnBackClicked()
        {
            GameManager.Instance.ReturnToMenu();
        }

        private void OnNextLevelClicked()
        {
            GameManager.Instance.LoadNextLevel();
        }

        private void OnMainMenuClicked()
        {
            GameManager.Instance.ReturnToMenu();
        }

        private void OnDestroy()
        {
            if (_levelManager != null)
            {
                _levelManager.OnBlockMoved -= OnBlockMoved;
                _levelManager.OnWin -= OnWin;
            }
        }
    }
}
