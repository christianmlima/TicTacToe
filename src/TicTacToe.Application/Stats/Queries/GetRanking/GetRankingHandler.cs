using MediatR;
using TicTacToe.Application.DTOs;
using TicTacToe.Domain.Repositories;

namespace TicTacToe.Application.Stats.Queries.GetRanking;

public class GetRankingHandler(IGameRepository gameRepo, IPlayerRepository playerRepo)
    : IRequestHandler<GetRankingQuery, IReadOnlyList<PlayerStatsDto>>
{
    public async Task<IReadOnlyList<PlayerStatsDto>> Handle(GetRankingQuery query, CancellationToken cancellationToken)
    {
        var games = await gameRepo.GetFinishedGamesAsync(cancellationToken);
        var players = await playerRepo.GetAllAsync(cancellationToken);

        return players.Select(p =>
        {
            var participated = games.Where(g => g.Player1Id == p.Id || g.Player2Id == p.Id).ToList();
            var wins = participated.Count(g => g.WinnerId == p.Id);
            var draws = participated.Count(g => g.IsDraw);
            var losses = participated.Count - wins - draws;
            return new PlayerStatsDto(p.Id, p.Name, participated.Count, wins, draws, losses);
        })
        .OrderByDescending(s => s.Wins)
        .ThenByDescending(s => s.Draws)
        .ToList();
    }
}
