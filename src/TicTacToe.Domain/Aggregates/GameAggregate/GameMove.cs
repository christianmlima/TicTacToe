using TicTacToe.Domain.Common;

namespace TicTacToe.Domain.Aggregates.GameAggregate;

public class GameMove : Entity
{
    public Guid GameId { get; private set; }
    public Guid PlayerId { get; private set; }
    public int Position { get; private set; }
    public int MoveNumber { get; private set; }
    public Cell Symbol { get; private set; }
    public Board BoardSnapshot { get; private set; }
    public DateTime PlayedAt { get; private set; }

    private GameMove(
        Guid id,
        Guid gameId,
        Guid playerId,
        int position,
        int moveNumber,
        Cell symbol,
        Board boardSnapshot,
        DateTime playedAt) : base(id)
    {
        GameId        = gameId;
        PlayerId      = playerId;
        Position      = position;
        MoveNumber    = moveNumber;
        Symbol        = symbol;
        BoardSnapshot = boardSnapshot;
        PlayedAt      = playedAt;
    }

    public static GameMove Create(
        Guid gameId,
        Guid playerId,
        int position,
        int moveNumber,
        Cell symbol,
        Board boardSnapshot) =>
        new(
            Guid.NewGuid(),
            gameId,
            playerId,
            position,
            moveNumber,
            symbol,
            boardSnapshot,
            DateTime.UtcNow
        );

    // Construtor para reconstituição via EF Core
    private GameMove() : base(Guid.Empty) { }
}