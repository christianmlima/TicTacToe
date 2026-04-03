using MediatR;
using TicTacToe.Application.DTOs;
using TicTacToe.Domain.Repositories;

namespace TicTacToe.Application.Stats.Queries.GetDashboard;

public class GetDashboardHandler(IGameRepository gameRepo, IPlayerRepository playerRepo)
    : IRequestHandler<GetDashboardQuery, DashboardDto>
{
    public async Task<DashboardDto> Handle(GetDashboardQuery query, CancellationToken cancellationToken)
    {
        var games = await gameRepo.GetFinishedGamesAsync(cancellationToken);
        var players = await playerRepo.GetAllAsync(cancellationToken);

        var playerStats = players.Select(p =>
        {
            var participated = games.Where(g => g.Player1Id == p.Id || g.Player2Id == p.Id).ToList();
            var wins = participated.Count(g => g.WinnerId == p.Id);
            var draws = participated.Count(g => g.IsDraw);
            var losses = participated.Count - wins - draws;
            return new PlayerStatsDto(p.Id, p.Name, participated.Count, wins, draws, losses);
        })
        .Where(s => s.TotalGames > 0)
        .OrderByDescending(s => s.Wins)
        .ToList();

        var strategyGroups = games
            .Where(g => g.Moves.Count > 0)
            .GroupBy(g => GetStrategy(g.Moves.MinBy(m => m.MoveNumber)!.Position))
            .Select(grp =>
            {
                var total = grp.Count();
                var wins = grp.Count(g =>
                    g.WinnerId.HasValue &&
                    g.Moves.MinBy(m => m.MoveNumber)!.PlayerId == g.WinnerId.Value);
                return new StrategyStatsDto(
                    grp.Key,
                    total,
                    wins,
                    total == 0 ? 0 : Math.Round((double)wins / total * 100, 1));
            })
            .OrderByDescending(s => s.WinRate)
            .ToList();

        return new DashboardDto(playerStats, strategyGroups, games.Count, players.Count);
    }

    private static string GetStrategy(int position) => position switch
    {
        4                => "Center",
        0 or 2 or 6 or 8 => "Corner",
        _                => "Edge"
    };
}
