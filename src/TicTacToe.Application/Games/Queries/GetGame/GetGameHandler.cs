using MediatR;
using TicTacToe.Application.DTOs;
using TicTacToe.Domain.Repositories;

namespace TicTacToe.Application.Games.Queries.GetGame;

public class GetGameHandler(IGameRepository gameRepo)
    : IRequestHandler<GetGameQuery, GameDto?>
{
    public async Task<GameDto?> Handle(GetGameQuery query, CancellationToken cancellationToken)
    {
        var game = await gameRepo.GetByIdAsync(query.GameId, cancellationToken);
        return game is null ? null : GameDto.From(game);
    }
}
