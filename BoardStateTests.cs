using UnityEngine.TestTools;
using NUnit.Framework;
using System.Collections;
using Gridlock.Core;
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

        var state = Data.LevelParser.Parse(level);

        Assert.That(state.Blocks.Count, Is.EqualTo(2));
        Assert.That(state.MainBlockIndex, Is.EqualTo(0));
        Assert.That(state.Blocks[0].isMain, Is.True);
        Assert.That(state.Blocks[0].orientation, Is.EqualTo(Orientation.Horizontal));
        Assert.That(state.Blocks[0].length, Is.EqualTo(2));
    }

    [Test]
    public void Parse_MainBlockAtRightEdge_IsEscaped()
    {
        string level = "MM....\nMM....\n......\n......\n......\n......";

        var state = Data.LevelParser.Parse(level);
        Assert.That(state.IsMainBlockEscaped(), Is.True);
    }

    [Test]
    public void Parse_MainBlockNotAtEdge_IsNotEscaped()
    {
        string level = "....MM\n....MM\n......\n......\n......\n......";

        var state = Data.LevelParser.Parse(level);
        Assert.That(state.IsMainBlockEscaped(), Is.False);
    }

    [Test]
    public void FreePath_CorrectlyCountsFreeCells()
    {
        string level = "MM....\nMM....\n......\n......\n......\n......";

        var state = Data.LevelParser.Parse(level);
        var mainBlock = state.Blocks[0];

        Assert.That(state.FreePath(mainBlock, 1), Is.EqualTo(4));
        Assert.That(state.FreePath(mainBlock, -1), Is.EqualTo(0));
    }

    [Test]
    public void FreePath_ObstructedByAnotherBlock_ReturnsCorrectCount()
    {
        string level = "MMAB..\nMMAB..\n......\n......\n......\n......";

        var state = Data.LevelParser.Parse(level);
        var mainBlock = state.Blocks[0];

        Assert.That(state.FreePath(mainBlock, 1), Is.EqualTo(0));
    }

    [Test]
    public void ApplyMove_UpdatesBlockPosition()
    {
        string level = "MM....\nMM....\n......\n......\n......\n......";

        var state = Data.LevelParser.Parse(level);
        var mainBlock = state.Blocks[0];
        Assert.That(mainBlock.x, Is.EqualTo(0));

        state.ApplyMove(0, 1, 2);

        Assert.That(state.Blocks[0].x, Is.EqualTo(2));
    }

    [Test]
    public void Clone_DeepCopiesState()
    {
        string level = "MM....\nMM....\n......\n......\n......\n......";

        var state = Data.LevelParser.Parse(level);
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

        var state = Data.LevelParser.Parse(level);
        Assert.That(state.IsValid(), Is.True);
    }

    [Test]
    public void ToString_ReturnsReadableBoard()
    {
        string level = "MM....\nMM....\n......\n......\n......\n......";

        var state = Data.LevelParser.Parse(level);
        var output = state.ToString();

        Assert.That(output, Does.Contain("M"));
        Assert.That(output, Does.Not.Contain("AA"));
    }
}

[TestFixture]
public class MoveValidatorTests
{
    [Test]
    public void CanMove_ReturnsMaxSteps()
    {
        string level = "MM....\nMM....\n......\n......\n......\n......";

        var state = Data.LevelParser.Parse(level);

        var result = MoveValidator.CanMove(state, 0, 1);
        Assert.That(result.success, Is.True);
        Assert.That(result.maxSteps, Is.EqualTo(4));
    }

    [Test]
    public void CanMove_ReturnsFail_WhenBlocked()
    {
        string level = "MMAB..\nMMAB..\n......\n......\n......\n......";

        var state = Data.LevelParser.Parse(level);

        var result = MoveValidator.CanMove(state, 0, 1);
        Assert.That(result.success, Is.False);
        Assert.That(result.maxSteps, Is.EqualTo(0));
    }

    [Test]
    public void CanMove_ReturnsFail_InvalidBlockIndex()
    {
        string level = "MM....\nMM....\n......\n......\n......\n......";

        var state = Data.LevelParser.Parse(level);

        Assert.That(MoveValidator.CanMove(state, -1, 1).success, Is.False);
        Assert.That(MoveValidator.CanMove(state, 99, 1).success, Is.False);
    }

    [Test]
    public void CanMove_ReturnsFail_InvalidDirection()
    {
        string level = "MM....\nMM....\n......\n......\n......\n......";

        var state = Data.LevelParser.Parse(level);

        Assert.That(MoveValidator.CanMove(state, 0, 2).success, Is.False);
        Assert.That(MoveValidator.CanMove(state, 0, 0).success, Is.False);
    }

    [Test]
    public void ExecuteMove_ThrowsOnInvalidMove()
    {
        string level = "MM....\nMM....\n......\n......\n......\n......";

        var state = Data.LevelParser.Parse(level);

        Assert.Throws<System.ArgumentException>(() =>
            MoveValidator.ExecuteMove(state, 0, 1, 99));
    }

    [Test]
    public void ExecuteMove_SucceedsAndUpdatesState()
    {
        string level = "MM....\nMM....\n......\n......\n......\n......";

        var state = Data.LevelParser.Parse(level);

        MoveValidator.ExecuteMove(state, 0, 1, 2);
        Assert.That(state.Blocks[0].x, Is.EqualTo(2));
    }

    [Test]
    public void GetAllMoves_ReturnsAllPossibleMoves()
    {
        string level = "MM....\nMM....\n......\n......\n......\n......";

        var state = Data.LevelParser.Parse(level);

        var moves = MoveValidator.GetAllMoves(state);

        Assert.That(moves.Length, Is.EqualTo(4));
        Assert.That(MoveValidator.HasAnyMove(state), Is.True);
    }

    [Test]
    public void HasAnyMove_ReturnsTrue_ForValidBoard()
    {
        string level = "MMAB..\nMMAB..\nCCDD..\nCCDD..\n......\n......";

        var state = Data.LevelParser.Parse(level);

        var moves = MoveValidator.GetAllMoves(state);
        int movableCount = moves.Count(m => m.success);

        Assert.That(movableCount, Is.GreaterThan(0));
    }
}

[TestFixture]
public class LevelParserTests
{
    [Test]
    public void Parse_VerticalBlock_DetectsOrientation()
    {
        string level = "AA....\nAA....\n......\n......\n......\n......";

        var state = Data.LevelParser.Parse(level);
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

        var state = Data.LevelParser.Parse(level);

        Assert.That(state.Blocks[0].orientation, Is.EqualTo(Orientation.Vertical));
        Assert.That(state.Blocks[1].orientation, Is.EqualTo(Orientation.Vertical));
    }

    [Test]
    public void Parse_ThrowsOnMissingMainBlock()
    {
        string level = "AA....\nAA....\n......\n......\n......\n......";

        Assert.Throws<System.ArgumentException>(() => Data.LevelParser.Parse(level));
    }

    [Test]
    public void Parse_ThrowsOnMultipleMainBlocks()
    {
        string level = "MM....\nMM....\nMM....\n......\n......\n......";

        Assert.Throws<System.ArgumentException>(() => Data.LevelParser.Parse(level));
    }

    [Test]
    public void Parse_ThrowsOnTooManyLines()
    {
        string level = "......\n......\n......\n......\n......\n......\n......";

        Assert.Throws<System.ArgumentException>(() => Data.LevelParser.Parse(level));
    }

    [Test]
    public void Parse_ComplexLevel_ParsesCorrectly()
    {
        string level = "MM....\nMM....\nAB....\nAB....\nC.....\nC.....";

        var state = Data.LevelParser.Parse(level);

        Assert.That(state.Blocks.Count, Is.EqualTo(4));
        Assert.That(state.MainBlockIndex, Is.EqualTo(0));
        Assert.That(state.IsValid(), Is.True);
    }
}
