using MediatR;
using TicTacToe.Application.DTOs;
using TicTacToe.Application.Ports;
using TicTacToe.Domain.Aggregates.GameAggregate.Events;
using TicTacToe.Domain.Aggregates.PlayerAggregate;
using TicTacToe.Domain.Exceptions;
using TicTacToe.Domain.Repositories;

namespace TicTacToe.Application.Games.Commands.JoinGame;

public class JoinGameHandler(
    IGameRepository gameRepo,
    IPlayerRepository playerRepo,
    IGameHubNotifier notifier)
    : IRequestHandler<JoinGameCommand, GameDto>
{
    public async Task<GameDto> Handle(JoinGameCommand command, CancellationToken cancellationToken)
    {
        var game = await gameRepo.GetByIdAsync(command.GameId, cancellationToken)
            ?? throw new GameNotFoundException(command.GameId);

        var existing = await playerRepo.GetByNameAsync(command.PlayerName, cancellationToken);
        Player player;

        if (existing is null)
        {
            player = Player.Create(command.PlayerName);
            await playerRepo.AddAsync(player, cancellationToken);
        }
        else
        {
            player = existing;
        }

        game.Join(player.Id);
        await gameRepo.SaveAsync(game, cancellationToken);

        var dto = GameDto.From(game);

        foreach (var evt in game.DomainEvents)
        {
            if (evt is PlayerJoinedEvent)
                await notifier.NotifyPlayerJoinedAsync(game.Id, dto, cancellationToken);
        }

        game.ClearDomainEvents();
        return dto;
    }
}
