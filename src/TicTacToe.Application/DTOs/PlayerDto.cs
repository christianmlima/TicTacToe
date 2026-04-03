using TicTacToe.Domain.Aggregates.PlayerAggregate;

namespace TicTacToe.Application.DTOs;

public record PlayerDto(Guid Id, string Name, DateTime CreatedAt)
{
    public static PlayerDto From(Player player) => new(player.Id, player.Name, player.CreatedAt);
}
