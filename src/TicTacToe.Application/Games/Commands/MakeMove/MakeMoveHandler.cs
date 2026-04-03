using MediatR;
using TicTacToe.Application.DTOs;
using TicTacToe.Application.Ports;
using TicTacToe.Domain.Aggregates.GameAggregate.Events;
using TicTacToe.Domain.Exceptions;
using TicTacToe.Domain.Repositories;

namespace TicTacToe.Application.Games.Commands.MakeMove;

public class MakeMoveHandler(IGameRepository gameRepo, IGameHubNotifier notifier)
    : IRequestHandler<MakeMoveCommand, GameDto>
{
    public async Task<GameDto> Handle(MakeMoveCommand command, CancellationToken cancellationToken)
    {
        var game = await gameRepo.GetByIdAsync(command.GameId, cancellationToken)
            ?? throw new GameNotFoundException(command.GameId);

        game.MakeMove(command.Position, command.PlayerId);
        await gameRepo.SaveAsync(game, cancellationToken);

        var dto = GameDto.From(game);
        var lastMove = GameMoveDto.From(game.Moves[^1]);

        foreach (var evt in game.DomainEvents)
        {
            switch (evt)
            {
                case MoveMadeEvent:
                    await notifier.NotifyMoveMadeAsync(game.Id, dto, lastMove, cancellationToken);
                    break;
                case GameFinishedEvent:
                    await notifier.NotifyGameFinishedAsync(game.Id, dto, cancellationToken);
                    break;
            }
        }

        game.ClearDomainEvents();
        return dto;
    }
}
