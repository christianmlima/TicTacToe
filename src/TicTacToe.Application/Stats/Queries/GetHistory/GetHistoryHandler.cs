using MediatR;
using TicTacToe.Application.Common;
using TicTacToe.Application.DTOs;
using TicTacToe.Domain.Repositories;

namespace TicTacToe.Application.Stats.Queries.GetHistory;

public class GetHistoryHandler(IGameRepository gameRepo, IPlayerRepository playerRepo)
    : IRequestHandler<GetHistoryQuery, PagedResult<GameHistoryDto>>
{
    public async Task<PagedResult<GameHistoryDto>> Handle(GetHistoryQuery query, CancellationToken cancellationToken)
    {
        var skip = (query.Page - 1) * query.PageSize;
        var games = await gameRepo.GetFinishedGamesPagedAsync(skip, query.PageSize, cancellationToken);
        var total = await gameRepo.CountFinishedGamesAsync(cancellationToken);

        var players = await playerRepo.GetAllAsync(cancellationToken);
        var playerMap = players.ToDictionary(p => p.Id, p => p.Name);

        var items = games.Select(g => new GameHistoryDto(
            g.Id,
            playerMap.GetValueOrDefault(g.Player1Id, "Unknown"),
            g.Player2Id.HasValue ? playerMap.GetValueOrDefault(g.Player2Id.Value, "Unknown") : null,
            g.WinnerId.HasValue ? playerMap.GetValueOrDefault(g.WinnerId.Value, "Unknown") : null,
            g.IsDraw,
            g.Status.ToString(),
            g.CreatedAt,
            g.FinishedAt)).ToList();

        return new PagedResult<GameHistoryDto>(items, total);
    }
}
