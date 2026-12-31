using Azure.Core;
using Azure.Identity;
using Configuration.AppConfiguration.Extensions;
using Exceptions.Extensions;
using Infrastructure.Ai.Abstractions;
using Infrastructure.Ai.Extensions;
using Infrastructure.Ai.Implementations;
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

builder.Services.AddAppConfiguration(builder.Configuration, credential);
builder.Services.AddExceptionHandling();
builder.Services.AddGatewayAiHttp(builder.Configuration);
builder.Services.AddMessagingHttp();
builder.Services.AddMessagingServiceBus(builder.Configuration, credential);
builder.Services.AddOpenApi();
builder.Services.AddSecretsKeyVault(builder.Configuration, credential);

builder.Services.AddScoped<IAiHttpSender, AiHttpSender>();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    _ = app.MapOpenApi();
    _ = app.MapScalarApiReference();
}

app.MapControllers();
app.Run();
