using TicTacToe.Domain.Aggregates.PlayerAggregate;

namespace TicTacToe.Domain.Repositories;

public interface IPlayerRepository
{
    Task<Player?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Player?> GetByNameAsync(string name, CancellationToken ct = default);
    Task<IReadOnlyList<Player>> GetAllAsync(CancellationToken ct = default);
    Task AddAsync(Player player, CancellationToken ct = default);
}