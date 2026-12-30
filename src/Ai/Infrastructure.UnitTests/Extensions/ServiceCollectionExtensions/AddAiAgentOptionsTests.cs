using Infrastructure.Extensions;
using Infrastructure.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Infrastructure.UnitTests.Extensions.ServiceCollectionExtensions;

public class AddAiAgentOptionsTests
{
    [Fact]
    public void AddAiAgentOptions_ValidSection_ReturnsSameServiceCollection()
    {
        // Arrange
        var services = new ServiceCollection();
        var configuration = BuildConfiguration(new Dictionary<string, string?> { ["Ai:Agents:TimeoutSeconds"] = "30" });

        // Act
        var result = services.AddAiAgentOptions(configuration);

        // Assert
        Assert.Same(services, result);
    }

    [Fact]
    public void AddAiAgentOptions_ValidSection_BindsTimeoutSeconds()
    {
        // Arrange
        var services = new ServiceCollection();
        var configuration = BuildConfiguration(new Dictionary<string, string?> { ["Ai:Agents:TimeoutSeconds"] = "30" });

        // Act
        _ = services.AddAiAgentOptions(configuration);
        var options = services.BuildServiceProvider().GetRequiredService<IOptions<AiAgentOptions>>().Value;

        // Assert
        Assert.Equal(30, options.TimeoutSeconds);
    }

    [Fact]
    public void AddAiAgentOptions_MissingSection_ThrowsInvalidOperationException()
    {
        // Arrange
        var services = new ServiceCollection();
        var configuration = BuildConfiguration(new Dictionary<string, string?>());

        // Act & Assert
        _ = Assert.Throws<InvalidOperationException>(() => services.AddAiAgentOptions(configuration));
    }

    [Fact]
    public void AddAiAgentOptions_TimeoutBelowMinimum_ThrowsOptionsValidationExceptionOnResolve()
    {
        // Arrange
        var services = new ServiceCollection();
        var configuration = BuildConfiguration(new Dictionary<string, string?> { ["Ai:Agents:TimeoutSeconds"] = "0" });
        _ = services.AddAiAgentOptions(configuration);
        var provider = services.BuildServiceProvider();

        // Act & Assert
        _ = Assert.Throws<OptionsValidationException>(() => provider.GetRequiredService<IOptions<AiAgentOptions>>().Value);
    }

    private static IConfiguration BuildConfiguration(Dictionary<string, string?> values) =>
        new ConfigurationBuilder().AddInMemoryCollection(values).Build();
}
