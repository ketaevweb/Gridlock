using System;
using System.Collections.Generic;
using System.Linq;
using Gridlock.Core;

namespace Gridlock.Data
{
    /// <summary>
    /// Парсер текстового формата уровня.
    /// Формат: 6 строк по 6 символов.
    ///   Буква = блок (одинаковая буква = один блок).
    ///   '.'   = пустая клетка.
    ///   'M'   = главный блок (уникальная буква, должен быть один).
    ///   'X'   = стена (опционально, для продвинутых уровней).
    /// Пример:
    ///   AA..BB..
    ///   AAXBB.CC
    ///   AAXDD.CC
    ///   ........
    ///   EE..FFG.
    ///   EE..FFG.
    /// </summary>
    public static class LevelParser
    {
        public const int DefaultSize = 6;

        /// <summary>
        /// Парсит строковый уровень в BoardState.
        /// Каждая строка — строка с символами, разделённая '\n'.
        /// </summary>
        public static BoardState Parse(string levelText)
        {
            if (string.IsNullOrEmpty(levelText))
                throw new ArgumentException("Level text cannot be null or empty.");

            // Поддерживает \n, \r\n и \r — любые разделители строк
            var lines = levelText.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                                 .Select(l => l.Trim())
                                 .ToArray();

            if (lines.Length != DefaultSize)
                throw new ArgumentException(
                    $"Expected {DefaultSize} lines, got {lines.Length}.");

            // Проверяем ширину
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Length != DefaultSize)
                    throw new ArgumentException(
                        $"Line {i} has {lines[i].Length} chars, expected {DefaultSize}.");
            }

            // Собираем уникальные буквы и их позиции
            var letterPositions = new Dictionary<char, List<(int x, int y)>>();
            bool foundMain = false;

            for (int y = 0; y < DefaultSize; y++)
            {
                for (int x = 0; x < DefaultSize; x++)
                {
                    char c = lines[y][x];
                    if (c == '.' || c == 'X') continue;

                    if (!letterPositions.ContainsKey(c))
                        letterPositions[c] = new List<(int x, int y)>();

                    letterPositions[c].Add((x, y));

                    if (c == 'M')
                    {
                        foundMain = true;
                    }
                }
            }

            if (!foundMain)
                throw new ArgumentException("No main block ('M') found in level.");

            // Строим блоки
            var blocks = new List<Block>();
            int mainIndex = -1;

            foreach (var kvp in letterPositions)
            {
                var positions = kvp.Value;
                bool isMain = kvp.Key == 'M';

                if (positions.Count < 2)
                    throw new ArgumentException(
                        $"Block '{kvp.Key}' has only {positions.Count} cell(s), need at least 2.");

                // Определяем ориентацию по расположению позиций
                int minX = int.MaxValue, maxX = int.MinValue;
                int minY = int.MaxValue, maxY = int.MinValue;

                foreach (var pos in positions)
                {
                    minX = Math.Min(minX, pos.x);
                    maxX = Math.Max(maxX, pos.x);
                    minY = Math.Min(minY, pos.y);
                    maxY = Math.Max(maxY, pos.y);
                }

                Orientation orientation;
                int length;
                int x, y;

                if (maxX > minX)
                {
                    orientation = Orientation.Horizontal;
                    length = maxX - minX + 1;
                    x = minX;
                    y = minY;
                }
                else
                {
                    orientation = Orientation.Vertical;
                    length = maxY - minY + 1;
                    x = minX;
                    y = minY;
                }

                if (length < 2 || length > 3)
                    throw new ArgumentException(
                        $"Block '{kvp.Key}' has length {length}, must be 2 or 3.");

                if (isMain && orientation != Orientation.Horizontal)
                    throw new ArgumentException("Main block must be horizontal.");

                var block = new Block(x, y, length, orientation, isMain);
                blocks.Add(block);

                if (isMain) mainIndex = blocks.Count - 1;
            }

            if (mainIndex < 0)
                throw new ArgumentException("Main block index is invalid.");

            // Главный блок всегда первый
            blocks.Sort((a, b) =>
            {
                if (a.isMain && !b.isMain) return -1;
                if (!a.isMain && b.isMain) return 1;
                return 0;
            });

            // Проверяем, что все клетки букв заполнены (нет пропусков внутри блока).
            // Используем letterPositions вместо block.Cells() + blocks.IndexOf() — O(n) вместо O(n²).
            foreach (var kvp in letterPositions)
            {
                char symbol = kvp.Key;
                var positions = kvp.Value;

                // Определяем границы блока
                int minX = int.MaxValue, maxX = int.MinValue;
                int minY = int.MaxValue, maxY = int.MinValue;
                foreach (var pos in positions)
                {
                    minX = Math.Min(minX, pos.x);
                    maxX = Math.Max(maxX, pos.x);
                    minY = Math.Min(minY, pos.y);
                    maxY = Math.Max(maxY, pos.y);
                }

                // Проверяем, что все клетки в пределах bounding box имеют правильный символ
                for (int cy = minY; cy <= maxY; cy++)
                {
                    for (int cx = minX; cx <= maxX; cx++)
                    {
                        char c = lines[cy][cx];
                        if (c != symbol)
                            throw new ArgumentException(
                                $"Block '{symbol}' has unexpected char '{c}' at ({cx},{cy}).");
                    }
                }
            }

            var state = new BoardState { Blocks = blocks };

            if (!state.IsValid())
                throw new ArgumentException("Parsed board has overlapping blocks or is out of bounds.");

            return state;
        }

        /// <summary>
        /// Парсит уровень из строки, где каждая строка уровня разделена ';'.
        /// Формат: "MM....;MM....;AB....;AB....;C.....;C....."
        /// </summary>
        public static BoardState ParseFromSingleLine(string singleLine)
        {
            if (string.IsNullOrEmpty(singleLine))
                throw new ArgumentException("Level text cannot be null or empty.");

            var lines = singleLine.Split(';');
            if (lines.Length != DefaultSize)
                throw new ArgumentException(
                    $"Expected {DefaultSize} segments separated by ';', got {lines.Length}.");

            // Предварительная проверка длины каждой строки
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Length != DefaultSize)
                    throw new ArgumentException(
                        $"Segment {i} has {lines[i].Length} chars, expected {DefaultSize}.");
            }

            var joined = string.Join("\n", lines);
            return Parse(joined);
        }
    }
}
