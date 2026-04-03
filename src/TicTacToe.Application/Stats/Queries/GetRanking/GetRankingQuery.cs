using MediatR;
using TicTacToe.Application.DTOs;

namespace TicTacToe.Application.Stats.Queries.GetRanking;

public record GetRankingQuery() : IRequest<IReadOnlyList<PlayerStatsDto>>;
