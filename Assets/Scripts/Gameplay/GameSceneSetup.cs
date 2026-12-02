using UnityEngine;
using UnityEngine.SceneManagement;
using Gridlock.Gameplay;
using Gridlock.Data;

namespace Gridlock.Gameplay
{
    /// <summary>
    /// Автоматическая настройка игровой сцены: создаёт все необходимые объекты,
    /// настраивает камеру, контейнер доски, LevelManager, InputController и т.д.
    /// Вызывается один раз при старте сцены.
    /// </summary>
    public class GameSceneSetup : MonoBehaviour
    {
        [Header("Prefabs")]
        public BlockView blockPrefab;
        public GameObject gridBackgroundPrefab;

        [Header("Camera Settings")]
        public float cameraSize = 5f;
        public Color backgroundColor = new Color(0.19f, 0.3f, 0.48f);

        [Header("Board Settings")]
        public float cellSize = 1f;
        public Vector3 boardCenter = new Vector3(2.5f, -2.5f, 0);

        private void Awake()
        {
            EnsureBlockPrefab();
            SetupCamera();
            CreateBoardContainer();
            CreateLevelManager();
            CreateInputController();
            LoadCurrentLevel();
        }

        /// <summary>
        /// Настройка камеры.
        /// </summary>
        private void SetupCamera()
        {
            Camera cam = Camera.main;
            if (cam != null)
            {
                cam.orthographicSize = cameraSize;
                cam.backgroundColor = backgroundColor;
                cam.transform.position = new Vector3(2.5f, -2.5f, -10f);
            }
        }

        /// <summary>
        /// Создание контейнера для блоков.
        /// </summary>
        private void CreateBoardContainer()
        {
            // Проверяем, есть ли уже boardContainer в сцене
            Transform existingContainer = FindObjectOfType<Transform>();
            if (existingContainer != null && existingContainer.name == "BoardContainer")
                return;

            // Создаём контейнер
            GameObject containerGO = new GameObject("BoardContainer");
            containerGO.transform.position = boardCenter;
            containerGO.transform.rotation = Quaternion.identity;

            // Создаём фон
            if (gridBackgroundPrefab != null)
            {
                GameObject bg = Instantiate(gridBackgroundPrefab, containerGO.transform);
                bg.name = "GridBackground";
            }
            else
            {
                // Создаём фон программно
                CreateGridBackground(containerGO);
            }
        }

        /// <summary>
        /// Создание фонового грида программно.
        /// </summary>
        private void CreateGridBackground(GameObject containerGO)
        {
            // Создаём фон-прямоугольник
            GameObject bgGO = new GameObject("GridBackground");
            bgGO.transform.SetParent(containerGO.transform);
            bgGO.transform.localPosition = Vector3.zero;
            bgGO.transform.localRotation = Quaternion.identity;
            bgGO.transform.localScale = Vector3.one;

            SpriteRenderer sr = bgGO.AddComponent<SpriteRenderer>();
            float boardSize = cellSize * 6;
            sr.size = new Vector2(boardSize + 0.2f, boardSize + 0.2f);
            sr.color = new Color(0.1f, 0.1f, 0.15f);
            sr.sortingOrder = -10;

            // Рисуем линии сетки
            CreateGridLines(containerGO);
        }

        /// <summary>
        /// Создание линий сетки.
        /// </summary>
        private void CreateGridLines(GameObject containerGO)
        {
            GameObject linesGO = new GameObject("GridLines");
            linesGO.transform.SetParent(containerGO.transform);
            linesGO.transform.localPosition = Vector3.zero;
            linesGO.transform.localRotation = Quaternion.identity;

            LineRenderer[] lineRenderers = new LineRenderer[12]; // 6 vertical + 6 horizontal

            for (int i = 0; i < 12; i++)
            {
                GameObject lineGO = new GameObject(i < 6 ? $"VLine{i}" : $"HLine{i - 6}");
                lineGO.transform.SetParent(linesGO.transform);
                lineGO.transform.localPosition = Vector3.zero;
                lineGO.transform.localRotation = Quaternion.identity;

                LineRenderer lr = lineGO.AddComponent<LineRenderer>();
                lr.material = new Material(Shader.Find("Universal Render Pipeline/Unlit/Shader"));
                lr.startWidth = 0.02f;
                lr.endWidth = 0.02f;
                lr.startColor = new Color(0.3f, 0.3f, 0.35f);
                lr.endColor = new Color(0.3f, 0.3f, 0.35f);
                lr.positionCount = 2;
                lr.loop = false;
                lr.useWorldSpace = true;

                lineRenderers[i] = lr;

                if (i < 6)
                {
                    // Вертикальные линии
                    float x = i * cellSize - 0.5f * cellSize;
                    lr.SetPositions(new[] {
                        new Vector3(x, -5.5f * cellSize, 0),
                        new Vector3(x, 0.5f * cellSize, 0)
                    });
                }
                else
                {
                    // Горизонтальные линии
                    int row = i - 6;
                    float y = -row * cellSize + 0.5f * cellSize;
                    lr.SetPositions(new[] {
                        new Vector3(-0.5f * cellSize, y, 0),
                        new Vector3(5.5f * cellSize, y, 0)
                    });
                }
            }
        }

        /// <summary>
        /// Создание LevelManager.
        /// </summary>
        private void CreateLevelManager()
        {
            // Проверяем, есть ли уже LevelManager
            if (FindObjectOfType<LevelManager>() != null)
                return;

            GameObject lmGO = new GameObject("LevelManager");
            LevelManager lm = lmGO.AddComponent<LevelManager>();

            // Находим boardContainer
            Transform boardContainer = null;
            foreach (Transform child in GameObject.FindObjectsOfType<Transform>())
            {
                if (child.name == "BoardContainer")
                {
                    boardContainer = child;
                    break;
                }
            }

            lm.blockPrefab = blockPrefab;
            lm.boardContainer = boardContainer;
            lm.cellSize = cellSize;
        }

        /// <summary>
        /// Создание InputController.
        /// </summary>
        private void CreateInputController()
        {
            // Проверяем, есть ли уже InputController
            if (FindObjectOfType<InputController>() != null)
                return;

            GameObject icGO = new GameObject("InputController");
            InputController ic = icGO.AddComponent<InputController>();

            // Находим LevelManager
            LevelManager lm = FindObjectOfType<LevelManager>();
            if (lm != null)
                ic.levelManager = lm;

            // Создаём блок-слой
            if (ic.blockLayer == 0)
            {
                LayerMask blockLayer = 1 << LayerMask.NameToLayer("Default");
                ic.blockLayer = blockLayer;
            }
        }

        /// <summary>
        /// Загрузка текущего уровня.
        /// </summary>
        private void LoadCurrentLevel()
        {
            LevelManager lm = FindObjectOfType<LevelManager>();
            if (lm == null)
            {
                Debug.LogError("LevelManager not found in scene!", this);
                return;
            }

            Gridlock.Data.LevelData levelData = Gridlock.Flow.GameManager.Instance?.CurrentLevelData;
            if (levelData != null)
            {
                lm.LoadLevel(levelData);
            }
            else
            {
                Debug.LogWarning("No LevelData assigned to GameManager!", this);
            }
        }

        /// <summary>
        /// Создание блока-префаба если не назначен.
        /// </summary>
        private void EnsureBlockPrefab()
        {
            if (blockPrefab != null) return;

#if UNITY_EDITOR
            // Try to load from Assets/Prefabs/
            string prefabPath = "Assets/Prefabs/BlockPrefab.prefab";
            if (System.IO.File.Exists(prefabPath))
            {
                blockPrefab = UnityEditor.AssetDatabase.LoadAssetAtPath<BlockView>(prefabPath);
                if (blockPrefab != null)
                {
                    Debug.Log($"Loaded BlockPrefab from {prefabPath}");
                    return;
                }
            }
#endif

            // Create block as fallback
            GameObject blockGO = new GameObject("BlockPrefab");
            blockGO.SetActive(false);

            SpriteRenderer sr = blockGO.AddComponent<SpriteRenderer>();
            sr.size = new Vector2(2f, 1f);
            sr.color = new Color(0.9f, 0.2f, 0.2f);

            BoxCollider2D collider = blockGO.AddComponent<BoxCollider2D>();
            collider.size = new Vector2(2f, 1f);

            BlockView bv = blockGO.AddComponent<BlockView>();
            blockPrefab = bv;
        }
    }
}
