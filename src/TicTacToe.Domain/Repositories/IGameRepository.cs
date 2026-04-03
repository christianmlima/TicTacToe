using TicTacToe.Domain.Aggregates.GameAggregate;

namespace TicTacToe.Domain.Repositories;

public interface IGameRepository
{
    Task<Game?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Game>> GetActiveGamesAsync(CancellationToken ct = default);
    Task AddAsync(Game game, CancellationToken ct = default);
    Task SaveAsync(Game game, CancellationToken ct = default);

    /// <summary>Retorna todas as partidas finalizadas com moves carregados (para dashboard/ranking).</summary>
    Task<IReadOnlyList<Game>> GetFinishedGamesAsync(CancellationToken ct = default);

    /// <summary>Retorna partidas finalizadas paginadas sem moves (para histórico).</summary>
    Task<IReadOnlyList<Game>> GetFinishedGamesPagedAsync(int skip, int take, CancellationToken ct = default);

    Task<int> CountFinishedGamesAsync(CancellationToken ct = default);
}