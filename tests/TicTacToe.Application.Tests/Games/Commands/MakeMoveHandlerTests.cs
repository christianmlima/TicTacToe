using NSubstitute;
using TicTacToe.Application.Games.Commands.MakeMove;
using TicTacToe.Application.Ports;
using TicTacToe.Domain.Aggregates.GameAggregate;
using TicTacToe.Domain.Aggregates.PlayerAggregate;
using TicTacToe.Domain.Exceptions;
using TicTacToe.Domain.Repositories;

namespace TicTacToe.Application.Tests.Games.Commands;

public class MakeMoveHandlerTests
{
    private readonly IGameRepository _gameRepo = Substitute.For<IGameRepository>();
    private readonly IGameHubNotifier _notifier = Substitute.For<IGameHubNotifier>();
    private readonly MakeMoveHandler _handler;

    public MakeMoveHandlerTests()
    {
        _handler = new MakeMoveHandler(_gameRepo, _notifier);
    }

    [Fact]
    public async Task Handle_ShouldMakeMove_AndReturnUpdatedGameDto()
    {
        // Arrange
        var (game, player1Id, _) = CreateInProgressGame();
        _gameRepo.GetByIdAsync(game.Id).Returns(game);

        // Act
        var result = await _handler.Handle(new MakeMoveCommand(game.Id, player1Id, 4), CancellationToken.None);

        // Assert
        Assert.Equal("X", result.BoardState[4].ToString());
    }

    [Fact]
    public async Task Handle_WhenGameNotFound_ShouldThrow_GameNotFoundException()
    {
        // Arrange
        _gameRepo.GetByIdAsync(Arg.Any<Guid>()).Returns((Game?)null);

        // Act & Assert
        await Assert.ThrowsAsync<GameNotFoundException>(() =>
            _handler.Handle(new MakeMoveCommand(Guid.NewGuid(), Guid.NewGuid(), 0), CancellationToken.None));
    }

    [Fact]
    public async Task Handle_ShouldSaveGame_AfterMove()
    {
        // Arrange
        var (game, player1Id, _) = CreateInProgressGame();
        _gameRepo.GetByIdAsync(game.Id).Returns(game);

        // Act
        await _handler.Handle(new MakeMoveCommand(game.Id, player1Id, 0), CancellationToken.None);

        // Assert
        await _gameRepo.Received(1).SaveAsync(game);
    }

    [Fact]
    public async Task Handle_ShouldNotify_MoveMade()
    {
        // Arrange
        var (game, player1Id, _) = CreateInProgressGame();
        _gameRepo.GetByIdAsync(game.Id).Returns(game);

        // Act
        await _handler.Handle(new MakeMoveCommand(game.Id, player1Id, 4), CancellationToken.None);

        // Assert
        await _notifier.Received(1).NotifyMoveMadeAsync(
            game.Id,
            Arg.Any<DTOs.GameDto>(),
            Arg.Any<DTOs.GameMoveDto>());
    }

    [Fact]
    public async Task Handle_WhenWinningMove_ShouldNotify_GameFinished()
    {
        // Arrange — X vence na linha 0
        var (game, player1Id, player2Id) = CreateInProgressGame();
        game.MakeMove(0, player1Id);
        game.MakeMove(3, player2Id);
        game.MakeMove(1, player1Id);
        game.MakeMove(4, player2Id);
        game.ClearDomainEvents();

        _gameRepo.GetByIdAsync(game.Id).Returns(game);

        // Act — jogada vencedora
        await _handler.Handle(new MakeMoveCommand(game.Id, player1Id, 2), CancellationToken.None);

        // Assert
        await _notifier.Received(1).NotifyGameFinishedAsync(
            game.Id,
            Arg.Is<DTOs.GameDto>(d => d.Status == "Finished"));
    }

    [Fact]
    public async Task Handle_ShouldClearDomainEvents_AfterDispatching()
    {
        // Arrange
        var (game, player1Id, _) = CreateInProgressGame();
        _gameRepo.GetByIdAsync(game.Id).Returns(game);

        // Act
        await _handler.Handle(new MakeMoveCommand(game.Id, player1Id, 0), CancellationToken.None);

        // Assert
        Assert.Empty(game.DomainEvents);
    }

    // ── Helper ─────────────────────────────────────────────────────────────────

    private static (Game game, Guid player1Id, Guid player2Id) CreateInProgressGame()
    {
        var player1Id = Player.Create("Alice").Id;
        var player2Id = Player.Create("Bob").Id;
        var game = Game.Create(player1Id);
        game.Join(player2Id);
        game.ClearDomainEvents();
        return (game, player1Id, player2Id);
    }
}
