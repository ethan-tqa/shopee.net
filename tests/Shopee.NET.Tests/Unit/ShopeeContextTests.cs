using Shopee.NET;
using Xunit;

namespace Shopee.NET.Tests.Unit;

public class ShopeeContextTests
{
    [Fact]
    public void SetCredentials_ValidParams_StoresValues()
    {
        // Arrange
        var context = new ShopeeContext();

        // Act
        context.SetCredentials(12345, "test-token");

        // Assert
        Assert.Equal(12345, context.ShopId);
        Assert.Equal("test-token", context.AccessToken);
        Assert.True(context.IsAuthenticated);
    }

    [Fact]
    public void Clear_ResetsAllValues()
    {
        // Arrange
        var context = new ShopeeContext();
        context.SetCredentials(12345, "test-token");

        // Act
        context.Clear();

        // Assert
        Assert.Equal(0, context.ShopId);
        Assert.Null(context.AccessToken);
        Assert.False(context.IsAuthenticated);
    }

    [Fact]
    public void SetCredentials_ThrowsOnZeroShopId()
    {
        // Arrange
        var context = new ShopeeContext();

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => context.SetCredentials(0, "test-token"));
    }

    [Fact]
    public void SetCredentials_ThrowsOnNegativeShopId()
    {
        // Arrange
        var context = new ShopeeContext();

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => context.SetCredentials(-1, "test-token"));
    }

    [Fact]
    public void SetCredentials_ThrowsOnNullToken()
    {
        // Arrange
        var context = new ShopeeContext();

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => context.SetCredentials(12345, null!));
    }

    [Fact]
    public void SetCredentials_ThrowsOnEmptyToken()
    {
        // Arrange
        var context = new ShopeeContext();

        // Act & Assert
        Assert.Throws<ArgumentException>(() => context.SetCredentials(12345, ""));
    }

    [Fact]
    public void SetCredentials_ThrowsOnWhitespaceToken()
    {
        // Arrange
        var context = new ShopeeContext();

        // Act & Assert
        Assert.Throws<ArgumentException>(() => context.SetCredentials(12345, "   "));
    }

    [Fact]
    public void IsAuthenticated_ReturnsFalseWhenNotSet()
    {
        // Arrange
        var context = new ShopeeContext();

        // Assert
        Assert.False(context.IsAuthenticated);
    }
}
