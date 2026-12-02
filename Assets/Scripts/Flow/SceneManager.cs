using UnityEngine;
using UnityEngine.SceneManagement;

namespace Gridlock.Flow
{
    /// <summary>
    /// Названия сцен проекта.
    /// </summary>
    public static class SceneNames
    {
        public const string MainMenu = "MainMenu";
        public const string LevelSelect = "LevelSelect";
        public const string Game = "Game";
        public const string LevelGenerator = "LevelGenerator";
    }

    /// <summary>
    /// Универсальный менеджер сцен: загрузка, переходы, очистка состояния.
    /// </summary>
    public class SceneManager : MonoBehaviour
    {
        public static SceneManager Instance { get; private set; }

        public event System.Action<string> OnSceneLoaded;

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
        /// Асинхронная загрузка сцены с возможностью показа прогресс-бара.
        /// </summary>
        public void LoadScene(string sceneName, System.Action onComplete = null)
        {
            StartCoroutine(LoadSceneAsync(sceneName, onComplete));
        }

        private System.Collections.IEnumerator LoadSceneAsync(string sceneName, System.Action onComplete)
        {
            AsyncOperation asyncLoad = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(sceneName);
            asyncLoad.allowSceneActivation = true;

            while (!asyncLoad.isDone)
            {
                yield return null;
                if (asyncLoad.progress >= 0.9f)
                    asyncLoad.allowSceneActivation = true;
            }

            onComplete?.Invoke();
            OnSceneLoaded?.Invoke(sceneName);
        }

        /// <summary>
        /// Загрузка сцены главного меню.
        /// </summary>
        public void LoadMainMenu()
        {
            ProgressSaver.Instance.Flush();
            LoadScene(SceneNames.MainMenu);
        }

        /// <summary>
        /// Загрузка сцены выбора уровней.
        /// </summary>
        public void LoadLevelSelect()
        {
            LoadScene(SceneNames.LevelSelect);
        }

        /// <summary>
        /// Загрузка сцены игры с указанным уровнем.
        /// </summary>
        public void LoadGame(Gridlock.Data.LevelData levelData)
        {
            if (levelData == null)
            {
                Debug.LogError("LevelData is null!", this);
                return;
            }

            ProgressSaver.Instance.UnlockLevel(levelData.levelId);
            ProgressSaver.Instance.SelectedLevel = levelData.levelId;

            // Сохраняем данные уровня в GameManager для использования в Game scene
            GameManager.Instance.CurrentLevelData = levelData;

            LoadScene(SceneNames.Game, () =>
            {
                // Уровень будет загружен LevelManager при старте сцены
            });
        }

        /// <summary>
        /// Загрузка сцены генератора уровней.
        /// </summary>
        public void LoadLevelGenerator()
        {
            LoadScene(SceneNames.LevelGenerator);
        }

        /// <summary>
        /// Перезапуск текущей сцены (перезагрузка уровня).
        /// </summary>
        public void RestartCurrentScene()
        {
            string currentScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
            LoadScene(currentScene);
        }

        /// <summary>
        /// Загрузка следующего уровня.
        /// </summary>
        public void LoadNextLevel()
        {
            int nextLevelId = ProgressSaver.Instance.SelectedLevel + 1;
            if (nextLevelId < ProgressSaver.Instance.TotalUnlockedLevels)
            {
                LoadGame(nextLevelId);
            }
            else
            {
                LoadMainMenu();
            }
        }

        /// <summary>
        /// Загрузка уровня по ID (ищет среди всех LevelData ассетов).
        /// </summary>
        public void LoadGame(int levelId)
        {
            Gridlock.Data.LevelData levelData = FindLevelById(levelId);
            if (levelData != null)
            {
                LoadGame(levelData);
            }
            else
            {
                Debug.LogWarning($"Level with id {levelId} not found!");
                LoadMainMenu();
            }
        }

        /// <summary>
        /// Поиск LevelData ассета по ID.
        /// </summary>
        private Gridlock.Data.LevelData FindLevelById(int levelId)
        {
#if UNITY_EDITOR
            var guids = UnityEditor.AssetDatabase.FindAssets("t:LevelData");
            foreach (var guid in guids)
            {
                string path = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
                var level = UnityEditor.AssetDatabase.LoadAssetAtPath<Gridlock.Data.LevelData>(path);
                if (level != null && level.levelId == levelId)
                    return level;
            }
#endif
            return null;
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
    }
}
