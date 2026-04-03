using MediatR;
using TicTacToe.Application.DTOs;

namespace TicTacToe.Application.Games.Queries.GetGameMoves;

public record GetGameMovesQuery(Guid GameId) : IRequest<IReadOnlyList<GameMoveDto>>;
