using MediatR;
using TicTacToe.Application.Stats.Queries.GetDashboard;
using TicTacToe.Application.Stats.Queries.GetHistory;
using TicTacToe.Application.Stats.Queries.GetRanking;

namespace TicTacToe.API.Endpoints;

public static class StatsEndpoints
{
    public static WebApplication MapStatsEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/stats").WithTags("Stats");

        group.MapGet("/dashboard", GetDashboard);
        group.MapGet("/history",   GetHistory);
        group.MapGet("/ranking",   GetRanking);

        return app;
    }

    static async Task<IResult> GetDashboard(IMediator mediator, CancellationToken ct)
    {
        var dto = await mediator.Send(new GetDashboardQuery(), ct);
        return Results.Ok(dto);
    }

    static async Task<IResult> GetHistory(
        IMediator mediator,
        CancellationToken ct,
        int page = 1,
        int pageSize = 20)
    {
        var result = await mediator.Send(new GetHistoryQuery(page, pageSize), ct);
        return Results.Ok(result);
    }

    static async Task<IResult> GetRanking(IMediator mediator, CancellationToken ct)
    {
        var ranking = await mediator.Send(new GetRankingQuery(), ct);
        return Results.Ok(ranking);
    }
}
