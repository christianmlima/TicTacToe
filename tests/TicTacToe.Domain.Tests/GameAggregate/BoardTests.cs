using TicTacToe.Domain.Aggregates.GameAggregate;
using TicTacToe.Domain.Exceptions;

namespace TicTacToe.Domain.Tests.GameAggregate;

public class BoardTests
{
    [Fact]
    public void Empty_ShouldCreateBoard_WithAllCellsEmpty()
    {
        // Arrange & Act
        var board = Board.Empty();

        // Assert
        Assert.Equal(9, board.Cells.Count);
        Assert.All(board.Cells, c => Assert.True(c.IsEmpty));
    }

    [Fact]
    public void WithMove_ShouldReturnNewBoard_WithCellSet()
    {
        // Arrange
        var board = Board.Empty();

        // Act
        var result = board.WithMove(4, Cell.X);

        // Assert
        Assert.Equal(Cell.X, result.Cells[4]);
    }

    [Fact]
    public void WithMove_ShouldBeImmutable_OriginalBoardUnchanged()
    {
        // Arrange
        var original = Board.Empty();

        // Act
        _ = original.WithMove(0, Cell.X);

        // Assert
        Assert.True(original.Cells[0].IsEmpty);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(9)]
    public void WithMove_WhenOutOfBounds_ShouldThrow_InvalidMoveException(int position)
    {
        // Arrange
        var board = Board.Empty();

        // Act & Assert
        Assert.Throws<InvalidMoveException>(() => board.WithMove(position, Cell.X));
    }

    [Fact]
    public void WithMove_WhenCellOccupied_ShouldThrow_InvalidMoveException()
    {
        // Arrange
        var board = Board.Empty().WithMove(4, Cell.X);

        // Act & Assert
        Assert.Throws<InvalidMoveException>(() => board.WithMove(4, Cell.O));
    }

    [Theory]
    [InlineData(0, 1, 2)] // linha 0
    [InlineData(3, 4, 5)] // linha 1
    [InlineData(6, 7, 8)] // linha 2
    [InlineData(0, 3, 6)] // coluna 0
    [InlineData(1, 4, 7)] // coluna 1
    [InlineData(2, 5, 8)] // coluna 2
    [InlineData(0, 4, 8)] // diagonal principal
    [InlineData(2, 4, 6)] // diagonal secundária
    public void HasWinner_WhenWinningCombo_ShouldReturnTrue(int a, int b, int c)
    {
        // Arrange
        var board = Board.Empty()
            .WithMove(a, Cell.X)
            .WithMove(b, Cell.X)
            .WithMove(c, Cell.X);

        // Act & Assert
        Assert.True(board.HasWinner(Cell.X));
    }

    [Fact]
    public void HasWinner_WhenNoWinningCombo_ShouldReturnFalse()
    {
        // Arrange
        var board = Board.Empty().WithMove(0, Cell.X).WithMove(4, Cell.X);

        // Act & Assert
        Assert.False(board.HasWinner(Cell.X));
    }

    [Fact]
    public void IsFull_WhenAllCellsFilled_ShouldReturnTrue()
    {
        // Arrange
        var board = Board.FromString("XOXOXOXOX");

        // Act & Assert
        Assert.True(board.IsFull());
    }

    [Fact]
    public void IsFull_WhenBoardHasEmptyCell_ShouldReturnFalse()
    {
        // Arrange
        var board = Board.FromString("XO_OXOX__");

        // Act & Assert
        Assert.False(board.IsFull());
    }

    [Fact]
    public void ToString_ShouldReturnNineCharString_WithCorrectSymbols()
    {
        // Arrange
        var board = Board.Empty().WithMove(0, Cell.X).WithMove(8, Cell.O);

        // Act & Assert
        Assert.Equal("X_______O", board.ToString());
    }

    [Fact]
    public void FromString_WhenInvalidLength_ShouldThrow_DomainException()
    {
        Assert.Throws<DomainException>(() => Board.FromString("XO"));
    }
}
