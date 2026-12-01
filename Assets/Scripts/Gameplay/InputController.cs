using UnityEngine;
using Gridlock.Core;

namespace Gridlock.Gameplay
{
    /// <summary>
    /// Обработка ввода: клик по блоку + drag вдоль оси для перемещения.
    /// Использует классический Input (не Input System).
    /// </summary>
    public class InputController : MonoBehaviour
    {
        public LevelManager levelManager;

        [Header("Settings")]
        public float dragThresholdPixels = 15f;  // мин. расстояние в пикселях для определения направления
        public LayerMask blockLayer;

        private int _selectedBlockIndex = -1;
        private Vector2 _dragStartScreenPos;
        private bool _isDragging;
        private Camera _camera;

        void Awake()
        {
            _camera = Camera.main;
        }

        void Update()
        {
            if (levelManager == null) return;

            HandleInput();
        }

        private void HandleInput()
        {
            if (Input.GetMouseButtonDown(0))
            {
                SelectBlock();
            }
            else if (Input.GetMouseButtonUp(0) && _isDragging)
            {
                CommitMove();
            }
            else if (_isDragging && Input.GetMouseButton(0))
            {
                UpdateDrag();
            }
        }

        private void SelectBlock()
        {
            if (_camera == null) return;

            // OverlapPoint дешевле Raycast — проверяет только точку, а не линию
            Vector2 worldPos = _camera.ScreenToWorldPoint(Input.mousePosition);
            Collider2D hit = Physics2D.OverlapPoint(worldPos, blockLayer);

            if (hit != null)
            {
                BlockView view = hit.GetComponent<BlockView>();
                if (view != null)
                {
                    _selectedBlockIndex = view.BlockIndex;
                    _isDragging = true;
                    _dragStartScreenPos = Input.mousePosition;
                }
            }
        }

        private void UpdateDrag()
        {
            if (_selectedBlockIndex < 0) return;

            var block = levelManager.CurrentState.Blocks[_selectedBlockIndex];
            Vector2 screenPos = Input.mousePosition;
            Vector2 delta = screenPos - _dragStartScreenPos;

            ComputeDirectionAndSteps(block, delta, out int dir, out int steps);

            if (dir != 0 && steps > 0)
            {
                // Визуальная обратная связь — можно показать в BlockView
            }
        }

        private void CommitMove()
        {
            if (_selectedBlockIndex < 0)
            {
                _isDragging = false;
                return;
            }

            var block = levelManager.CurrentState.Blocks[_selectedBlockIndex];
            Vector2 screenPos = Input.mousePosition;
            Vector2 delta = screenPos - _dragStartScreenPos;

            ComputeDirectionAndSteps(block, delta, out int dir, out int steps);

            if (dir != 0 && steps > 0)
            {
                levelManager.TryMoveBlock(_selectedBlockIndex, dir, steps);
            }

            _selectedBlockIndex = -1;
            _isDragging = false;
        }

        /// <summary>
        /// Вычисляет направление и количество шагов на основе перемещения мыши.
        /// Пиксели конвертируются в клетки через cellSize из LevelManager.
        /// </summary>
        private void ComputeDirectionAndSteps(Block block, Vector2 delta, out int dir, out int steps)
        {
            dir = 0;
            steps = 0;

            if (block.orientation == Orientation.Horizontal)
            {
                if (Mathf.Abs(delta.x) > dragThresholdPixels)
                {
                    dir = Mathf.RoundToInt(Mathf.Sign(delta.x));
                    var result = MoveValidator.CanMove(levelManager.CurrentState, _selectedBlockIndex, dir);
                    if (result.success)
                    {
                        // Конвертируем пиксели в клетки
                        float cellSize = levelManager.cellSize;
                        float stepsFloat = Mathf.Abs(delta.x) / cellSize;
                        steps = Mathf.Clamp(Mathf.RoundToInt(stepsFloat), 1, result.maxSteps);
                    }
                }
            }
            else // Vertical
            {
                if (Mathf.Abs(delta.y) > dragThresholdPixels)
                {
                    dir = Mathf.RoundToInt(Mathf.Sign(delta.y));
                    var result = MoveValidator.CanMove(levelManager.CurrentState, _selectedBlockIndex, dir);
                    if (result.success)
                    {
                        float cellSize = levelManager.cellSize;
                        float stepsFloat = Mathf.Abs(delta.y) / cellSize;
                        steps = Mathf.Clamp(Mathf.RoundToInt(stepsFloat), 1, result.maxSteps);
                    }
                }
            }
        }
    }
}
