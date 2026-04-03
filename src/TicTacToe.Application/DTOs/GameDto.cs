using TicTacToe.Domain.Aggregates.GameAggregate;

namespace TicTacToe.Application.DTOs;

public record GameDto(
    Guid Id,
    Guid Player1Id,
    Guid? Player2Id,
    Guid? WinnerId,
    bool IsDraw,
    string Status,
    string BoardState,
    string CurrentTurnSymbol,
    int[]? WinningCombo,
    DateTime CreatedAt,
    DateTime? FinishedAt)
{
    public static GameDto From(Game game) => new(
        game.Id,
        game.Player1Id,
        game.Player2Id,
        game.WinnerId,
        game.IsDraw,
        game.Status.ToString(),
        game.Board.ToString(),
        game.CurrentTurnSymbol.ToSymbol(),
        game.WinningCombo,
        game.CreatedAt,
        game.FinishedAt);
}
