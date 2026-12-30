using Infrastructure.Ai.Extensions;
using Infrastructure.Ai.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Infrastructure.UnitTests.Ai.Extensions.ServiceCollectionExtensions;

public class AddGatewayAiHttpTests
{
    [Fact]
    public void AddGatewayAiHttp_ValidSection_ReturnsSameServiceCollection()
    {
        // Arrange
        var services = new ServiceCollection();
        var configuration = BuildValidConfiguration();

        // Act
        var result = services.AddGatewayAiHttp(configuration);

        // Assert
        Assert.Same(services, result);
    }

    [Fact]
    public void AddGatewayAiHttp_ValidSection_BindsBaseUrl()
    {
        // Arrange
        var services = new ServiceCollection();
        var configuration = BuildValidConfiguration(baseUrl: "https://ai.example.com/");

        // Act
        _ = services.AddGatewayAiHttp(configuration);
        var options = services.BuildServiceProvider().GetRequiredService<IOptions<AiHttpOptions>>().Value;

        // Assert
        Assert.Equal("https://ai.example.com/", options.BaseUrl);
    }

    [Fact]
    public void AddGatewayAiHttp_ValidSection_BindsPromptEndpoint()
    {
        // Arrange
        var services = new ServiceCollection();
        var configuration = BuildValidConfiguration(promptEndpoint: "v1/prompt");

        // Act
        _ = services.AddGatewayAiHttp(configuration);
        var options = services.BuildServiceProvider().GetRequiredService<IOptions<AiHttpOptions>>().Value;

        // Assert
        Assert.Equal("v1/prompt", options.PromptEndpoint);
    }

    [Fact]
    public void AddGatewayAiHttp_SharedServiceUrlOverride_UsesOverrideAndKeepsPromptEndpoint()
    {
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Services:Ai:BaseUrl"] = "https://default.example.com/",
                ["Services:Ai:PromptEndpoint"] = "api/prompt"
            })
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Services:Ai:BaseUrl"] = "https://internal.example.com/"
            })
            .Build();

        _ = services.AddGatewayAiHttp(configuration);
        var options = services.BuildServiceProvider().GetRequiredService<IOptions<AiHttpOptions>>().Value;

        Assert.Equal("https://internal.example.com/", options.BaseUrl);
        Assert.Equal("api/prompt", options.PromptEndpoint);
    }

    [Fact]
    public void AddGatewayAiHttp_MissingSection_ThrowsInvalidOperationException()
    {
        // Arrange
        var services = new ServiceCollection();
        var configuration = BuildConfiguration(new Dictionary<string, string?>());

        // Act & Assert
        _ = Assert.Throws<InvalidOperationException>(() => services.AddGatewayAiHttp(configuration));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void AddGatewayAiHttp_BlankBaseUrl_ThrowsInvalidOperationException(string? baseUrl)
    {
        // Arrange
        var services = new ServiceCollection();
        var configuration = BuildValidConfiguration(baseUrl: baseUrl);

        // Act & Assert
        _ = Assert.Throws<InvalidOperationException>(() => services.AddGatewayAiHttp(configuration));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void AddGatewayAiHttp_BlankPromptEndpoint_ThrowsInvalidOperationException(string? promptEndpoint)
    {
        // Arrange
        var services = new ServiceCollection();
        var configuration = BuildValidConfiguration(promptEndpoint: promptEndpoint);

        // Act & Assert
        _ = Assert.Throws<InvalidOperationException>(() => services.AddGatewayAiHttp(configuration));
    }

    private static IConfiguration BuildValidConfiguration(string? baseUrl = "https://ai.example.com/", string? promptEndpoint = "prompt") =>
        BuildConfiguration(new Dictionary<string, string?>
        {
            ["Services:Ai:BaseUrl"] = baseUrl,
            ["Services:Ai:PromptEndpoint"] = promptEndpoint
        });

    private static IConfiguration BuildConfiguration(Dictionary<string, string?> values) =>
        new ConfigurationBuilder().AddInMemoryCollection(values).Build();
}
