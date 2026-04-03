using MediatR;
using TicTacToe.Application.DTOs;

namespace TicTacToe.Application.Games.Commands.CreateGame;

public record CreateGameCommand(string PlayerName) : IRequest<GameDto>;
