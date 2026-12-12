using Azure.Core;
using Azure.Identity;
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
    builder.Services.AddApplicationInsightsTelemetry();
    builder.Logging.AddApplicationInsights();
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
builder.Services.AddExceptionHandling();
builder.Services.AddMessagingHttp();
builder.Services.AddMessagingServiceBus(builder.Configuration, credential);
builder.Services.AddOpenApi();
builder.Services.AddSecretsKeyVault(builder.Configuration, credential);

builder.Services.AddScoped<IAiAgentFactory, AiAgentFactory>();
builder.Services.AddScoped<IAiPromptOrchestrator, AiPromptOrchestrator>();
builder.Services.AddScoped<IAiPromptResponsePublisher, AiPromptResponsePublisher>();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapControllers();
app.Run();
