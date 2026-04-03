using MediatR;
using TicTacToe.Application.DTOs;
using TicTacToe.Domain.Repositories;

namespace TicTacToe.API.Endpoints;

public static class PlayerEndpoints
{
    public static WebApplication MapPlayerEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/players").WithTags("Players");

        group.MapGet("", GetPlayers);

        return app;
    }

    static async Task<IResult> GetPlayers(IPlayerRepository playerRepo, CancellationToken ct)
    {
        var players = await playerRepo.GetAllAsync(ct);
        return Results.Ok(players.Select(PlayerDto.From).ToList());
    }
}
