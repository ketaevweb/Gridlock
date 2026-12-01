using UnityEngine;

namespace Gridlock.Data
{
    /// <summary>
    /// Editor-хелпер для быстрого создания LevelData.
    /// </summary>
#if UNITY_EDITOR
    using UnityEditor;

    public static class LevelCreator
    {
        [MenuItem("Assets/Create/Gridlock/Sample Level 1 - Easy")]
        public static void CreateLevel1()
        {
            var level = ScriptableObject.CreateInstance<LevelData>();
            level.levelId = 0;
            level.levelName = "First Steps";
            level.optimalMoves = 4;
            level.levelText = "MM....\nMM....\nAB....\nAB....\nC.....\nC.....";

            string path = EditorUtility.SaveFilePanelInProject(
                "Save Level", "Level_01_FirstSteps", "asset", "Save level data");

            if (string.IsNullOrEmpty(path)) return;

            UnityEditor.AssetDatabase.CreateAsset(level, path);
            Debug.Log($"Created: {path}");
        }

        [MenuItem("Assets/Create/Gridlock/Sample Level 2 - Medium")]
        public static void CreateLevel2()
        {
            var level = ScriptableObject.CreateInstance<LevelData>();
            level.levelId = 1;
            level.levelName = "Traffic Jam";
            level.optimalMoves = 8;
            level.levelText = "MM....\nMM....\nABBB..\nC..D..\nC..D..\nEE....";

            string path = EditorUtility.SaveFilePanelInProject(
                "Save Level", "Level_02_TrafficJam", "asset", "Save level data");

            if (string.IsNullOrEmpty(path)) return;

            UnityEditor.AssetDatabase.CreateAsset(level, path);
            Debug.Log($"Created: {path}");
        }

        [MenuItem("Assets/Create/Gridlock/Sample Level 3 - Hard")]
        public static void CreateLevel3()
        {
            var level = ScriptableObject.CreateInstance<LevelData>();
            level.levelId = 2;
            level.levelName = "Narrow Escape";
            level.optimalMoves = 12;
            level.levelText = "....MM\n....MM\nAAAA..\n.B..C.\n.B..C.\n.D..D.";

            string path = EditorUtility.SaveFilePanelInProject(
                "Save Level", "Level_03_NarrowEscape", "asset", "Save level data");

            if (string.IsNullOrEmpty(path)) return;

            UnityEditor.AssetDatabase.CreateAsset(level, path);
            Debug.Log($"Created: {path}");
        }
    }
}
#endif
