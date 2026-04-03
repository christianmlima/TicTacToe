using MediatR;
using TicTacToe.Application.Common;
using TicTacToe.Application.DTOs;

namespace TicTacToe.Application.Stats.Queries.GetHistory;

public record GetHistoryQuery(int Page = 1, int PageSize = 20) : IRequest<PagedResult<GameHistoryDto>>;
