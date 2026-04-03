namespace TicTacToe.Application.DTOs;

public record PlayerStatsDto(
    Guid PlayerId,
    string PlayerName,
    int TotalGames,
    int Wins,
    int Draws,
    int Losses);
