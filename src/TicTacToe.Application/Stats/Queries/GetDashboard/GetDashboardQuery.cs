using MediatR;
using TicTacToe.Application.DTOs;

namespace TicTacToe.Application.Stats.Queries.GetDashboard;

public record GetDashboardQuery() : IRequest<DashboardDto>;
