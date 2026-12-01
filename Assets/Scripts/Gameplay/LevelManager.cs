using UnityEngine;
using Gridlock.Core;

namespace Gridlock.Gameplay
{
    /// <summary>
    /// Связывает BoardState (модель) с BlockView (вьюха).
    /// Загружает уровень, обрабатывает ходы, проверяет победу.
    /// </summary>
    public class LevelManager : MonoBehaviour
    {
        public event System.Action OnLevelLoaded;
        public event System.Action<int, int> OnBlockMoved;  // (blockIndex, steps)
        public event System.Action OnWin;

        [Header("References")]
        public BlockView blockPrefab;     // префаб блока (Quad + outline)
        public Transform boardContainer;  // контейнер для визуальных блоков
        public float cellSize = 1f;       // размер одной клетки

        private BoardState _boardState;
        private BlockView[] _blockViews;
        private int _moveCount;
        private System.Collections.Generic.List<BoardState> _moveHistory = new();

        public BoardState CurrentState => _boardState;
        public int MoveCount => _moveCount;

        private void Awake()
        {
            if (blockPrefab == null)
                Debug.LogError("blockPrefab is not assigned in LevelManager!", this);
            if (boardContainer == null)
                Debug.LogError("boardContainer is not assigned in LevelManager!", this);
        }

        public void LoadLevel(Data.LevelData levelData)
        {
            // GetStateRaw возвращает кэш напрямую — мы сразу клонируем для истории.
            // Это избегает двойного клонирования (GetState возвращает клон,
            // затем мы снова клонируем для истории).
            _boardState = levelData.GetStateRaw();
            _moveCount = 0;
            _moveHistory.Clear();

            // Сохраняем начальное состояние для отмены
            _moveHistory.Add(_boardState.Clone());

            SpawnBlockViews();
            OnLevelLoaded?.Invoke();
        }

        private void SpawnBlockViews()
        {
            if (boardContainer == null)
            {
                Debug.LogError("boardContainer is not assigned!", this);
                return;
            }

            foreach (Transform child in boardContainer)
                Destroy(child.gameObject);

            _blockViews = new BlockView[_boardState.Blocks.Count];

            for (int i = 0; i < _boardState.Blocks.Count; i++)
            {
                var block = _boardState.Blocks[i];
                var go = Instantiate(blockPrefab, boardContainer);
                go.Initialize(block, i, cellSize);
                _blockViews[i] = go;
            }

            UpdateVisuals();
        }

        /// <summary>
        /// Попытка сдвинуть блок. Возвращает true, если ход выполнен.
        /// </summary>
        public bool TryMoveBlock(int blockIndex, int direction, int steps)
        {
            var result = MoveValidator.CanMove(_boardState, blockIndex, direction);
            if (!result.success || steps < 1 || steps > result.maxSteps)
                return false;

            // Сохраняем состояние для отмены.
            // Обрезаем историю при новом ходе после отмены.
            while (_moveHistory.Count > 1)
                _moveHistory.RemoveAt(_moveHistory.Count - 1);

            _moveHistory.Add(_boardState.Clone());

            _boardState.ApplyMove(blockIndex, direction, steps);
            _moveCount++;

            UpdateVisuals();
            OnBlockMoved?.Invoke(blockIndex, steps);

            // Проверка победы
            if (_boardState.IsMainBlockEscaped())
            {
                OnWin?.Invoke();
            }

            return true;
        }

        /// <summary>
        /// Отмена последнего хода.
        /// </summary>
        public bool UndoLastMove()
        {
            if (_moveHistory.Count <= 1) return false;

            _moveHistory.RemoveAt(_moveHistory.Count - 1);
            _boardState = _moveHistory[_moveHistory.Count - 1];
            _moveCount = Mathf.Max(0, _moveCount - 1);

            UpdateVisuals();
            return true;
        }

        /// <summary>
        /// Перезагрузка уровня.
        /// </summary>
        public void Restart()
        {
            if (_moveHistory.Count == 0) return;

            _boardState = _moveHistory[0].Clone();
            _moveCount = 0;
            _moveHistory.Clear();
            _moveHistory.Add(_boardState.Clone());

            UpdateVisuals();
        }

        private void UpdateVisuals()
        {
            for (int i = 0; i < _blockViews.Length; i++)
            {
                if (_blockViews[i] != null)
                    _blockViews[i].UpdatePosition(_boardState.Blocks[i], cellSize);
            }
        }

        public int GetMoveCount() => _moveCount;
        public BoardState GetState() => _boardState.Clone();
    }
}
