using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TicTacToe.Domain.Aggregates.GameAggregate;
using TicTacToe.Domain.Aggregates.PlayerAggregate;

namespace TicTacToe.Infrastructure.Persistence.Configurations;

public class GameMoveConfiguration : IEntityTypeConfiguration<GameMove>
{
    public void Configure(EntityTypeBuilder<GameMove> builder)
    {
        builder.ToTable("game_moves");

        builder.HasKey(m => m.Id);
        builder.Property(m => m.Id).HasColumnName("id");
        builder.Property(m => m.GameId).HasColumnName("game_id");
        builder.Property(m => m.PlayerId).HasColumnName("player_id");
        builder.Property(m => m.Position).HasColumnName("position");
        builder.Property(m => m.MoveNumber).HasColumnName("move_number");

        var cellComparer = new ValueComparer<Cell>(
            (a, b) => a!.ToSymbol() == b!.ToSymbol(),
            v => v.ToSymbol().GetHashCode(),
            v => Cell.FromSymbol(v.ToSymbol()));

        builder.Property(m => m.Symbol)
            .HasColumnName("symbol")
            .HasMaxLength(1)
            .HasConversion(c => c.ToSymbol(), s => Cell.FromSymbol(s))
            .Metadata.SetValueComparer(cellComparer);

        var boardComparer = new ValueComparer<Board>(
            (a, b) => a!.ToString() == b!.ToString(),
            v => v.ToString().GetHashCode(),
            v => Board.FromString(v.ToString()));

        builder.Property(m => m.BoardSnapshot)
            .HasColumnName("board_snapshot")
            .HasMaxLength(9)
            .HasConversion(b => b.ToString(), s => Board.FromString(s))
            .Metadata.SetValueComparer(boardComparer);

        builder.Property(m => m.PlayedAt).HasColumnName("played_at");

        builder.HasIndex(m => new { m.GameId, m.Position }).IsUnique();

        builder.HasOne<Player>().WithMany().HasForeignKey(m => m.PlayerId).OnDelete(DeleteBehavior.Restrict);
    }
}
