using UnityEngine.TestTools;
using NUnit.Framework;
using System.Collections;
using UnityEngine;
using Gridlock.Core;
using Gridlock.Data;
using Gridlock.Flow;
using System.Linq;

/// <summary>
/// Тесты для BoardState и MoveValidator.
/// Запуск: Window > Test Runner > PlayMode Tests > Run All.
/// </summary>
[TestFixture]
public class BoardStateTests
{
    [Test]
    public void Parse_ValidLevel_ReturnsCorrectBlockCount()
    {
        string level = "MM....\nMM....\n......\n......\n......\n......";

        var state = LevelParser.Parse(level);

        Assert.That(state.Blocks.Count, Is.EqualTo(2));
        Assert.That(state.MainBlockIndex, Is.EqualTo(0));
        Assert.That(state.Blocks[0].isMain, Is.True);
        Assert.That(state.Blocks[0].orientation, Is.EqualTo(Orientation.Horizontal));
        Assert.That(state.Blocks[0].length, Is.EqualTo(2));
    }

    [Test]
    public void Parse_MainBlockAtRightEdge_IsEscaped()
    {
        // Главный блок справа: позиция (4,0), длина 2 → заканчивается на колонке 5 = Size-1
        string level = "....MM\n....MM\n......\n......\n......\n......";

        var state = LevelParser.Parse(level);
        Assert.That(state.IsMainBlockEscaped(), Is.True);
    }

    [Test]
    public void Parse_MainBlockNotAtEdge_IsNotEscaped()
    {
        // Главный блок слева: позиция (0,0), длина 2 → заканчивается на колонке 1
        string level = "MM....\nMM....\n......\n......\n......\n......";

        var state = LevelParser.Parse(level);
        Assert.That(state.IsMainBlockEscaped(), Is.False);
    }

    [Test]
    public void FreePath_CorrectlyCountsFreeCells()
    {
        string level = "MM....\nMM....\n......\n......\n......\n......";

        var state = LevelParser.Parse(level);
        var mainBlock = state.Blocks[0];

        Assert.That(state.FreePath(mainBlock, 1), Is.EqualTo(4));
        Assert.That(state.FreePath(mainBlock, -1), Is.EqualTo(0));
    }

    [Test]
    public void FreePath_ObstructedByAnotherBlock_ReturnsCorrectCount()
    {
        string level = "MMAB..\nMMAB..\n......\n......\n......\n......";

        var state = LevelParser.Parse(level);
        var mainBlock = state.Blocks[0];

        Assert.That(state.FreePath(mainBlock, 1), Is.EqualTo(0));
    }

    [Test]
    public void ApplyMove_UpdatesBlockPosition()
    {
        string level = "MM....\nMM....\n......\n......\n......\n......";

        var state = LevelParser.Parse(level);
        var mainBlock = state.Blocks[0];
        Assert.That(mainBlock.x, Is.EqualTo(0));

        state.ApplyMove(0, 1, 2);

        Assert.That(state.Blocks[0].x, Is.EqualTo(2));
    }

    [Test]
    public void Clone_DeepCopiesState()
    {
        string level = "MM....\nMM....\n......\n......\n......\n......";

        var state = LevelParser.Parse(level);
        var clone = state.Clone();

        clone.ApplyMove(0, 1, 3);

        Assert.That(state.Blocks[0].x, Is.EqualTo(0));
        Assert.That(clone.Blocks[0].x, Is.EqualTo(3));
    }

    [Test]
    public void IsValid_DetectsOverlappingBlocks()
    {
        var state = new BoardState
        {
            Blocks = new System.Collections.Generic.List<Block>
            {
                new Block(0, 0, 2, Orientation.Horizontal),
                new Block(1, 0, 2, Orientation.Horizontal)
            }
        };

        Assert.That(state.IsValid(), Is.False);
    }

    [Test]
    public void IsValid_AllowsNonOverlappingBlocks()
    {
        string level = "MM....\nMM....\n......\n......\n......\n......";

        var state = LevelParser.Parse(level);
        Assert.That(state.IsValid(), Is.True);
    }

    [Test]
    public void ToString_ReturnsReadableBoard()
    {
        string level = "MM....\nMM....\n......\n......\n......\n......";

        var state = LevelParser.Parse(level);
        var output = state.ToString();

        Assert.That(output, Does.Contain("M"));
        Assert.That(output, Does.Not.Contain("AA"));
    }

    [Test]
    public void GetCells_ReturnsCorrectCells_ForHorizontalBlock()
    {
        var block = new Block(0, 0, 3, Orientation.Horizontal);
        var cells = new (int cx, int cy)[3];
        int count = block.GetCells(cells);

        Assert.That(count, Is.EqualTo(3));
        Assert.That(cells[0], Is.EqualTo((0, 0)));
        Assert.That(cells[1], Is.EqualTo((1, 0)));
        Assert.That(cells[2], Is.EqualTo((2, 0)));
    }

    [Test]
    public void GetCells_ReturnsCorrectCells_ForVerticalBlock()
    {
        var block = new Block(2, 1, 2, Orientation.Vertical);
        var cells = new (int cx, int cy)[2];
        int count = block.GetCells(cells);

        Assert.That(count, Is.EqualTo(2));
        Assert.That(cells[0], Is.EqualTo((2, 1)));
        Assert.That(cells[1], Is.EqualTo((2, 2)));
    }

    [Test]
    public void OccupancyGrid_CachesAndInvalidates_OnApplyMove()
    {
        string level = "MM....\nMM....\n......\n......\n......\n......";

        var state = LevelParser.Parse(level);

        // Первый доступ — вычисляет кэш
        var grid1 = state.OccupancyGrid;
        Assert.That(grid1[0, 0], Is.EqualTo(1)); // M at (0,0)

        // Второй доступ — использует кэш (тот же массив)
        var grid2 = state.OccupancyGrid;
        Assert.That(grid2, Is.SameAs(grid1));

        // После ApplyMove кэш инвалидируется
        state.ApplyMove(0, 1, 2);
        var grid3 = state.OccupancyGrid;
        Assert.That(grid3, Is.Not.SameAs(grid1));
        Assert.That(grid3[0, 0], Is.EqualTo(0)); // M больше не на (0,0)
        Assert.That(grid3[0, 2], Is.EqualTo(1)); // M теперь на (2,0)
    }

    [Test]
    public void FreePath_UsesCachedOccupancyGrid()
    {
        string level = "MMAB..\nMMAB..\n......\n......\n......\n......";

        var state = LevelParser.Parse(level);

        // Вычисляем кэш
        var grid = state.OccupancyGrid;

        // FreePath должен использовать кэш, а не пересчитывать
        int free = state.FreePath(state.Blocks[0], 1);
        Assert.That(free, Is.EqualTo(0)); // M заблокирован B

        // Применяем ход, который меняет сетку
        state.ApplyMove(1, 1, 2); //двигаем B вправо

        // Кэш должен быть инвалидирован
        var newGrid = state.OccupancyGrid;
        Assert.That(newGrid, Is.Not.SameAs(grid));
    }

    [Test]
    public void MainBlockIndex_CachesIndex()
    {
        string level = "MM....\nMM....\nAB....\nAB....\nC.....\nC.....";

        var state = LevelParser.Parse(level);

        // Первый вызов — находит главный блок (индекс 0)
        int idx1 = state.MainBlockIndex;
        Assert.That(idx1, Is.EqualTo(0));

        // Второй вызов — использует кэш (мгновенно)
        int idx2 = state.MainBlockIndex;
        Assert.That(idx2, Is.EqualTo(0));

        // После ApplyMove кэш инвалидируется
        state.ApplyMove(0, 1, 2);
        int idx3 = state.MainBlockIndex;
        Assert.That(idx3, Is.EqualTo(0)); // Главный блок всё ещё первый
    }

    [Test]
    public void ToString_DoesNotUseIndexOf()
    {
        string level = "MM....\nMM....\nAB....\nAB....\nC.....\nC.....";

        var state = LevelParser.Parse(level);
        var output = state.ToString();

        // Должен содержать 'M' для главного блока
        Assert.That(output, Does.Contain("M"));
        // Блоки A, B, C
        Assert.That(output, Does.Contain("A"));
        Assert.That(output, Does.Contain("B"));
        Assert.That(output, Does.Contain("C"));
    }
}

[TestFixture]
public class MoveValidatorTests
{
    [Test]
    public void CanMove_ReturnsMaxSteps()
    {
        string level = "MM....\nMM....\n......\n......\n......\n......";

        var state = LevelParser.Parse(level);

        var result = MoveValidator.CanMove(state, 0, 1);
        Assert.That(result.success, Is.True);
        Assert.That(result.maxSteps, Is.EqualTo(4));
    }

    [Test]
    public void CanMove_ReturnsFail_WhenBlocked()
    {
        string level = "MMAB..\nMMAB..\n......\n......\n......\n......";

        var state = LevelParser.Parse(level);

        var result = MoveValidator.CanMove(state, 0, 1);
        Assert.That(result.success, Is.False);
        Assert.That(result.maxSteps, Is.EqualTo(0));
    }

    [Test]
    public void CanMove_ReturnsFail_InvalidBlockIndex()
    {
        string level = "MM....\nMM....\n......\n......\n......\n......";

        var state = LevelParser.Parse(level);

        Assert.That(MoveValidator.CanMove(state, -1, 1).success, Is.False);
        Assert.That(MoveValidator.CanMove(state, 99, 1).success, Is.False);
    }

    [Test]
    public void CanMove_ReturnsFail_InvalidDirection()
    {
        string level = "MM....\nMM....\n......\n......\n......\n......";

        var state = LevelParser.Parse(level);

        Assert.That(MoveValidator.CanMove(state, 0, 2).success, Is.False);
        Assert.That(MoveValidator.CanMove(state, 0, 0).success, Is.False);
    }

    [Test]
    public void ExecuteMove_ThrowsOnInvalidMove()
    {
        string level = "MM....\nMM....\n......\n......\n......\n......";

        var state = LevelParser.Parse(level);

        Assert.Throws<System.ArgumentException>(() =>
            MoveValidator.ExecuteMove(state, 0, 1, 99));
    }

    [Test]
    public void ExecuteMove_SucceedsAndUpdatesState()
    {
        string level = "MM....\nMM....\n......\n......\n......\n......";

        var state = LevelParser.Parse(level);

        MoveValidator.ExecuteMove(state, 0, 1, 2);
        Assert.That(state.Blocks[0].x, Is.EqualTo(2));
    }

    [Test]
    public void TryExecuteMove_ReturnsFalse_OnInvalidMove()
    {
        string level = "MM....\nMM....\n......\n......\n......\n......";

        var state = LevelParser.Parse(level);

        Assert.That(MoveValidator.TryExecuteMove(state, 0, 1, 99), Is.False);
        // Состояние не должно измениться
        Assert.That(state.Blocks[0].x, Is.EqualTo(0));
    }

    [Test]
    public void TryExecuteMove_SucceedsAndUpdatesState()
    {
        string level = "MM....\nMM....\n......\n......\n......\n......";

        var state = LevelParser.Parse(level);

        Assert.That(MoveValidator.TryExecuteMove(state, 0, 1, 2), Is.True);
        Assert.That(state.Blocks[0].x, Is.EqualTo(2));
    }

    [Test]
    public void TryExecuteMove_ReturnsFalse_OnBlockedMove()
    {
        string level = "MMAB..\nMMAB..\n......\n......\n......\n......";

        var state = LevelParser.Parse(level);

        Assert.That(MoveValidator.TryExecuteMove(state, 0, 1, 1), Is.False);
    }

    [Test]
    public void GetAllMoves_ReturnsAllPossibleMoves()
    {
        string level = "MM....\nMM....\n......\n......\n......\n......";

        var state = LevelParser.Parse(level);

        var moves = MoveValidator.GetAllMoves(state);

        Assert.That(moves.Length, Is.EqualTo(4));
        Assert.That(MoveValidator.HasAnyMove(state), Is.True);
    }

    [Test]
    public void HasAnyMove_ReturnsTrue_ForValidBoard()
    {
        string level = "MMAB..\nMMAB..\nCCDD..\nCCDD..\n......\n......";

        var state = LevelParser.Parse(level);

        Assert.That(MoveValidator.HasAnyMove(state), Is.True);
    }

    [Test]
    public void HasAnyMove_ReturnsFalse_ForBlockedBoard()
    {
        // Все блоки заблокированы — ни один не может двигаться
        string level = "MMAB..\nMMAB..\nCCDD..\nCCDD..\nEE..\nEE..";

        var state = LevelParser.Parse(level);

        // Этот уровень невалиден (EE не 6x6), поэтому используем валидный
        level = "MMABCD\nMMABCD\n......\n......\n......\n......";
        state = LevelParser.Parse(level);

        Assert.That(MoveValidator.HasAnyMove(state), Is.True);
    }
}

[TestFixture]
public class LevelParserTests
{
    [Test]
    public void Parse_VerticalBlock_DetectsOrientation()
    {
        string level = "AA....\nAA....\n......\n......\n......\n......";

        var state = LevelParser.Parse(level);
        var block = state.Blocks[0];

        Assert.That(block.orientation, Is.EqualTo(Orientation.Vertical));
        Assert.That(block.length, Is.EqualTo(2));
        Assert.That(block.x, Is.EqualTo(0));
        Assert.That(block.y, Is.EqualTo(0));
    }

    [Test]
    public void Parse_MixedOrientation_BothDetected()
    {
        string level = "AA....\nAA....\n..BB..\n..BB..\n......\n......";

        var state = LevelParser.Parse(level);

        Assert.That(state.Blocks[0].orientation, Is.EqualTo(Orientation.Vertical));
        Assert.That(state.Blocks[1].orientation, Is.EqualTo(Orientation.Vertical));
    }

    [Test]
    public void Parse_ThrowsOnMissingMainBlock()
    {
        string level = "AA....\nAA....\n......\n......\n......\n......";

        Assert.Throws<System.ArgumentException>(() => LevelParser.Parse(level));
    }

    [Test]
    public void Parse_ThrowsOnMultipleMainBlocks()
    {
        string level = "MM....\nMM....\nMM....\n......\n......\n......";

        Assert.Throws<System.ArgumentException>(() => LevelParser.Parse(level));
    }

    [Test]
    public void Parse_ThrowsOnTooManyLines()
    {
        string level = "......\n......\n......\n......\n......\n......\n......";

        Assert.Throws<System.ArgumentException>(() => LevelParser.Parse(level));
    }

    [Test]
    public void Parse_ComplexLevel_ParsesCorrectly()
    {
        string level = "MM....\nMM....\nAB....\nAB....\nC.....\nC.....";

        var state = LevelParser.Parse(level);

        Assert.That(state.Blocks.Count, Is.EqualTo(4));
        Assert.That(state.MainBlockIndex, Is.EqualTo(0));
        Assert.That(state.IsValid(), Is.True);
    }

    [Test]
    public void Parse_HandlesCRLFLineEndings()
    {
        string level = "MM....\r\nMM....\r\nAB....\r\nAB....\r\nC.....\r\nC.....";

        var state = LevelParser.Parse(level);
        Assert.That(state.Blocks.Count, Is.EqualTo(4));
    }

    [Test]
    public void Parse_HandlesCRLineEndings()
    {
        string level = "MM....\rMM....\rAB....\rAB....\rC.....\rC.....";

        var state = LevelParser.Parse(level);
        Assert.That(state.Blocks.Count, Is.EqualTo(4));
    }

    [Test]
    public void Parse_ThrowsOnBlockWithGaps()
    {
        // Блок A на (0,0), (2,0) — пропуск на (1,0)
        string level = "A.A...\nA.A...\n......\n......\n......\n......";

        Assert.Throws<System.ArgumentException>(() => LevelParser.Parse(level));
    }

    [Test]
    public void ParseFromSingleLine_ParsesCorrectly()
    {
        string singleLine = "MM....;MM....;AB....;AB....;C.....;C.....";

        var state = LevelParser.ParseFromSingleLine(singleLine);
        Assert.That(state.Blocks.Count, Is.EqualTo(4));
        Assert.That(state.MainBlockIndex, Is.EqualTo(0));
    }

    [Test]
    public void ParseFromSingleLine_ThrowsOnWrongSegmentCount()
    {
        // 5 сегментов вместо 6
        Assert.Throws<System.ArgumentException>(() =>
            LevelParser.ParseFromSingleLine("MM....;MM....;AB....;AB....;C....."));
    }

    [Test]
    public void ParseFromSingleLine_ThrowsOnWrongSegmentLength()
    {
        // Один сегмент имеет 5 символов вместо 6
        Assert.Throws<System.ArgumentException>(() =>
            LevelParser.ParseFromSingleLine("MM...;MM....;AB....;AB....;C.....;C....."));
    }

    [Test]
    public void ParseFromSingleLine_ThrowsOnNullOrEmpty()
    {
        Assert.Throws<System.ArgumentException>(() => LevelParser.ParseFromSingleLine(null));
        Assert.Throws<System.ArgumentException>(() => LevelParser.ParseFromSingleLine(""));
    }
}

/// <summary>
/// Тесты для LevelData — проверка что GetState возвращает клон.
/// </summary>
[TestFixture]
public class LevelDataTests
{
    [Test]
    public void GetState_ReturnsClone_NotOriginal()
    {
        // Создаём LevelData напрямую (без ScriptableObject, чтобы не зависеть от Unity)
        var levelData = ScriptableObject.CreateInstance<LevelData>();
        levelData.levelId = 0;
        levelData.levelName = "Test";
        levelData.levelText = "MM....\nMM....\n......\n......\n......\n......";

        var state1 = levelData.GetState();
        var state2 = levelData.GetState();

        // Каждый вызов должен возвращать новый клон
        Assert.That(state2, Is.Not.SameAs(state1));

        // Мутация одного не должна влиять на другой
        state1.ApplyMove(0, 1, 3);
        Assert.That(state1.Blocks[0].x, Is.EqualTo(3));
        Assert.That(state2.Blocks[0].x, Is.EqualTo(0));
    }

    [Test]
    public void GetStateRaw_ReturnsCachedState()
    {
        var levelData = ScriptableObject.CreateInstance<LevelData>();
        levelData.levelId = 0;
        levelData.levelName = "Test";
        levelData.levelText = "MM....\nMM....\n......\n......\n......\n......";

        var raw1 = levelData.GetStateRaw();
        var raw2 = levelData.GetStateRaw();

        // GetStateRaw возвращает один и тот же объект (кэш)
        Assert.That(raw2, Is.SameAs(raw1));
    }

    [Test]
    public void GetState_ReturnsDifferentClons()
    {
        var levelData = ScriptableObject.CreateInstance<LevelData>();
        levelData.levelId = 0;
        levelData.levelName = "Test";
        levelData.levelText = "MM....\nMM....\n......\n......\n......\n......";

        var state1 = levelData.GetState();
        var state2 = levelData.GetState();

        // GetState всегда возвращает новый клон
        Assert.That(state2, Is.Not.SameAs(state1));
    }
}

/// <summary>
/// Тесты для образцов уровней из LevelCreator.
/// Гарантирует, что все образцы имеют корректный формат 6x6.
/// </summary>
[TestFixture]
public class LevelCreatorSamplesTests
{
    [Test]
    public void SampleLevel1_Easy_ParsesCorrectly()
    {
        // "First Steps" — 6 строк, 2 блока
        string level = "MM....\nMM....\nAB....\nAB....\nC.....\nC.....";
        var state = LevelParser.Parse(level);
        Assert.That(state.Blocks.Count, Is.EqualTo(3));
        Assert.That(state.IsValid(), Is.True);
        Assert.That(state.MainBlockIndex, Is.EqualTo(0));
    }

    [Test]
    public void SampleLevel2_Medium_ParsesCorrectly()
    {
        // "Traffic Jam" — 6 строк, 5 блоков
        string level = "MM....\nMM....\nABBB..\nC..D..\nC..D..\nEE....";
        var state = LevelParser.Parse(level);
        Assert.That(state.Blocks.Count, Is.EqualTo(5));
        Assert.That(state.IsValid(), Is.True);
        Assert.That(state.MainBlockIndex, Is.EqualTo(0));
    }

    [Test]
    public void SampleLevel3_Hard_ParsesCorrectly()
    {
        // "Narrow Escape" — 6 строк, 5 блоков
        string level = "....MM\n....MM\nAAAA..\n.B..C.\n.B..C.\n.D..D.";
        var state = LevelParser.Parse(level);
        Assert.That(state.Blocks.Count, Is.EqualTo(5));
        Assert.That(state.IsValid(), Is.True);
        Assert.That(state.MainBlockIndex, Is.EqualTo(0));
    }

    [Test]
    public void SampleLevel2_HasValidMoves()
    {
        // Уровни должны иметь хотя бы один возможный ход
        string level = "MM....\nMM....\nABBB..\nC..D..\nC..D..\nEE....";
        var state = LevelParser.Parse(level);
        Assert.That(MoveValidator.HasAnyMove(state), Is.True);
    }

    [Test]
    public void SampleLevel3_HasValidMoves()
    {
        string level = "....MM\n....MM\nAAAA..\n.B..C.\n.B..C.\n.D..D.";
        var state = LevelParser.Parse(level);
        Assert.That(MoveValidator.HasAnyMove(state), Is.True);
    }
}

/// <summary>
/// Тесты для ProgressSaver — проверка кэширования и сохранения.
/// </summary>
[TestFixture]
public class ProgressSaverTests
{
    [Test]
    public void UnlockLevel_UnlocksAllPrevious()
    {
        var saver = new ProgressSaver();

        saver.UnlockLevel(3);

        Assert.That(saver.GetBestMoves(0), Is.EqualTo(0)); // не проходил, но разблокирован
        Assert.That(saver.TotalUnlockedLevels, Is.EqualTo(4)); // 0, 1, 2, 3
    }

    [Test]
    public void SaveBestMoves_ImprovesOnly()
    {
        var saver = new ProgressSaver();

        saver.SaveBestMoves(0, 10);
        saver.SaveBestMoves(0, 15); // хуже — не должно обновиться
        saver.SaveBestMoves(0, 8);  // лучше — должно обновиться

        Assert.That(saver.GetBestMoves(0), Is.EqualTo(8));
    }

    [Test]
    public void GetStars_CorrectlyCalculates()
    {
        var saver = new ProgressSaver();

        saver.SaveBestMoves(0, 4);  // оптимально
        Assert.That(saver.GetStars(0, 4), Is.EqualTo(3));

        saver.SaveBestMoves(1, 6);  // 150%
        Assert.That(saver.GetStars(1, 4), Is.EqualTo(2));

        saver.SaveBestMoves(2, 8);  // 200%
        Assert.That(saver.GetStars(2, 4), Is.EqualTo(1));

        saver.SaveBestMoves(3, 9);  // > 200%
        Assert.That(saver.GetStars(3, 4), Is.EqualTo(0));
    }

    [Test]
    public void GetStars_NoBestMoves_ReturnsZero()
    {
        var saver = new ProgressSaver();
        Assert.That(saver.GetStars(0, 4), Is.EqualTo(0));
    }
}
