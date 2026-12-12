using Azure.Core;
using Azure.Identity;
using Infrastructure.Extensions;
using Infrastructure.Implementations;
using Messaging.Http.Extensions;
using Messaging.ServiceBus.Abstractions;
using Messaging.ServiceBus.Extensions;
using Secrets.KeyVault.Extensions;

var builder = Host.CreateApplicationBuilder(args);

if (!builder.Environment.IsDevelopment())
{
    builder.Services.AddApplicationInsightsTelemetryWorkerService();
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

builder.Services.AddHostedService<Worker.Worker>();
builder.Services.AddMessagingHttp();
builder.Services.AddMessagingServiceBus(builder.Configuration, credential);
builder.Services.AddSecretsKeyVault(builder.Configuration, credential);
builder.Services.AddWorkerServiceBus(builder.Configuration);

builder.Services.AddScoped<IMessageHandler, AiPromptResponseHandler>();

var host = builder.Build();
host.Run();
