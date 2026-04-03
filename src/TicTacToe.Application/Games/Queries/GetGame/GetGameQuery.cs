using MediatR;
using TicTacToe.Application.DTOs;

namespace TicTacToe.Application.Games.Queries.GetGame;

public record GetGameQuery(Guid GameId) : IRequest<GameDto?>;
