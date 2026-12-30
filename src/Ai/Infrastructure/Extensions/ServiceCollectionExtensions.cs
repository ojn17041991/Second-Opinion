using Configuration.Extensions;
using Contracts.Ai.Enums;
using Infrastructure.Abstractions;
using Infrastructure.Implementations.Agents;
using Infrastructure.Models;
using Infrastructure.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using OpenAI.Chat;
using System.Text.Json;

namespace Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddAiAgentOptions(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        var section = configuration.GetSection(AiAgentOptions.SectionName);
        section.ValidateConfigurationSection();
        section.ValidateConfigurationProperties<AiAgentOptions>();

        _ = services
            .AddOptions<AiAgentOptions>()
            .Configure(section.Bind)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        return services;
    }

    public static IServiceCollection AddAiServiceBusOptions(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        var section = configuration.GetSection(AiServiceBusOptions.SectionName);
        section.ValidateConfigurationSection();
        section.ValidateConfigurationProperties<AiServiceBusOptions>();

        _ = services
            .AddOptions<AiServiceBusOptions>()
            .Configure(section.Bind)
            .ValidateOnStart();

        return services;
    }

    public static IServiceCollection AddAiGptAgent(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        var section = configuration.GetSection(GptOptions.SectionName);
        section.ValidateConfigurationSection();
        section.ValidateConfigurationProperties<GptOptions>();

        _ = services
            .AddOptions<GptOptions>()
            .Configure(section.Bind)
            .ValidateOnStart();

        _ = services.AddSingleton(serviceProvider =>
        {
            var options = serviceProvider.GetRequiredService<IOptions<GptOptions>>().Value;
            return new ChatClient(options.Model, options.ApiKey);
        });
        _ = services.AddKeyedScoped<IAiAgent, GptAgent>(AiModel.Gpt);

        return services;
    }

    public static IServiceCollection AddAiGeminiAgent(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        var section = configuration.GetSection(GeminiOptions.SectionName);
        section.ValidateConfigurationSection();
        section.ValidateConfigurationProperties<GeminiOptions>();

        _ = services
            .AddOptions<GeminiOptions>()
            .Configure(section.Bind)
            .ValidateOnStart();

        _ = services.AddHttpClient(nameof(GeminiAgent), (serviceProvider, client) =>
        {
            var options = serviceProvider.GetRequiredService<IOptions<GeminiOptions>>().Value;
            client.BaseAddress = new Uri(options.BaseUrl);
        });
        _ = services.AddKeyedScoped<IAiAgent, GeminiAgent>(AiModel.Gemini);
        _ = services.AddScoped<IAiResponseParser<JsonDocument>, GeminiAiResponseParser>();

        return services;
    }

    public static IServiceCollection AddAiClaudeAgent(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        var section = configuration.GetSection(ClaudeOptions.SectionName);
        section.ValidateConfigurationSection();
        section.ValidateConfigurationProperties<ClaudeOptions>();

        _ = services
            .AddOptions<ClaudeOptions>()
            .Configure(section.Bind)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        _ = services.AddHttpClient(nameof(ClaudeAgent), (serviceProvider, client) =>
        {
            var options = serviceProvider.GetRequiredService<IOptions<ClaudeOptions>>().Value;
            client.BaseAddress = new Uri(options.BaseUrl);
        });
        _ = services.AddKeyedScoped<IAiAgent, ClaudeAgent>(AiModel.Claude);
        _ = services.AddScoped<IAiResponseParser<ClaudeMessageResponse>, ClaudeAiResponseParser>();

        return services;
    }
}
