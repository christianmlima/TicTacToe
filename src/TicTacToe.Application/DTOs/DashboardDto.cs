namespace TicTacToe.Application.DTOs;

public record DashboardDto(
    IReadOnlyList<PlayerStatsDto> PlayerStats,
    IReadOnlyList<StrategyStatsDto> StrategyStats,
    int TotalGames,
    int TotalPlayers);
