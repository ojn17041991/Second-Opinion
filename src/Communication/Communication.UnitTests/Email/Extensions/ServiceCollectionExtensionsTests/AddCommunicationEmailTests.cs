using Azure.Core;
using Communication.Email.Abstractions;
using Communication.Email.Extensions;
using Communication.Email.Implementations;
using Communication.Email.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Moq;

namespace Communication.UnitTests.Email.Extensions.ServiceCollectionExtensionsTests;

public class AddCommunicationEmailTests
{
    private const string ValidEndpoint = "https://test.communication.azure.com";
    private const string ValidSenderAddress = "DoNotReply@test.azurecomm.net";
    private readonly Mock<TokenCredential> _mockCredential = new();

    [Fact]
    public void AddCommunicationEmail_ValidConfiguration_ReturnsSameServiceCollection()
    {
        // Arrange
        var services = new ServiceCollection();
        var configuration = CreateConfiguration(ValidEndpoint, ValidSenderAddress);

        // Act
        var result = services.AddCommunicationEmail(configuration, _mockCredential.Object);

        // Assert
        Assert.Same(services, result);
    }

    [Fact]
    public void AddCommunicationEmail_ValidConfiguration_BindsOptions()
    {
        // Arrange
        var services = new ServiceCollection();
        var configuration = CreateConfiguration(ValidEndpoint, ValidSenderAddress);

        // Act
        _ = services.AddCommunicationEmail(configuration, _mockCredential.Object);

        // Assert
        var options = services.BuildServiceProvider().GetRequiredService<IOptions<EmailOptions>>();
        Assert.Equal(ValidEndpoint, options.Value.Endpoint);
        Assert.Equal(ValidSenderAddress, options.Value.SenderAddress);
    }

    [Fact]
    public void AddCommunicationEmail_ValidConfiguration_RegistersAcsEmailSender()
    {
        // Arrange
        var services = new ServiceCollection();
        var configuration = CreateConfiguration(ValidEndpoint, ValidSenderAddress);
        _ = services.AddCommunicationEmail(configuration, _mockCredential.Object);

        // Act
        var sender = services.BuildServiceProvider().GetRequiredService<IEmailSender>();

        // Assert
        _ = Assert.IsType<AcsEmailSender>(sender);
    }

    [Fact]
    public void AddCommunicationEmail_MissingSection_ThrowsInvalidOperationException()
    {
        // Arrange
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder().Build();

        // Act
        var exception = Record.Exception(() =>
            services.AddCommunicationEmail(configuration, _mockCredential.Object));

        // Assert
        _ = Assert.IsType<InvalidOperationException>(exception);
    }

    [Theory]
    [InlineData(null, ValidSenderAddress)]
    [InlineData("", ValidSenderAddress)]
    [InlineData("   ", ValidSenderAddress)]
    [InlineData(ValidEndpoint, null)]
    [InlineData(ValidEndpoint, "")]
    [InlineData(ValidEndpoint, "   ")]
    public void AddCommunicationEmail_BlankRequiredProperty_ThrowsInvalidOperationException(string? endpoint, string? senderAddress)
    {
        // Arrange
        var services = new ServiceCollection();
        var configuration = CreateConfiguration(endpoint, senderAddress);

        // Act
        var exception = Record.Exception(() =>
            services.AddCommunicationEmail(configuration, _mockCredential.Object));

        // Assert
        _ = Assert.IsType<InvalidOperationException>(exception);
    }

    [Fact]
    public void AddCommunicationEmail_NonAbsoluteEndpoint_ThrowsUriFormatExceptionOnResolve()
    {
        // Arrange
        var services = new ServiceCollection();
        var configuration = CreateConfiguration("not-a-valid-endpoint", ValidSenderAddress);
        _ = services.AddCommunicationEmail(configuration, _mockCredential.Object);
        var provider = services.BuildServiceProvider();

        // Act
        var exception = Record.Exception(() => provider.GetRequiredService<IEmailSender>());

        // Assert
        _ = Assert.IsType<UriFormatException>(exception);
    }

    private static IConfiguration CreateConfiguration(string? endpoint, string? senderAddress)
    {
        var values = new Dictionary<string, string?>
        {
            { $"{EmailOptions.SectionName}:{nameof(EmailOptions.Endpoint)}", endpoint },
            { $"{EmailOptions.SectionName}:{nameof(EmailOptions.SenderAddress)}", senderAddress }
        };

        return new ConfigurationBuilder()
            .AddInMemoryCollection(values)
            .Build();
    }
}
