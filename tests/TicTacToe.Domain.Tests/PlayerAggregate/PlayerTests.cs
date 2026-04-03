using TicTacToe.Domain.Aggregates.PlayerAggregate;
using TicTacToe.Domain.Exceptions;

namespace TicTacToe.Domain.Tests.PlayerAggregate;

public class PlayerTests
{
    [Fact]
    public void Create_ShouldReturnPlayer_WithTrimmedName()
    {
        // Arrange & Act
        var player = Player.Create("  Alice  ");

        // Assert
        Assert.Equal("Alice", player.Name);
        Assert.NotEqual(Guid.Empty, player.Id);
    }

    [Fact]
    public void Create_ShouldSetCreatedAt_ToUtcNow()
    {
        // Arrange
        var before = DateTime.UtcNow;

        // Act
        var player = Player.Create("Alice");

        // Assert
        Assert.True(player.CreatedAt >= before);
        Assert.True(player.CreatedAt <= DateTime.UtcNow);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WhenEmptyOrWhitespaceName_ShouldThrow_DomainException(string name)
    {
        // Arrange & Act & Assert
        Assert.Throws<DomainException>(() => Player.Create(name));
    }

    [Fact]
    public void Create_WhenNameExceeds100Chars_ShouldThrow_DomainException()
    {
        // Arrange
        var longName = new string('A', 101);

        // Act & Assert
        Assert.Throws<DomainException>(() => Player.Create(longName));
    }

    [Fact]
    public void Create_WhenNameExactly100Chars_ShouldSucceed()
    {
        // Arrange
        var name = new string('A', 100);

        // Act
        var player = Player.Create(name);

        // Assert
        Assert.Equal(name, player.Name);
    }
}
