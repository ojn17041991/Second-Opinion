using Azure.Core;
using Azure.Identity;
using Configuration.AppConfiguration.Extensions;
using Exceptions.Extensions;
using Infrastructure.Abstractions;
using Infrastructure.Extensions;
using Infrastructure.Implementations;
using Messaging.Http.Extensions;
using Messaging.ServiceBus.Extensions;
using Scalar.AspNetCore;
using Secrets.KeyVault.Extensions;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

if (!builder.Environment.IsDevelopment())
{
    _ = builder.Services.AddApplicationInsightsTelemetry();
    _ = builder.Logging.AddApplicationInsights();
}

TokenCredential credential;
if (builder.Environment.IsDevelopment())
{
    credential = new AzureCliCredential();
}
else
{
    credential = new ManagedIdentityCredential(
        ManagedIdentityId.FromUserAssignedClientId(
            builder.Configuration["Azure:ManagedIdentity:ClientId"]
        )
    );
}

builder.Services
    .AddControllers()
    .AddJsonOptions(o =>
        o.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter(allowIntegerValues: false)
        )
    );

builder.Services.AddAiAgentOptions(builder.Configuration);
builder.Services.AddAiClaudeAgent(builder.Configuration);
builder.Services.AddAiGeminiAgent(builder.Configuration);
builder.Services.AddAiGptAgent(builder.Configuration);
builder.Services.AddAiServiceBusOptions(builder.Configuration);
builder.Services.AddAppConfiguration(builder.Configuration, credential);
builder.Services.AddExceptionHandling();
builder.Services.AddMessagingHttp();
builder.Services.AddMessagingServiceBus(builder.Configuration, credential);
builder.Services.AddOpenApi();
builder.Services.AddSecretsKeyVault(builder.Configuration, credential);

builder.Services.AddScoped<IAiAgentFactory, AiAgentFactory>();
builder.Services.AddScoped<IAiPromptOrchestrator, AiPromptOrchestrator>();
builder.Services.AddScoped<IAiPromptReportPublisher, AiPromptReportPublisher>();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    _ = app.MapOpenApi();
    _ = app.MapScalarApiReference();
}

app.MapControllers();
app.Run();
