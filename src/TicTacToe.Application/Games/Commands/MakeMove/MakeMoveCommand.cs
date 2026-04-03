using MediatR;
using TicTacToe.Application.DTOs;

namespace TicTacToe.Application.Games.Commands.MakeMove;

public record MakeMoveCommand(Guid GameId, Guid PlayerId, int Position) : IRequest<GameDto>;
