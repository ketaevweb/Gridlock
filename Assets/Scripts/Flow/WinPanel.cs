using UnityEngine;
using UnityEngine.UI;

namespace Gridlock.Flow
{
    /// <summary>
    /// Панель победы: показывает результат уровня, звёзды, кнопки "Далее" и "В меню".
    /// </summary>
    public class WinPanel : MonoBehaviour
    {
        public static WinPanel Instance { get; private set; }

        [Header("UI Elements")]
        public Text levelNameText;
        public Text movesText;
        public Text starsText;
        public Button nextLevelButton;
        public Button replayButton;
        public Button mainMenuButton;

        [Header("Animations")]
        public float showDuration = 0.5f;
        public float delayBeforeShow = 0.3f;

        private bool _isShown;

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
            _isShown = false;
            gameObject.SetActive(false);

            if (nextLevelButton != null)
                nextLevelButton.onClick.AddListener(OnNextLevelClicked);

            if (replayButton != null)
                replayButton.onClick.AddListener(OnReplayClicked);

            if (mainMenuButton != null)
                mainMenuButton.onClick.AddListener(OnMainMenuClicked);
        }

        /// <summary>
        /// Показать панель победы с задержкой.
        /// </summary>
        public void Show(float delay = 0.3f)
        {
            if (_isShown) return;
            _isShown = true;

            gameObject.SetActive(true);

            // Анимация появления
            CanvasGroup cg = GetComponent<CanvasGroup>();
            if (cg == null) cg = gameObject.AddComponent<CanvasGroup>();
            cg.alpha = 0f;
            cg.interactable = false;
            cg.blocksRaycasts = false;

            StartCoroutine(ShowAnimation(cg, delay));
        }

        private System.Collections.IEnumerator ShowAnimation(CanvasGroup cg, float delay)
        {
            yield return new WaitForSeconds(delay);

            float t = 0f;
            while (t < showDuration)
            {
                t += Time.deltaTime;
                float alpha = Mathf.Lerp(0f, 1f, t / showDuration);
                cg.alpha = alpha;

                if (t > showDuration * 0.5f)
                {
                    cg.interactable = true;
                    cg.blocksRaycasts = true;
                }
            }

            cg.alpha = 1f;
        }

        /// <summary>
        /// Скрыть панель победы.
        /// </summary>
        public void Hide()
        {
            _isShown = false;
            gameObject.SetActive(false);
        }

        private void OnNextLevelClicked()
        {
            Hide();
            GameManager.Instance.LoadNextLevel();
        }

        private void OnReplayClicked()
        {
            Hide();
            if (GameManager.Instance?.CurrentLevelData != null)
            {
                GameManager.Instance.LoadGame(GameManager.Instance.CurrentLevelData);
            }
        }

        private void OnMainMenuClicked()
        {
            Hide();
            GameManager.Instance.ReturnToMenu();
        }

        /// <summary>
        /// Обновить данные на панели.
        /// </summary>
        public void UpdateData(string levelName, int moves, int stars, int maxStars = 3)
        {
            if (levelNameText != null)
                levelNameText.text = levelName;

            if (movesText != null)
                movesText.text = $"Ходов: {moves}";

            if (starsText != null)
                starsText.text = new string('★', stars) + new string('☆', maxStars - stars);
        }
    }
}
