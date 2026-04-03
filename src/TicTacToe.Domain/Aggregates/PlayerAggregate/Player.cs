using TicTacToe.Domain.Common;
using TicTacToe.Domain.Exceptions;

namespace TicTacToe.Domain.Aggregates.PlayerAggregate;

public class Player : AggregateRoot
{
    public string Name { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }

    private Player(Guid id, string name, DateTime createdAt) : base(id)
    {
        Name      = name;
        CreatedAt = createdAt;
    }

    public static Player Create(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Player name cannot be empty.");

        if (name.Trim().Length > 100)
            throw new DomainException("Player name cannot exceed 100 characters.");

        return new Player(Guid.NewGuid(), name.Trim(), DateTime.UtcNow);
    }

    // Construtor para EF Core
    private Player() : base(Guid.Empty) { }
}