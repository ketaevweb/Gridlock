using UnityEngine;
using Gridlock.Core;

namespace Gridlock.Gameplay
{
    /// <summary>
    /// Визуальное представление одного блока.
    /// Quad с цветом + outline для главного блока.
    /// </summary>
    public class BlockView : MonoBehaviour
    {
        [Header("Appearance")]
        public Color mainBlockColor = new Color(0.9f, 0.2f, 0.2f);  // красный
        public Color normalBlockColor = new Color(0.3f, 0.6f, 0.9f); // синий

        private int _blockIndex;
        private Block _blockData;
        private SpriteRenderer _renderer;
        private GameObject _outlineGo;
        private Vector3 _targetPosition;

        public int BlockIndex => _blockIndex;

        public void Initialize(Block block, int index, float cellSize)
        {
            _blockData = block;
            _blockIndex = index;

            // Настраиваем рендерер
            _renderer = GetComponent<SpriteRenderer>();
            if (_renderer == null)
                _renderer = gameObject.AddComponent<SpriteRenderer>();

            // Размер блока
            float width = block.orientation == Orientation.Horizontal ? block.length * cellSize : cellSize;
            float height = block.orientation == Orientation.Vertical ? block.length * cellSize : cellSize;
            _renderer.size = new Vector2(width, height);

            // Цвет
            _renderer.color = block.isMain ? mainBlockColor : normalBlockColor;

            // Простой outline через дополнительный спрайт
            if (block.isMain)
            {
                SetupOutline(cellSize);
            }

            UpdatePosition(block, cellSize);
        }

        private void SetupOutline(float cellSize)
        {
            // Создаём outline-квад чуть большего размера
            float outlineSize = 0.02f;
            float width = _blockData.orientation == Orientation.Horizontal
                ? _blockData.length * cellSize + outlineSize * 2
                : cellSize + outlineSize * 2;
            float height = _blockData.orientation == Orientation.Vertical
                ? _blockData.length * cellSize + outlineSize * 2
                : cellSize + outlineSize * 2;

            _outlineGo = new GameObject("Outline");
            _outlineGo.transform.SetParent(transform);
            _outlineGo.transform.localPosition = Vector3.zero;
            _outlineGo.transform.localScale = Vector3.one;

            var outlineRenderer = _outlineGo.AddComponent<SpriteRenderer>();
            outlineRenderer.color = new Color(1f, 0.85f, 0f); // золотой
            outlineRenderer.sortingOrder = -1;
            outlineRenderer.size = new Vector2(width, height);

            // Позиционируем outline под основным блоком
            _outlineGo.transform.localPosition = new Vector3(0, 0, -0.01f);
        }

        /// <summary>
        /// Обновляет позицию блока. Используется LevelManager для синхронизации.
        /// </summary>
        public void UpdatePosition(Block block, float cellSize)
        {
            _blockData = block;

            // Центрируем доску: (0,0) в верхнем левом, доска 6x6
            // Центр доски = (Size-1)/2 = 2.5
            float centerX = (block.x + (block.orientation == Orientation.Horizontal ? block.length : 1) / 2f - 0.5f) * cellSize;
            float centerY = -(block.y + (block.orientation == Orientation.Vertical ? block.length : 1) / 2f - 0.5f) * cellSize;

            Vector3 target = new Vector3(centerX, centerY, 0);
            transform.position = target;
        }

        /// <summary>
        /// Подсветка блока при выборе.
        /// </summary>
        public void SetSelected(bool selected)
        {
            if (_renderer == null || _blockIndex < 0) return;

            _renderer.color = selected
                ? (_blockData.isMain ? new Color(1f, 0.4f, 0.4f) : new Color(0.5f, 0.8f, 1f))
                : (_blockData.isMain ? mainBlockColor : normalBlockColor);
        }

        private void OnDestroy()
        {
            // Очищаем outline GameObject, чтобы избежать утечек при перезагрузке уровня
            if (_outlineGo != null)
                Destroy(_outlineGo);
        }
    }
}
