using TicTacToe.Application.DTOs;

namespace TicTacToe.Application.Ports;

public interface IGameHubNotifier
{
    Task NotifyPlayerJoinedAsync(Guid gameId, GameDto game, CancellationToken ct = default);
    Task NotifyMoveMadeAsync(Guid gameId, GameDto game, GameMoveDto move, CancellationToken ct = default);
    Task NotifyGameFinishedAsync(Guid gameId, GameDto game, CancellationToken ct = default);
}
