using UnityEngine;

namespace Gridlock.Flow
{
    /// <summary>
    /// Сохранение прогресса через PlayerPrefs.
    /// Ключи:
    ///   Gridlock_UnlockedLevel_N — уровень N разблокирован (bool as int)
    ///   Gridlock_BestMoves_N     — лучшее число ходов для уровня N
    ///   Gridlock_SelectedLevel   — последний выбранный уровень
    /// </summary>
    public class ProgressSaver
    {
        private const string KeyPrefix = "Gridlock_";
        private const string KeyUnlocked = KeyPrefix + "UnlockedLevel_";
        private const string KeyBestMoves = KeyPrefix + "BestMoves_";
        private const string KeySelectedLevel = KeyPrefix + "SelectedLevel";

        public static ProgressSaver Instance { get; private set; }

        private const int TotalLevels = 100;
        private bool _dirty;
        private int _cachedUnlockedLevels;
        private bool _cacheValid;

        static ProgressSaver()
        {
            Instance = new ProgressSaver();
        }

        /// <summary>
        /// Принудительно сохраняет все накопленные изменения.
        /// Вызывать в конце уровня или при выходе из игры.
        /// </summary>
        public void Flush()
        {
            if (_dirty)
            {
                PlayerPrefs.Save();
                _dirty = false;
            }
        }

        /// <summary>
        /// Разблокирует уровень (и все предыдущие).
        /// </summary>
        public void UnlockLevel(int levelId)
        {
            for (int i = 0; i <= levelId && i < TotalLevels; i++)
            {
                PlayerPrefs.SetInt(KeyUnlocked + i, 1);
            }
            _dirty = true;
            _cacheValid = false;
        }

        /// <summary>
        /// Сохраняет лучшее число ходов для уровня.
        /// </summary>
        public void SaveBestMoves(int levelId, int moves)
        {
            int currentBest = GetBestMoves(levelId);
            if (currentBest == 0 || moves < currentBest)
            {
                PlayerPrefs.SetInt(KeyBestMoves + levelId, moves);
                _dirty = true;
            }
        }

        /// <summary>
        /// Получает лучшее число ходов для уровня (0 = не проходил).
        /// </summary>
        public int GetBestMoves(int levelId)
        {
            return PlayerPrefs.GetInt(KeyBestMoves + levelId, 0);
        }

        /// <summary>
        /// Текущий выбранный уровень.
        /// </summary>
        public int SelectedLevel
        {
            get => PlayerPrefs.GetInt(KeySelectedLevel, 0);
            set
            {
                PlayerPrefs.SetInt(KeySelectedLevel, value);
                _dirty = true;
            }
        }

        /// <summary>
        /// Количество разблокированных уровней.
        /// Кэшируется для избежания повторных итераций.
        /// </summary>
        public int TotalUnlockedLevels
        {
            get
            {
                if (_cacheValid)
                    return _cachedUnlockedLevels;

                int count = 0;
                for (int i = 0; i < TotalLevels; i++)
                {
                    if (PlayerPrefs.GetInt(KeyUnlocked + i, 0) == 1)
                        count++;
                }
                _cachedUnlockedLevels = count;
                _cacheValid = true;
                return count;
            }
        }

        /// <summary>
        /// Получает звёзды для уровня (0-3) на основе лучших ходов.
        /// 3 звезды = оптимально, 2 = до 150% оптимума, 1 = до 200%.
        /// </summary>
        public int GetStars(int levelId, int optimalMoves)
        {
            int best = GetBestMoves(levelId);
            if (best == 0) return 0; // не проходил

            if (best <= optimalMoves) return 3;
            if (best <= optimalMoves * 1.5f) return 2;
            if (best <= optimalMoves * 2f) return 1;
            return 0;
        }

        /// <summary>
        /// Сброс всего прогресса.
        /// </summary>
        public void ResetAll()
        {
            for (int i = 0; i < TotalLevels; i++)
            {
                PlayerPrefs.DeleteKey(KeyUnlocked + i);
                PlayerPrefs.DeleteKey(KeyBestMoves + i);
            }
            PlayerPrefs.DeleteKey(KeySelectedLevel);
            PlayerPrefs.Save();
            _dirty = false;
            _cacheValid = false;
        }
    }
}
