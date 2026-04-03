using MediatR;
using Microsoft.Extensions.DependencyInjection;
using TicTacToe.Application.Games.Commands.CreateGame;

namespace TicTacToe.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssemblyContaining<CreateGameHandler>());

        return services;
    }
}
