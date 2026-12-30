using Helper = Messaging.Http.Helpers.UriHelper;

namespace Messaging.UnitTests.Http.Helpers.UriHelperTests;

public class CombineTests
{
    private static readonly Uri BaseAddress = new("https://host/api/");

    [Fact]
    public void Combine_WithBaseAddressAndRoute_AppendsRouteToBase()
    {
        // Act
        var result = Helper.Combine(BaseAddress, "orders/42");

        // Assert
        Assert.Equal("https://host/api/orders/42", result.AbsoluteUri);
    }

    [Fact]
    public void Combine_WithNullBaseAddress_ThrowsArgumentNullException()
    {
        // Act
        var exception = Record.Exception(() => Helper.Combine(null!, "orders"));

        // Assert
        _ = Assert.IsType<ArgumentNullException>(exception);
    }

    [Fact]
    public void Combine_WithNullRoute_ThrowsArgumentNullException()
    {
        // Act
        var exception = Record.Exception(() => Helper.Combine(BaseAddress, null!));

        // Assert
        _ = Assert.IsType<ArgumentNullException>(exception);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Combine_WithWhitespaceRoute_ThrowsArgumentException(string route)
    {
        // Act
        var exception = Record.Exception(() => Helper.Combine(BaseAddress, route));

        // Assert
        _ = Assert.IsType<ArgumentException>(exception);
    }

    [Fact]
    public void Combine_WithRelativeBaseAddress_ThrowsArgumentException()
    {
        // Arrange
        var relativeBaseAddress = new Uri("/api/", UriKind.Relative);

        // Act
        var exception = Record.Exception(() => Helper.Combine(relativeBaseAddress, "orders"));

        // Assert
        _ = Assert.IsType<ArgumentException>(exception);
    }

    [Fact]
    public void Combine_WithBaseAddressWithoutTrailingSlash_ThrowsArgumentException()
    {
        // Arrange
        var baseAddressWithoutSlash = new Uri("https://host/api");

        // Act
        var exception = Record.Exception(() => Helper.Combine(baseAddressWithoutSlash, "orders"));

        // Assert
        _ = Assert.IsType<ArgumentException>(exception);
    }

    [Fact]
    public void Combine_WithRouteStartingWithSlash_ThrowsArgumentException()
    {
        // Act
        var exception = Record.Exception(() => Helper.Combine(BaseAddress, "/orders"));

        // Assert
        _ = Assert.IsType<ArgumentException>(exception);
    }
}
