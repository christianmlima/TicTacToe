using MediatR;
using TicTacToe.Application.DTOs;
using TicTacToe.Domain.Aggregates.GameAggregate;
using TicTacToe.Domain.Aggregates.PlayerAggregate;
using TicTacToe.Domain.Repositories;

namespace TicTacToe.Application.Games.Commands.CreateGame;

public class CreateGameHandler(IGameRepository gameRepo, IPlayerRepository playerRepo)
    : IRequestHandler<CreateGameCommand, GameDto>
{
    public async Task<GameDto> Handle(CreateGameCommand command, CancellationToken cancellationToken)
    {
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

        var game = Game.Create(player.Id);
        await gameRepo.AddAsync(game, cancellationToken);

        return GameDto.From(game);
    }
}
