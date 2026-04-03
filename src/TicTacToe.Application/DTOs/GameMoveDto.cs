using TicTacToe.Domain.Aggregates.GameAggregate;

namespace TicTacToe.Application.DTOs;

public record GameMoveDto(
    Guid Id,
    Guid GameId,
    Guid PlayerId,
    int Position,
    int MoveNumber,
    string Symbol,
    string BoardSnapshot,
    DateTime PlayedAt)
{
    public static GameMoveDto From(GameMove move) => new(
        move.Id,
        move.GameId,
        move.PlayerId,
        move.Position,
        move.MoveNumber,
        move.Symbol.ToSymbol(),
        move.BoardSnapshot.ToString(),
        move.PlayedAt);
}
