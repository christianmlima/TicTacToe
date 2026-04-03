using MediatR;
using TicTacToe.Application.DTOs;

namespace TicTacToe.Application.Games.Queries.GetActiveGames;

public record GetActiveGamesQuery() : IRequest<IReadOnlyList<GameDto>>;
