using MediatR;
using TicTacToe.Application.DTOs;

namespace TicTacToe.Application.Games.Commands.JoinGame;

public record JoinGameCommand(Guid GameId, string PlayerName) : IRequest<GameDto>;
