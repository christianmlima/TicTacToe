namespace TicTacToe.Application.DTOs;

public record StrategyStatsDto(
    string Strategy,
    int TotalGames,
    int Wins,
    double WinRate);
