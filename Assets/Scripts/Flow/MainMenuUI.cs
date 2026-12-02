using UnityEngine;
using UnityEngine.UI;

namespace Gridlock.Flow
{
    /// <summary>
    /// Менеджер главного меню: кнопки Play, Generate Levels, Settings.
    /// </summary>
    public class MainMenuUI : MonoBehaviour
    {
        [Header("Buttons")]
        public Button playButton;
        public Button generateButton;
        public Button settingsButton;
        public Button quitButton;

        [Header("Panel")]
        public GameObject settingsPanel;

        private void Start()
        {
            // ЕслиQuit недоступен в editor (не имеет смысла)
#if UNITY_EDITOR
            if (quitButton != null)
                quitButton.gameObject.SetActive(false);
#endif

            // Подключаем кнопки
            if (playButton != null)
                playButton.onClick.AddListener(OnPlayClicked);

            if (generateButton != null)
                generateButton.onClick.AddListener(OnGenerateClicked);

            if (settingsButton != null)
                settingsButton.onClick.AddListener(OnSettingsClicked);

            if (quitButton != null)
                quitButton.onClick.AddListener(OnQuitClicked);

            // Скрываем панель настроек по умолчанию
            if (settingsPanel != null)
                settingsPanel.SetActive(false);
        }

        private void OnPlayClicked()
        {
            SceneManager.Instance.LoadLevelSelect();
        }

        private void OnGenerateClicked()
        {
            SceneManager.Instance.LoadLevelGenerator();
        }

        private void OnSettingsClicked()
        {
            if (settingsPanel != null)
                settingsPanel.SetActive(!settingsPanel.activeSelf);
        }

        private void OnQuitClicked()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
