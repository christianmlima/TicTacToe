using MediatR;
using TicTacToe.Application.DTOs;
using TicTacToe.Domain.Exceptions;
using TicTacToe.Domain.Repositories;

namespace TicTacToe.Application.Games.Queries.GetGameMoves;

public class GetGameMovesHandler(IGameRepository gameRepo)
    : IRequestHandler<GetGameMovesQuery, IReadOnlyList<GameMoveDto>>
{
    public async Task<IReadOnlyList<GameMoveDto>> Handle(GetGameMovesQuery query, CancellationToken cancellationToken)
    {
        var game = await gameRepo.GetByIdAsync(query.GameId, cancellationToken)
            ?? throw new GameNotFoundException(query.GameId);

        return game.Moves.Select(GameMoveDto.From).ToList();
    }
}
