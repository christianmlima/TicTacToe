namespace TicTacToe.Application.DTOs;

public record GameHistoryDto(
    Guid Id,
    string Player1Name,
    string? Player2Name,
    string? WinnerName,
    bool IsDraw,
    string Status,
    DateTime CreatedAt,
    DateTime? FinishedAt);
