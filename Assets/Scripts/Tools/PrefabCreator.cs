using UnityEngine;
using UnityEngine.UI;
using UnityEditor;

namespace Gridlock.Tools
{
    /// <summary>
    /// Создаёт префаб блока для игровой сцены.
    /// Меню: Tools > Gridlock > Create Block Prefab
    /// </summary>
    public class BlockPrefabCreator : EditorWindow
    {
        private const string PrefabPath = "Assets/Prefabs/BlockPrefab.prefab";

        [MenuItem("Tools/Gridlock/Create Block Prefab")]
        public static void CreatePrefab()
        {
            // Создаём директорию
            string dir = System.IO.Path.GetDirectoryName(PrefabPath);
            if (!System.IO.Directory.Exists(dir))
                System.IO.Directory.CreateDirectory(dir);

            // Проверяем, существует ли уже префаб
            if (System.IO.File.Exists(PrefabPath))
            {
                EditorUtility.DisplayDialog("Prefab Exists", "BlockPrefab already exists!", "OK");
                return;
            }

            // Создаём GameObject
            GameObject blockGO = new GameObject("BlockPrefab");

            // SpriteRenderer
            SpriteRenderer sr = blockGO.AddComponent<SpriteRenderer>();
            sr.size = new Vector2(2f, 1f);
            sr.color = new Color(0.9f, 0.2f, 0.2f);
            sr.sortingOrder = 0;

            // BoxCollider2D
            BoxCollider2D collider = blockGO.AddComponent<BoxCollider2D>();
            collider.size = new Vector2(2f, 1f);
            collider.usedByComposite = false;

            // BlockView компонент
            blockGO.AddComponent<Gridlock.Gameplay.BlockView>();

            // Создаём префаб
            PrefabUtility.SaveAsPrefabAsset(blockGO, PrefabPath);

            // Удаляем временный GameObject
            DestroyImmediate(blockGO);

            Debug.Log($"BlockPrefab created at: {PrefabPath}");
            EditorUtility.DisplayDialog("Success", $"BlockPrefab created at:\n{PrefabPath}", "OK");

            // Загружаем префаб для проверки
            GameObject loadedPrefab = PrefabUtility.LoadPrefabContents(PrefabPath);
            PrefabUtility.SaveAsPrefabAsset(loadedPrefab, PrefabPath);
            PrefabUtility.UnloadPrefabContents(loadedPrefab);
        }
    }

    /// <summary>
    /// Создаёт все необходимые префабы за один раз.
    /// Меню: Tools > Gridlock > Create All Prefabs
    /// </summary>
    public class AllPrefabsCreator : EditorWindow
    {
        [MenuItem("Tools/Gridlock/Create All Prefabs")]
        public static void CreateAll()
        {
            // Создаём директорию
            string dir = "Assets/Prefabs";
            if (!System.IO.Directory.Exists(dir))
                System.IO.Directory.CreateDirectory(dir);

            // Создаём BlockPrefab
            CreateBlockPrefab();

            // Создаём CellPrefab для генератора
            CreateCellPrefab();

            // Создаём LevelButtonPrefab
            CreateLevelButtonPrefab();

            EditorUtility.DisplayDialog("Success", "All prefabs created!", "OK");
        }

        private static void CreateBlockPrefab()
        {
            string path = "Assets/Prefabs/BlockPrefab.prefab";
            if (System.IO.File.Exists(path)) return;

            GameObject blockGO = new GameObject("BlockPrefab");

            SpriteRenderer sr = blockGO.AddComponent<SpriteRenderer>();
            sr.size = new Vector2(2f, 1f);
            sr.color = new Color(0.9f, 0.2f, 0.2f);
            sr.sortingOrder = 0;

            BoxCollider2D collider = blockGO.AddComponent<BoxCollider2D>();
            collider.size = new Vector2(2f, 1f);

            blockGO.AddComponent<Gridlock.Gameplay.BlockView>();

            PrefabUtility.SaveAsPrefabAsset(blockGO, path);
            DestroyImmediate(blockGO);

            // Загружаем и сохраняем
            GameObject loaded = PrefabUtility.LoadPrefabContents(path);
            PrefabUtility.SaveAsPrefabAsset(loaded, path);
            PrefabUtility.UnloadPrefabContents(loaded);

            Debug.Log($"BlockPrefab created at: {path}");
        }

        private static void CreateCellPrefab()
        {
            string path = "Assets/Prefabs/CellPrefab.prefab";
            if (System.IO.File.Exists(path)) return;

            GameObject cellGO = new GameObject("CellPrefab");

            Image image = cellGO.AddComponent<Image>();
            image.color = new Color(0.2f, 0.2f, 0.2f);

            // Добавляем Text для отображения символов
            GameObject textGO = new GameObject("Text");
            textGO.transform.SetParent(cellGO.transform);
            textGO.transform.localScale = Vector3.one;
            textGO.transform.localPosition = Vector3.zero;

            Text text = textGO.AddComponent<Text>();
            text.text = "";
            text.fontSize = 16;
            text.color = Color.white;

            RectTransform textRect = textGO.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            RectTransform cellRect = cellGO.GetComponent<RectTransform>();
            cellRect.anchorMin = Vector2.zero;
            cellRect.anchorMax = Vector2.one;
            cellRect.offsetMin = Vector2.zero;
            cellRect.offsetMax = Vector2.zero;

            PrefabUtility.SaveAsPrefabAsset(cellGO, path);
            DestroyImmediate(cellGO);

            // Загружаем и сохраняем
            GameObject loaded = PrefabUtility.LoadPrefabContents(path);
            PrefabUtility.SaveAsPrefabAsset(loaded, path);
            PrefabUtility.UnloadPrefabContents(loaded);

            Debug.Log($"CellPrefab created at: {path}");
        }

        /// <summary>
        /// Создаёт префаб кнопки уровня для LevelSelect.
        /// </summary>
        public static void CreateLevelButtonPrefab()
        {
            string path = "Assets/Prefabs/LevelButtonPrefab.prefab";
            if (System.IO.File.Exists(path))
            {
                Debug.Log($"LevelButtonPrefab already exists at: {path}");
                return;
            }

            GameObject buttonGO = new GameObject("LevelButtonPrefab");

            // RectTransform
            RectTransform rect = buttonGO.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            // Button
            Button button = buttonGO.AddComponent<Button>();
            button.colors = new ColorBlock()
            {
                normalColor = new Color(0.25f, 0.4f, 0.7f),
                highlightedColor = new Color(0.35f, 0.5f, 0.8f),
                pressedColor = new Color(0.15f, 0.3f, 0.6f),
                disabledColor = new Color(0.4f, 0.4f, 0.4f)
            };

            // Background
            GameObject bgGO = new GameObject("Background");
            bgGO.transform.SetParent(buttonGO.transform);
            bgGO.transform.localScale = Vector3.one;
            bgGO.transform.localPosition = Vector3.zero;

            Image bgImage = bgGO.AddComponent<Image>();
            bgImage.color = new Color(0.25f, 0.4f, 0.7f);
            bgImage.type = Image.Type.Sliced;

            RectTransform bgRect = bgGO.GetComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.offsetMin = Vector2.zero;
            bgRect.offsetMax = Vector2.zero;

            // Level Number Text
            GameObject numberGO = new GameObject("LevelNumberText");
            numberGO.transform.SetParent(buttonGO.transform);
            numberGO.transform.localScale = Vector3.one;
            numberGO.transform.localPosition = Vector3.zero;

            Text numberText = numberGO.AddComponent<Text>();
            numberText.text = "1";
            numberText.fontSize = 24;
            numberText.fontStyle = FontStyle.Bold;
            numberText.color = Color.white;
            numberText.horizontalOverflow = HorizontalWrapMode.Overflow;
            numberText.verticalOverflow = VerticalWrapMode.Overflow;

            RectTransform numberRect = numberGO.GetComponent<RectTransform>();
            numberRect.anchorMin = new Vector2(0.5f, 1f);
            numberRect.anchorMax = new Vector2(0.5f, 1f);
            numberRect.anchoredPosition = new Vector2(0, -5);
            numberRect.sizeDelta = new Vector2(60, 30);

            // Stars Container
            GameObject starsGO = new GameObject("Stars");
            starsGO.transform.SetParent(buttonGO.transform);
            starsGO.transform.localScale = Vector3.one;
            starsGO.transform.localPosition = new Vector3(0, -25, 0);

            RectTransform starsRect = starsGO.AddComponent<RectTransform>();
            starsRect.anchorMin = new Vector2(0.5f, 0.5f);
            starsRect.anchorMax = new Vector2(0.5f, 0.5f);
            starsRect.anchoredPosition = new Vector2(0, -25);
            starsRect.sizeDelta = new Vector2(50, 15);

            HorizontalLayoutGroup hLayout = starsGO.AddComponent<HorizontalLayoutGroup>();
            hLayout.childAlignment = TextAnchor.MiddleCenter;
            hLayout.spacing = 2;

            // Lock Icon
            GameObject lockGO = new GameObject("LockIcon");
            lockGO.transform.SetParent(buttonGO.transform);
            lockGO.transform.localScale = Vector3.one;
            lockGO.transform.localPosition = new Vector3(0, -40, 0);
            lockGO.SetActive(false);

            Image lockImage = lockGO.AddComponent<Image>();
            lockImage.color = new Color(0.6f, 0.6f, 0.6f);
            lockImage.sprite = null; // Используем текст вместо спрайта

            // Lock Text
            GameObject lockTextGO = new GameObject("LockText");
            lockTextGO.transform.SetParent(lockGO.transform);
            lockTextGO.transform.localScale = Vector3.one;
            lockTextGO.transform.localPosition = Vector3.zero;

            Text lockText = lockTextGO.AddComponent<Text>();
            lockText.text = "\U0001F512";
            lockText.fontSize = 14;
            lockText.color = new Color(0.6f, 0.6f, 0.6f);

            RectTransform lockRect = lockTextGO.GetComponent<RectTransform>();
            lockRect.anchorMin = Vector2.zero;
            lockRect.anchorMax = Vector2.one;
            lockRect.offsetMin = Vector2.zero;
            lockRect.offsetMax = Vector2.zero;

            // Save as prefab
            PrefabUtility.SaveAsPrefabAsset(buttonGO, path);
            DestroyImmediate(buttonGO);

            // Load and save to finalize
            GameObject loaded = PrefabUtility.LoadPrefabContents(path);
            PrefabUtility.SaveAsPrefabAsset(loaded, path);
            PrefabUtility.UnloadPrefabContents(loaded);

            Debug.Log($"LevelButtonPrefab created at: {path}");
        }
    }
}
