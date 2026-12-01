using System;

namespace Gridlock.Core
{
    /// <summary>
    /// Результат валидации хода.
    /// </summary>
    [Serializable]
    public struct MoveResult
    {
        public bool success;
        public int maxSteps;        // макс. клеток, куда можно сдвинуться

        public static MoveResult Fail() => new MoveResult { success = false, maxSteps = 0 };
        public static MoveResult Ok(int steps) => new MoveResult { success = true, maxSteps = steps };
    }

    /// <summary>
    /// Статический класс для проверки допустимости ходов.
    /// Не зависит от Unity.
    /// </summary>
    public static class MoveValidator
    {
        /// <summary>
        /// Проверяет, можно ли сдвинуть блок blockIndex в направлении dir (+1 или -1).
        /// Возвращает макс. количество клеток, на которое можно сдвинуться.
        /// </summary>
        public static MoveResult CanMove(BoardState board, int blockIndex, int dir)
        {
            if (blockIndex < 0 || blockIndex >= board.Blocks.Count)
                return MoveResult.Fail();

            if (dir != 1 && dir != -1)
                return MoveResult.Fail();

            var block = board.Blocks[blockIndex];
            int free = board.FreePath(block, dir);
            return MoveResult.Ok(free);
        }

        /// <summary>
        /// Выполняет валидированный ход. Возвращает true при успехе, false при неудаче.
        /// Не бросает исключений — безопасно для игрового кода.
        /// </summary>
        public static bool TryExecuteMove(BoardState board, int blockIndex, int dir, int steps)
        {
            var result = CanMove(board, blockIndex, dir);
            if (!result.success || steps < 1 || steps > result.maxSteps)
                return false;

            board.ApplyMove(blockIndex, dir, steps);
            return true;
        }

        /// <summary>
        /// Выполняет ход. Бросает ArgumentException при некорректных данных.
        /// Используйте TryExecuteMove для безопасного вызова.
        /// </summary>
        public static void ExecuteMove(BoardState board, int blockIndex, int dir, int steps)
        {
            if (!TryExecuteMove(board, blockIndex, dir, steps))
                throw new ArgumentException(
                    $"Cannot move block {blockIndex} dir={dir} steps={steps}. Max steps: {CanMove(board, blockIndex, dir).maxSteps}");
        }

        /// <summary>
        /// Возвращает все возможные ходы для текущего состояния доски.
        /// Каждый ход: (blockIndex, direction, maxSteps).
        /// </summary>
        public static MoveResult[] GetAllMoves(BoardState board)
        {
            var moves = new MoveResult[board.Blocks.Count * 2];
            int idx = 0;

            for (int i = 0; i < board.Blocks.Count; i++)
            {
                moves[idx++] = CanMove(board, i, 1);   // вправо / вниз
                moves[idx++] = CanMove(board, i, -1);   // влево / вверх
            }

            return moves;
        }

        /// <summary>
        /// Есть ли хотя бы один возможный ход? Ранний возврат без аллокаций.
        /// </summary>
        public static bool HasAnyMove(BoardState board)
        {
            for (int i = 0; i < board.Blocks.Count; i++)
            {
                if (CanMove(board, i, 1).success) return true;
                if (CanMove(board, i, -1).success) return true;
            }
            return false;
        }
    }
}
