using NSubstitute;
using TicTacToe.Application.Games.Commands.JoinGame;
using TicTacToe.Application.Ports;
using TicTacToe.Domain.Aggregates.GameAggregate;
using TicTacToe.Domain.Aggregates.PlayerAggregate;
using TicTacToe.Domain.Exceptions;
using TicTacToe.Domain.Repositories;

namespace TicTacToe.Application.Tests.Games.Commands;

public class JoinGameHandlerTests
{
    private readonly IGameRepository _gameRepo = Substitute.For<IGameRepository>();
    private readonly IPlayerRepository _playerRepo = Substitute.For<IPlayerRepository>();
    private readonly IGameHubNotifier _notifier = Substitute.For<IGameHubNotifier>();
    private readonly JoinGameHandler _handler;

    public JoinGameHandlerTests()
    {
        _handler = new JoinGameHandler(_gameRepo, _playerRepo, _notifier);
    }

    [Fact]
    public async Task Handle_ShouldJoinGame_AndReturnGameDto_WithStatusInProgress()
    {
        // Arrange
        var player1 = Player.Create("Alice");
        var player2 = Player.Create("Bob");
        var game = Game.Create(player1.Id);

        _gameRepo.GetByIdAsync(game.Id).Returns(game);
        _playerRepo.GetByNameAsync("Bob").Returns(player2);

        var command = new JoinGameCommand(game.Id, "Bob");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.Equal("InProgress", result.Status);
        Assert.Equal(player2.Id, result.Player2Id);
    }

    [Fact]
    public async Task Handle_WhenGameNotFound_ShouldThrow_GameNotFoundException()
    {
        // Arrange
        _gameRepo.GetByIdAsync(Arg.Any<Guid>()).Returns((Game?)null);
        var command = new JoinGameCommand(Guid.NewGuid(), "Bob");

        // Act & Assert
        await Assert.ThrowsAsync<GameNotFoundException>(() => _handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_ShouldSaveGame_AfterJoining()
    {
        // Arrange
        var player1 = Player.Create("Alice");
        var player2 = Player.Create("Bob");
        var game = Game.Create(player1.Id);

        _gameRepo.GetByIdAsync(game.Id).Returns(game);
        _playerRepo.GetByNameAsync("Bob").Returns(player2);

        // Act
        await _handler.Handle(new JoinGameCommand(game.Id, "Bob"), CancellationToken.None);

        // Assert
        await _gameRepo.Received(1).SaveAsync(game);
    }

    [Fact]
    public async Task Handle_ShouldNotify_PlayerJoined()
    {
        // Arrange
        var player1 = Player.Create("Alice");
        var player2 = Player.Create("Bob");
        var game = Game.Create(player1.Id);

        _gameRepo.GetByIdAsync(game.Id).Returns(game);
        _playerRepo.GetByNameAsync("Bob").Returns(player2);

        // Act
        await _handler.Handle(new JoinGameCommand(game.Id, "Bob"), CancellationToken.None);

        // Assert
        await _notifier.Received(1).NotifyPlayerJoinedAsync(
            game.Id,
            Arg.Is<DTOs.GameDto>(d => d.Status == "InProgress"));
    }
}
