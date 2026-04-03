using Microsoft.AspNetCore.SignalR;
using TicTacToe.Application.DTOs;
using TicTacToe.Application.Ports;

namespace TicTacToe.Infrastructure.Realtime;

public class GameHubNotifier(IHubContext<GameHub> hubContext) : IGameHubNotifier
{
    public async Task NotifyPlayerJoinedAsync(Guid gameId, GameDto game, CancellationToken ct = default)
        => await hubContext.Clients.Group(gameId.ToString()).SendAsync("PlayerJoined", game, ct);

    public async Task NotifyMoveMadeAsync(Guid gameId, GameDto game, GameMoveDto move, CancellationToken ct = default)
        => await hubContext.Clients.Group(gameId.ToString()).SendAsync("MoveMade", new { game, move }, ct);

    public async Task NotifyGameFinishedAsync(Guid gameId, GameDto game, CancellationToken ct = default)
        => await hubContext.Clients.Group(gameId.ToString()).SendAsync("GameFinished", game, ct);
}
