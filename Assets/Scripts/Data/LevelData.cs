using UnityEngine;

namespace Gridlock.Data
{
    /// <summary>
    /// ScriptableObject для хранения данных уровня.
    /// Создаётся через меню Assets > Create > Gridlock > Level Data.
    /// </summary>
    [CreateAssetMenu(fileName = "Level", menuName = "Gridlock/Level Data")]
    public class LevelData : ScriptableObject
    {
        [Header("Level Info")]
        public int levelId;                 // порядковый номер (0-based)
        public string levelName;            // отображаемое имя
        public int optimalMoves;            // оптимальное число ходов (для звёзд)

        [Header("Level Content")]
        [TextArea(6, 6)]
        public string levelText;            // текстовое представление уровня

        [System.NonSerialized]
        private Gridlock.Core.BoardState _parsedState;

        /// <summary>
        /// Лениво парсит уровень при первом обращении.
        /// Возвращает клон для защиты закэшированного состояния.
        /// Кэш сбрасывается через Reload().
        /// </summary>
        public Gridlock.Core.BoardState GetState()
        {
            if (_parsedState == null)
                _parsedState = Data.LevelParser.Parse(levelText);
            return _parsedState.Clone();
        }

        /// <summary>
        /// Возвращает закэшированное состояние напрямую (без клона).
        /// Используется LevelManager для загрузки уровня — менеджер сам клонирует.
        /// Также доступен для тестирования кэширования.
        /// </summary>
        public Gridlock.Core.BoardState GetStateRaw()
        {
            if (_parsedState == null)
                _parsedState = Data.LevelParser.Parse(levelText);
            return _parsedState;
        }

        public void Reload()
        {
            _parsedState = null;
        }
    }
}
