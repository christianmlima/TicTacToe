using Microsoft.EntityFrameworkCore;
using TicTacToe.Domain.Aggregates.PlayerAggregate;
using TicTacToe.Domain.Repositories;
using TicTacToe.Infrastructure.Persistence;

namespace TicTacToe.Infrastructure.Persistence.Repositories;

public class PlayerRepository(AppDbContext context) : IPlayerRepository
{
    public async Task<Player?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await context.Players.FindAsync([id], ct);

    public async Task<Player?> GetByNameAsync(string name, CancellationToken ct = default)
        => await context.Players.FirstOrDefaultAsync(p => p.Name == name, ct);

    public async Task<IReadOnlyList<Player>> GetAllAsync(CancellationToken ct = default)
        => await context.Players.OrderBy(p => p.Name).ToListAsync(ct);

    public async Task AddAsync(Player player, CancellationToken ct = default)
    {
        await context.Players.AddAsync(player, ct);
        await context.SaveChangesAsync(ct);
    }
}
