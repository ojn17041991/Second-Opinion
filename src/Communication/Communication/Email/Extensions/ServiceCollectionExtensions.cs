using Azure.Communication.Email;
using Azure.Core;
using Communication.Email.Abstractions;
using Communication.Email.Implementations;
using Communication.Email.Options;
using Configuration.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Communication.Email.Extensions;

/// <summary>
/// Provides extension methods for registering Azure Communication Services email.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers the email client and sender, and binds and validates EmailOptions from configuration at startup.
    /// </summary>
    /// <param name="services">The service collection to add email services to.</param>
    /// <param name="configuration">The application configuration containing the EmailOptions section.</param>
    /// <param name="credential">The token credential used to authenticate the EmailClient.</param>
    /// <returns>The same service collection so that additional registrations can be chained.</returns>
    public static IServiceCollection AddCommunicationEmail(
        this IServiceCollection services,
        IConfiguration configuration,
        TokenCredential credential)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        var section = configuration.GetSection(EmailOptions.SectionName);
        section.ValidateConfigurationSection();
        section.ValidateConfigurationProperties<EmailOptions>();

        _ = services
            .AddOptions<EmailOptions>()
            .Configure(section.Bind)
            .ValidateOnStart();

        _ = services.AddSingleton(sp =>
        {
            var options = sp.GetRequiredService<IOptions<EmailOptions>>();
            return new EmailClient(new Uri(options.Value.Endpoint), credential);
        });

        _ = services.AddSingleton<IEmailSender, AcsEmailSender>();

        return services;
    }
}
