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
        public string menuSceneName = SceneNames.MainMenu;
        public string gameSceneName = SceneNames.Game;

        /// <summary>
        /// Текущие данные загруженного уровня.
        /// </summary>
        public Data.LevelData CurrentLevelData { get; set; }

        /// <summary>
        /// Текущий номер уровня.
        /// </summary>
        public int CurrentLevelId => CurrentLevelData?.levelId ?? ProgressSaver.Instance.SelectedLevel;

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
            ProgressSaver.Instance.UnlockLevel(levelId);
            ProgressSaver.Instance.SelectedLevel = levelId;

            Data.LevelData levelData = FindLevelById(levelId);
            if (levelData != null)
            {
                CurrentLevelData = levelData;
                Gridlock.Flow.SceneManager.Instance.LoadScene(gameSceneName);
            }
            else
            {
                Debug.LogWarning($"Level {levelId} not found!");
            }
        }

        /// <summary>
        /// Загрузка уровня по LevelData.
        /// </summary>
        public void LoadGame(Data.LevelData levelData)
        {
            if (levelData == null)
            {
                Debug.LogError("LevelData is null!");
                return;
            }

            ProgressSaver.Instance.UnlockLevel(levelData.levelId);
            ProgressSaver.Instance.SelectedLevel = levelData.levelId;
            CurrentLevelData = levelData;

            Gridlock.Flow.SceneManager.Instance.LoadScene(gameSceneName);
        }

        /// <summary>
        /// Возврат в меню.
        /// </summary>
        public void ReturnToMenu()
        {
            ProgressSaver.Instance.Flush();
            CurrentLevelData = null;
            Gridlock.Flow.SceneManager.Instance.LoadScene(menuSceneName);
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

        /// <summary>
        /// Получение количества всех доступных уровней.
        /// </summary>
        public int GetAllLevelsCount()
        {
#if UNITY_EDITOR
            var guids = UnityEditor.AssetDatabase.FindAssets("t:LevelData");
            return guids.Length;
#else
            return 0;
#endif
        }

        /// <summary>
        /// Поиск уровня по ID.
        /// </summary>
        private Data.LevelData FindLevelById(int levelId)
        {
#if UNITY_EDITOR
            var guids = UnityEditor.AssetDatabase.FindAssets("t:LevelData");
            foreach (var guid in guids)
            {
                string path = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
                var level = UnityEditor.AssetDatabase.LoadAssetAtPath<Data.LevelData>(path);
                if (level != null && level.levelId == levelId)
                    return level;
            }
#endif
            return null;
        }
    }
}
