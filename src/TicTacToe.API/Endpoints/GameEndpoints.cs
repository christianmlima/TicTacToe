using MediatR;
using TicTacToe.Application.Games.Commands.CreateGame;
using TicTacToe.Application.Games.Commands.JoinGame;
using TicTacToe.Application.Games.Commands.MakeMove;
using TicTacToe.Application.Games.Queries.GetActiveGames;
using TicTacToe.Application.Games.Queries.GetGame;
using TicTacToe.Application.Games.Queries.GetGameMoves;

namespace TicTacToe.API.Endpoints;

public static class GameEndpoints
{
    public static WebApplication MapGameEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/games").WithTags("Games");

        group.MapPost("",              CreateGame);
        group.MapGet("/active",        GetActiveGames);
        group.MapGet("/{id:guid}",     GetGame);
        group.MapPost("/{id:guid}/join",  JoinGame);
        group.MapPost("/{id:guid}/move",  MakeMove);
        group.MapGet("/{id:guid}/moves",  GetGameMoves);

        return app;
    }

    static async Task<IResult> CreateGame(
        CreateGameRequest req, IMediator mediator, CancellationToken ct)
    {
        var dto = await mediator.Send(new CreateGameCommand(req.PlayerName), ct);
        return Results.Created($"/api/games/{dto.Id}", dto);
    }

    static async Task<IResult> GetActiveGames(IMediator mediator, CancellationToken ct)
    {
        var games = await mediator.Send(new GetActiveGamesQuery(), ct);
        return Results.Ok(games);
    }

    static async Task<IResult> GetGame(Guid id, IMediator mediator, CancellationToken ct)
    {
        var game = await mediator.Send(new GetGameQuery(id), ct);
        return game is null ? Results.NotFound() : Results.Ok(game);
    }

    static async Task<IResult> JoinGame(
        Guid id, JoinGameRequest req, IMediator mediator, CancellationToken ct)
    {
        var dto = await mediator.Send(new JoinGameCommand(id, req.PlayerName), ct);
        return Results.Ok(dto);
    }

    static async Task<IResult> MakeMove(
        Guid id, MakeMoveRequest req, IMediator mediator, CancellationToken ct)
    {
        var dto = await mediator.Send(new MakeMoveCommand(id, req.PlayerId, req.Position), ct);
        return Results.Ok(dto);
    }

    static async Task<IResult> GetGameMoves(Guid id, IMediator mediator, CancellationToken ct)
    {
        var moves = await mediator.Send(new GetGameMovesQuery(id), ct);
        return Results.Ok(moves);
    }
}

record CreateGameRequest(string PlayerName);
record JoinGameRequest(string PlayerName);
record MakeMoveRequest(Guid PlayerId, int Position);
