#if UNITY_EDITOR
using UnityEngine;

namespace Gridlock.Tools
{
    /// <summary>
    /// Editor-утилита для валидации уровней.
    /// Меню: Tools > Gridlock > Validate All Levels
    /// </summary>

    using UnityEditor;

    public static class LevelValidator
    {
        [MenuItem("Tools/Gridlock/Validate All Levels")]
        public static void ValidateAllLevels()
        {
            var levels = UnityEditor.AssetDatabase.FindAssets("t:LevelData");
            int total = levels.Length;
            int passed = 0;
            int failed = 0;

            Debug.Log($"=== Gridlock Level Validator ===");
            Debug.Log($"Found {total} level(s).");

            foreach (var guid in levels)
            {
                string path = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
                var level = UnityEditor.AssetDatabase.LoadAssetAtPath<Gridlock.Data.LevelData>(path);

                if (level == null) continue;

                try
                {
                    var state = level.GetState();

                    // Проверяем, что главный блок не уже на месте
                    bool alreadySolved = state.IsMainBlockEscaped();

                    // Проверяем, что есть хотя бы один ход
                    bool hasMoves = Gridlock.Core.MoveValidator.HasAnyMove(state);

                    if (alreadySolved)
                    {
                        Debug.LogWarning($"[WARN] {level.name}: Main block is already escaped! Level is trivially solved.", level);
                    }

                    if (!hasMoves)
                    {
                        Debug.LogError($"[FAIL] {level.name}: No possible moves! Level is unsolvable.", level);
                        failed++;
                    }
                    else
                    {
                        Debug.Log($"[OK] {level.name}: {state.Blocks.Count} blocks, moves available.", level);
                        passed++;
                    }
                }
                catch (System.Exception e)
                {
                    Debug.LogError($"[FAIL] {level.name}: {e.Message}", level);
                    failed++;
                }
            }

            Debug.Log($"=== Results: {passed} passed, {failed} failed out of {total} ===");
        }

        [MenuItem("Tools/Gridlock/Validate Current Level")]
        public static void ValidateSelectedLevel()
        {
            var level = Selection.activeObject as Gridlock.Data.LevelData;
            if (level == null)
            {
                Debug.LogWarning("No LevelData selected in the Project window.");
                return;
            }

            try
            {
                var state = level.GetState();
                bool escaped = state.IsMainBlockEscaped();
                bool hasMoves = Gridlock.Core.MoveValidator.HasAnyMove(state);

                Debug.Log($"=== Level: {level.name} ===");
                Debug.Log($"Blocks: {state.Blocks.Count}");
                Debug.Log($"Main block escaped: {escaped}");
                Debug.Log($"Has moves: {hasMoves}");
                Debug.Log($"Board:\n{state}");

                if (escaped)
                    Debug.LogWarning("Level is trivially solved!", level);
                else if (!hasMoves)
                    Debug.LogError("Level is unsolvable!", level);
                else
                    Debug.Log("Level is valid!", level);
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Validation failed: {e.Message}", level);
            }
        }
    }
}
#endif