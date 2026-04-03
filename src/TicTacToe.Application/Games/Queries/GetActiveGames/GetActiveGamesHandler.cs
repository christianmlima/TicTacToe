using MediatR;
using TicTacToe.Application.DTOs;
using TicTacToe.Domain.Repositories;

namespace TicTacToe.Application.Games.Queries.GetActiveGames;

public class GetActiveGamesHandler(IGameRepository gameRepo)
    : IRequestHandler<GetActiveGamesQuery, IReadOnlyList<GameDto>>
{
    public async Task<IReadOnlyList<GameDto>> Handle(GetActiveGamesQuery query, CancellationToken cancellationToken)
    {
        var games = await gameRepo.GetActiveGamesAsync(cancellationToken);
        return games.Select(GameDto.From).ToList();
    }
}
