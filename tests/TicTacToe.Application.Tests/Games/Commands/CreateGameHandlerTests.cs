using NSubstitute;
using TicTacToe.Application.Games.Commands.CreateGame;
using TicTacToe.Domain.Aggregates.PlayerAggregate;
using TicTacToe.Domain.Repositories;

namespace TicTacToe.Application.Tests.Games.Commands;

public class CreateGameHandlerTests
{
    private readonly IGameRepository _gameRepo = Substitute.For<IGameRepository>();
    private readonly IPlayerRepository _playerRepo = Substitute.For<IPlayerRepository>();
    private readonly CreateGameHandler _handler;

    public CreateGameHandlerTests()
    {
        _handler = new CreateGameHandler(_gameRepo, _playerRepo);
    }

    [Fact]
    public async Task Handle_WhenPlayerNotExists_ShouldCreateAndSavePlayer()
    {
        // Arrange
        _playerRepo.GetByNameAsync("Alice").Returns((Player?)null);
        var command = new CreateGameCommand("Alice");

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        await _playerRepo.Received(1).AddAsync(Arg.Is<Player>(p => p.Name == "Alice"));
    }

    [Fact]
    public async Task Handle_WhenPlayerExists_ShouldNotCreateNewPlayer()
    {
        // Arrange
        var existing = Player.Create("Alice");
        _playerRepo.GetByNameAsync("Alice").Returns(existing);
        var command = new CreateGameCommand("Alice");

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        await _playerRepo.DidNotReceive().AddAsync(Arg.Any<Player>());
    }

    [Fact]
    public async Task Handle_ShouldCreateGame_AndSave()
    {
        // Arrange
        var player = Player.Create("Alice");
        _playerRepo.GetByNameAsync("Alice").Returns(player);
        var command = new CreateGameCommand("Alice");

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        await _gameRepo.Received(1).AddAsync(Arg.Any<Domain.Aggregates.GameAggregate.Game>());
    }

    [Fact]
    public async Task Handle_ShouldReturnGameDto_WithStatusWaitingForPlayer()
    {
        // Arrange
        var player = Player.Create("Alice");
        _playerRepo.GetByNameAsync("Alice").Returns(player);
        var command = new CreateGameCommand("Alice");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.Equal("WaitingForPlayer", result.Status);
        Assert.Equal(player.Id, result.Player1Id);
        Assert.Null(result.Player2Id);
    }
}
