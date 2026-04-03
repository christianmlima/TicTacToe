using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TicTacToe.Domain.Aggregates.GameAggregate;
using TicTacToe.Domain.Aggregates.PlayerAggregate;

namespace TicTacToe.Infrastructure.Persistence.Configurations;

public class GameConfiguration : IEntityTypeConfiguration<Game>
{
    public void Configure(EntityTypeBuilder<Game> builder)
    {
        builder.ToTable("games");

        builder.HasKey(g => g.Id);
        builder.Property(g => g.Id).HasColumnName("id");

        builder.Property(g => g.Player1Id).HasColumnName("player1_id").IsRequired();
        builder.Property(g => g.Player2Id).HasColumnName("player2_id");
        builder.Property(g => g.WinnerId).HasColumnName("winner_id");
        builder.Property(g => g.IsDraw).HasColumnName("is_draw").HasDefaultValue(false);

        builder.Property(g => g.Status)
            .HasColumnName("status")
            .HasConversion<string>();

        var boardComparer = new ValueComparer<Board>(
            (a, b) => a!.ToString() == b!.ToString(),
            v => v.ToString().GetHashCode(),
            v => Board.FromString(v.ToString()));

        builder.Property(g => g.Board)
            .HasColumnName("board_state")
            .HasMaxLength(9)
            .HasConversion(b => b.ToString(), s => Board.FromString(s))
            .Metadata.SetValueComparer(boardComparer);

        var cellComparer = new ValueComparer<Cell>(
            (a, b) => a!.ToSymbol() == b!.ToSymbol(),
            v => v.ToSymbol().GetHashCode(),
            v => Cell.FromSymbol(v.ToSymbol()));

        builder.Property(g => g.CurrentTurnSymbol)
            .HasColumnName("current_turn")
            .HasMaxLength(1)
            .HasConversion(c => c.ToSymbol(), s => Cell.FromSymbol(s))
            .Metadata.SetValueComparer(cellComparer);

        var comboComparer = new ValueComparer<int[]?>(
            (a, b) => (a == null && b == null) || (a != null && b != null && a.SequenceEqual(b)),
            v => v == null ? 0 : v.Aggregate(0, HashCode.Combine),
            v => v == null ? null : v.ToArray());

        builder.Property(g => g.WinningCombo)
            .HasColumnName("winning_combo")
            .HasConversion(
                v => v == null ? null : string.Join(",", v),
                s => s == null ? null : s.Split(',', StringSplitOptions.None).Select(int.Parse).ToArray())
            .Metadata.SetValueComparer(comboComparer);

        builder.Property(g => g.CreatedAt).HasColumnName("created_at");
        builder.Property(g => g.FinishedAt).HasColumnName("finished_at");

        builder.HasOne<Player>().WithMany().HasForeignKey(g => g.Player1Id).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Player>().WithMany().HasForeignKey(g => g.Player2Id).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Player>().WithMany().HasForeignKey(g => g.WinnerId).OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(g => g.Moves)
            .WithOne()
            .HasForeignKey(m => m.GameId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(g => g.Moves).HasField("_moves");
    }
}
