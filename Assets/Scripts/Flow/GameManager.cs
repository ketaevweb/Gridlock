using UnityEngine;
using UnityEngine.SceneManagement;

namespace Gridlock.Flow
{
    /// <summary>
    /// Менеджер игрового потока: переходы между сценами, хранение текущего уровня.
    /// Не синглтон-бог — хранит только текущий контекст.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Scene Names")]
        public string menuSceneName = "Menu";
        public string gameSceneName = "Game";

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        /// <summary>
        /// Загрузка сцены уровня.
        /// </summary>
        public void LoadGame(int levelId)
        {
            // Сохраняем выбранный уровень
            ProgressSaver.Instance.UnlockLevel(levelId);
            ProgressSaver.Instance.SelectedLevel = levelId;

            SceneManager.LoadScene(gameSceneName);
        }

        /// <summary>
        /// Возврат в меню.
        /// </summary>
        public void ReturnToMenu()
        {
            ProgressSaver.Instance.Flush();
            SceneManager.LoadScene(menuSceneName);
        }

        /// <summary>
        /// Загрузка следующей неломающейся сцены.
        /// </summary>
        public void LoadNextLevel()
        {
            int nextLevel = ProgressSaver.Instance.SelectedLevel + 1;
            if (nextLevel < ProgressSaver.Instance.TotalUnlockedLevels)
            {
                LoadGame(nextLevel);
            }
            else
            {
                ReturnToMenu();
            }
        }
    }
}
