using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Gridlock.Core
{
    /// <summary>
    /// Направление блока: горизонтальный (движется влево-вправо) или вертикальный (вверх-вниз).
    /// </summary>
    public enum Orientation { Horizontal, Vertical }

    /// <summary>
    /// Описание одного блока на доске. Структура — иммутабельная, копируется дёшево.
    /// </summary>
    [Serializable]
    public struct Block
    {
        public int x;               // позиция головной клетки (верхний левый угол)
        public int y;
        public int length;          // 2 или 3 клетки
        public Orientation orientation;
        public bool isMain;         // главный блок (красный, цель — вывести его)

        public Block(int x, int y, int length, Orientation orientation, bool isMain = false)
        {
            this.x = x;
            this.y = y;
            this.length = length;
            this.orientation = orientation;
            this.isMain = isMain;
        }

        /// <summary>
        /// Заполняет клетки блока в предоставленный буфер.
        /// Возвращает количество заполненных ячеек (2 или 3).
        /// </summary>
        public int GetCells(Span<(int cx, int cy)> buffer)
        {
            int count = 0;
            for (int k = 0; k < length; k++)
            {
                buffer[count].cx = x + (orientation == Orientation.Horizontal ? k : 0);
                buffer[count].cy = y + (orientation == Orientation.Vertical ? k : 0);
                count++;
            }
            return count;
        }

        public override string ToString()
        {
            return $"Block({x},{y} len={length} {orientation} main={isMain})";
        }
    }

    /// <summary>
    /// Чистая модель игрового поля (без MonoBehaviour, без зависимостей от Unity).
    /// Можно тестировать в NUnit.
    /// </summary>
    [Serializable]
    public class BoardState
    {
        public const int Size = 6;

        public List<Block> Blocks { get; set; } = new();

        /// <summary>
        /// Кэшированная сетка занятости. Пересчитывается при изменении состояния.
        /// 0 = свободно, 1..N = индекс блока + 1.
        /// </summary>
        private int[,] _occupancyGrid;
        private bool _occupancyGridDirty;

        /// <summary>
        /// Сетка занятости: 0 = свободно, 1..N = индекс блока + 1.
        /// Лениво пересчитывается при первом обращении после изменения.
        /// </summary>
        public int[,] OccupancyGrid
        {
            get
            {
                if (!_occupancyGridDirty)
                    return _occupancyGrid;

                _occupancyGrid = new int[Size, Size];
                for (int i = 0; i < Blocks.Count; i++)
                {
                    var b = Blocks[i];
                    Span<(int cx, int cy)> buffer = stackalloc (int, int)[3];
                    int count = b.GetCells(buffer);
                    for (int k = 0; k < count; k++)
                    {
                        _occupancyGrid[buffer[k].cy, buffer[k].cx] = i + 1;
                    }
                }
                _occupancyGridDirty = false;
                return _occupancyGrid;
            }
        }

        /// <summary>
        /// Помечает сетку занятости как устаревшую.
        /// Вызывается после ApplyMove.
        /// </summary>
        private void InvalidateOccupancyGrid()
        {
            _occupancyGridDirty = true;
        }

        /// <summary>
        /// Сколько клеток свободно в направлении dir (+1 = вправо / вниз, -1 = влево / вверх)
        /// от конца блока.
        /// </summary>
        public int FreePath(Block block, int dir)
        {
            int free = 0;
            int px = block.orientation == Orientation.Horizontal
                ? block.x + dir * block.length
                : block.x;
            int py = block.orientation == Orientation.Vertical
                ? block.y + dir * block.length
                : block.y;

            var grid = OccupancyGrid;

            while (px >= 0 && px < Size && py >= 0 && py < Size)
            {
                if (grid[py, px] != 0) break;
                free++;
                px += block.orientation == Orientation.Horizontal ? dir : 0;
                py += block.orientation == Orientation.Vertical ? dir : 0;
            }
            return free;
        }

        /// <summary>
        /// Применяет ход: сдвигает блок на steps клеток в направлении dir.
        /// </summary>
        public void ApplyMove(int blockIndex, int dir, int steps)
        {
            var b = Blocks[blockIndex];
            b.x += (b.orientation == Orientation.Horizontal ? dir * steps : 0);
            b.y += (b.orientation == Orientation.Vertical ? dir * steps : 0);
            Blocks[blockIndex] = b;
            InvalidateOccupancyGrid();
        }

        /// <summary>
        /// Клонирует состояние доски (для стека отмены хода).
        /// </summary>
        public BoardState Clone()
        {
            return new BoardState
            {
                Blocks = new List<Block>(Blocks)
            };
        }

        /// <summary>
        /// Индекс главного блока, или -1 если не найден.
        /// Кэшируется после первого вычисления.
        /// </summary>
        private int _cachedMainBlockIndex = -1;
        private bool _mainBlockIndexCached;

        public int MainBlockIndex
        {
            get
            {
                if (_mainBlockIndexCached && _cachedMainBlockIndex >= 0 && _cachedMainBlockIndex < Blocks.Count && Blocks[_cachedMainBlockIndex].isMain)
                    return _cachedMainBlockIndex;

                for (int i = 0; i < Blocks.Count; i++)
                {
                    if (Blocks[i].isMain)
                    {
                        _cachedMainBlockIndex = i;
                        _mainBlockIndexCached = true;
                        return i;
                    }
                }
                return -1;
            }
        }

        /// <summary>
        /// Проверка: главный блок достиг выхода (правый край доски).
        /// Главный блок — горизонтальный, выход справа.
        /// </summary>
        public bool IsMainBlockEscaped()
        {
            int mi = MainBlockIndex;
            if (mi < 0) return false;
            var main = Blocks[mi];
            if (main.orientation != Orientation.Horizontal) return false;
            // Выход — правый край (колонка Size-1). Главный блок должен заканчиваться на колонке Size-1.
            return main.x + main.length - 1 >= Size - 1;
        }

        /// <summary>
        /// Валидация целостности: нет ли перекрытий блоков и выхода за границы.
        /// </summary>
        public bool IsValid()
        {
            var grid = new int[Size, Size];

            foreach (var b in Blocks)
            {
                // Проверка границ
                if (b.x < 0 || b.y < 0) return false;
                if (b.orientation == Orientation.Horizontal)
                {
                    if (b.x + b.length > Size) return false;
                }
                else
                {
                    if (b.y + b.length > Size) return false;
                }

                // Проверка перекрытий
                Span<(int cx, int cy)> buffer = stackalloc (int, int)[3];
                int count = b.GetCells(buffer);
                for (int k = 0; k < count; k++)
                {
                    if (grid[buffer[k].cy, buffer[k].cx] != 0) return false;
                    grid[buffer[k].cy, buffer[k].cx] = 1;
                }
            }

            return true;
        }

        public override string ToString()
        {
            var grid = new char[Size, Size];
            for (int y = 0; y < Size; y++)
                for (int x = 0; x < Size; x++)
                    grid[y, x] = '.';

            // Используем индекс цикла вместо O(n) IndexOf
            for (int i = 0; i < Blocks.Count; i++)
            {
                var b = Blocks[i];
                char c = b.isMain ? 'M' : (char)('A' + i);
                Span<(int cx, int cy)> buffer = stackalloc (int, int)[3];
                int count = b.GetCells(buffer);
                for (int k = 0; k < count; k++)
                {
                    grid[buffer[k].cy, buffer[k].cx] = c;
                }
            }

            var sb = new System.Text.StringBuilder();
            for (int y = 0; y < Size; y++)
            {
                for (int x = 0; x < Size; x++)
                    sb.Append(grid[y, x]);
                sb.AppendLine();
            }
            return sb.ToString();
        }
    }
}
