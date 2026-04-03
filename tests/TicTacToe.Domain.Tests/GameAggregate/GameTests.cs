using TicTacToe.Domain.Aggregates.GameAggregate;
using TicTacToe.Domain.Aggregates.GameAggregate.Events;
using TicTacToe.Domain.Exceptions;

namespace TicTacToe.Domain.Tests.GameAggregate;

public class GameTests
{
    private static readonly Guid Player1Id = Guid.NewGuid();
    private static readonly Guid Player2Id = Guid.NewGuid();

    // ── Create ─────────────────────────────────────────────────────────────────

    [Fact]
    public void Create_ShouldReturnGame_WithStatusWaitingForPlayer()
    {
        // Arrange & Act
        var game = Game.Create(Player1Id);

        // Assert
        Assert.Equal(GameStatus.WaitingForPlayer, game.Status);
        Assert.Equal(Player1Id, game.Player1Id);
        Assert.Null(game.Player2Id);
    }

    [Fact]
    public void Create_ShouldEmit_GameCreatedEvent()
    {
        // Arrange & Act
        var game = Game.Create(Player1Id);

        // Assert
        var evt = Assert.Single(game.DomainEvents.OfType<GameCreatedEvent>());
        Assert.Equal(game.Id, evt.GameId);
        Assert.Equal(Player1Id, evt.Player1Id);
    }

    [Fact]
    public void Create_ShouldHaveEmptyBoard_AndXTurn()
    {
        // Arrange & Act
        var game = Game.Create(Player1Id);

        // Assert
        Assert.Equal("_________", game.Board.ToString());
        Assert.Equal(Cell.X, game.CurrentTurnSymbol);
    }

    // ── Join ───────────────────────────────────────────────────────────────────

    [Fact]
    public void Join_ShouldSetPlayer2_AndTransitionTo_InProgress()
    {
        // Arrange
        var game = Game.Create(Player1Id);

        // Act
        game.Join(Player2Id);

        // Assert
        Assert.Equal(GameStatus.InProgress, game.Status);
        Assert.Equal(Player2Id, game.Player2Id);
    }

    [Fact]
    public void Join_ShouldEmit_PlayerJoinedEvent()
    {
        // Arrange
        var game = Game.Create(Player1Id);

        // Act
        game.Join(Player2Id);

        // Assert
        var evt = Assert.Single(game.DomainEvents.OfType<PlayerJoinedEvent>());
        Assert.Equal(Player2Id, evt.Player2Id);
    }

    [Fact]
    public void Join_WhenSameAsPlayer1_ShouldThrow_InvalidMoveException()
    {
        // Arrange
        var game = Game.Create(Player1Id);

        // Act & Assert
        Assert.Throws<InvalidMoveException>(() => game.Join(Player1Id));
    }

    [Fact]
    public void Join_WhenGameAlreadyHasPlayer2_ShouldThrow_GameAlreadyHasPlayerException()
    {
        // Arrange
        var game = Game.Create(Player1Id);
        game.Join(Player2Id);

        // Act & Assert
        Assert.Throws<GameAlreadyHasPlayerException>(() => game.Join(Guid.NewGuid()));
    }

    // ── MakeMove ───────────────────────────────────────────────────────────────

    [Fact]
    public void MakeMove_ShouldPlaceSymbol_OnCorrectPosition()
    {
        // Arrange
        var game = CreateInProgressGame();

        // Act
        game.MakeMove(4, Player1Id);

        // Assert
        Assert.Equal("X", game.Board.Cells[4].ToSymbol());
    }

    [Fact]
    public void MakeMove_ShouldSwitchTurn_AfterMove()
    {
        // Arrange
        var game = CreateInProgressGame();

        // Act
        game.MakeMove(0, Player1Id);

        // Assert
        Assert.Equal(Cell.O, game.CurrentTurnSymbol);
    }

    [Fact]
    public void MakeMove_ShouldAddToMoves_Collection()
    {
        // Arrange
        var game = CreateInProgressGame();

        // Act
        game.MakeMove(4, Player1Id);

        // Assert
        Assert.Single(game.Moves);
        Assert.Equal(4, game.Moves[0].Position);
        Assert.Equal(1, game.Moves[0].MoveNumber);
    }

    [Fact]
    public void MakeMove_WhenNotPlayerTurn_ShouldThrow_NotYourTurnException()
    {
        // Arrange
        var game = CreateInProgressGame(); // X's turn

        // Act & Assert — Player2 tenta jogar na vez de Player1
        Assert.Throws<NotYourTurnException>(() => game.MakeMove(0, Player2Id));
    }

    [Fact]
    public void MakeMove_WhenGameNotInProgress_ShouldThrow_GameNotInProgressException()
    {
        // Arrange — jogo ainda aguardando player 2
        var game = Game.Create(Player1Id);

        // Act & Assert
        Assert.Throws<GameNotInProgressException>(() => game.MakeMove(0, Player1Id));
    }

    [Fact]
    public void MakeMove_WhenWinningMove_ShouldFinishGame_WithWinner()
    {
        // Arrange — X vence na linha 0
        var game = CreateInProgressGame();
        game.MakeMove(0, Player1Id); // X
        game.MakeMove(3, Player2Id); // O
        game.MakeMove(1, Player1Id); // X
        game.MakeMove(4, Player2Id); // O

        // Act
        game.MakeMove(2, Player1Id); // X vence

        // Assert
        Assert.Equal(GameStatus.Finished, game.Status);
        Assert.Equal(Player1Id, game.WinnerId);
        Assert.False(game.IsDraw);
        Assert.NotNull(game.WinningCombo);
        Assert.NotNull(game.FinishedAt);
    }

    [Fact]
    public void MakeMove_WhenWinningMove_ShouldEmit_GameFinishedEvent()
    {
        // Arrange
        var game = CreateInProgressGame();
        game.MakeMove(0, Player1Id);
        game.MakeMove(3, Player2Id);
        game.MakeMove(1, Player1Id);
        game.MakeMove(4, Player2Id);

        // Act
        game.MakeMove(2, Player1Id);

        // Assert
        var evt = Assert.Single(game.DomainEvents.OfType<GameFinishedEvent>());
        Assert.Equal(Player1Id, evt.WinnerId);
        Assert.False(evt.IsDraw);
    }

    [Fact]
    public void MakeMove_WhenBoardFull_ShouldFinishGame_AsDraw()
    {
        // Arrange — sequência que resulta em empate
        // X O X
        // X X O
        // O X O  → sem vencedor
        var game = CreateInProgressGame();
        game.MakeMove(0, Player1Id); // X
        game.MakeMove(1, Player2Id); // O
        game.MakeMove(2, Player1Id); // X
        game.MakeMove(5, Player2Id); // O
        game.MakeMove(3, Player1Id); // X
        game.MakeMove(6, Player2Id); // O
        game.MakeMove(4, Player1Id); // X
        game.MakeMove(8, Player2Id); // O

        // Act
        game.MakeMove(7, Player1Id); // X — completa o tabuleiro

        // Assert
        Assert.Equal(GameStatus.Finished, game.Status);
        Assert.True(game.IsDraw);
        Assert.Null(game.WinnerId);
    }

    [Fact]
    public void MakeMove_ShouldEmit_MoveMadeEvent()
    {
        // Arrange
        var game = CreateInProgressGame();

        // Act
        game.MakeMove(4, Player1Id);

        // Assert
        var evt = Assert.Single(game.DomainEvents.OfType<MoveMadeEvent>());
        Assert.Equal(4, evt.Position);
        Assert.Equal(Cell.X, evt.Symbol);
    }

    // ── ClearDomainEvents ─────────────────────────────────────────────────────

    [Fact]
    public void ClearDomainEvents_ShouldRemoveAllEvents()
    {
        // Arrange
        var game = Game.Create(Player1Id);

        // Act
        game.ClearDomainEvents();

        // Assert
        Assert.Empty(game.DomainEvents);
    }

    // ── Helper ─────────────────────────────────────────────────────────────────

    private static Game CreateInProgressGame()
    {
        var game = Game.Create(Player1Id);
        game.Join(Player2Id);
        game.ClearDomainEvents();
        return game;
    }
}
