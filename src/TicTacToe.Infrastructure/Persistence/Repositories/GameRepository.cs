using Microsoft.EntityFrameworkCore;
using TicTacToe.Domain.Aggregates.GameAggregate;
using TicTacToe.Domain.Repositories;
using TicTacToe.Infrastructure.Persistence;

namespace TicTacToe.Infrastructure.Persistence.Repositories;

public class GameRepository(AppDbContext context) : IGameRepository
{
    public async Task<Game?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await context.Games
            .Include(g => g.Moves)
            .FirstOrDefaultAsync(g => g.Id == id, ct);

    public async Task<IReadOnlyList<Game>> GetActiveGamesAsync(CancellationToken ct = default)
        => await context.Games
            .Where(g => g.Status != GameStatus.Finished)
            .OrderByDescending(g => g.CreatedAt)
            .ToListAsync(ct);

    public async Task AddAsync(Game game, CancellationToken ct = default)
    {
        await context.Games.AddAsync(game, ct);
        await context.SaveChangesAsync(ct);
    }

    public async Task SaveAsync(Game game, CancellationToken ct = default)
    {
        // context.Entry() dispara AutoDetectChanges, que varre _moves e marca o novo
        // move como Unchanged (Guid não-zero → EF assume que já existe no DB).
        // Desabilitamos durante a varredura para preservar o estado Detached correto.
        context.ChangeTracker.AutoDetectChangesEnabled = false;
        try
        {
            foreach (var move in game.Moves)
            {
                if (context.Entry(move).State == EntityState.Detached)
                    context.Entry(move).State = EntityState.Added;
            }
        }
        finally
        {
            context.ChangeTracker.AutoDetectChangesEnabled = true;
        }

        await context.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<Game>> GetFinishedGamesAsync(CancellationToken ct = default)
        => await context.Games
            .Include(g => g.Moves)
            .Where(g => g.Status == GameStatus.Finished)
            .OrderByDescending(g => g.FinishedAt)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Game>> GetFinishedGamesPagedAsync(int skip, int take, CancellationToken ct = default)
        => await context.Games
            .Where(g => g.Status == GameStatus.Finished)
            .OrderByDescending(g => g.FinishedAt)
            .Skip(skip)
            .Take(take)
            .ToListAsync(ct);

    public async Task<int> CountFinishedGamesAsync(CancellationToken ct = default)
        => await context.Games.CountAsync(g => g.Status == GameStatus.Finished, ct);
}
