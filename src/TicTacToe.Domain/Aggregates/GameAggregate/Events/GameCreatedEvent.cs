using TicTacToe.Domain.Common;

namespace TicTacToe.Domain.Aggregates.GameAggregate.Events;

public sealed record GameCreatedEvent(
    Guid GameId,
    Guid Player1Id) : DomainEvent;

public sealed record PlayerJoinedEvent(
    Guid GameId,
    Guid Player2Id) : DomainEvent;

public sealed record MoveMadeEvent(
    Guid GameId,
    Guid PlayerId,
    int Position,
    int MoveNumber,
    Cell Symbol,
    Board BoardAfterMove) : DomainEvent;

public sealed record GameFinishedEvent(
    Guid GameId,
    Guid? WinnerId,    // null = empate
    bool IsDraw,
    int[]? WinningCombo) : DomainEvent;