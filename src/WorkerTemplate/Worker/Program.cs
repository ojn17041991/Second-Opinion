using Azure.Core;
using Azure.Identity;
using Configuration.AppConfiguration.Extensions;
using Infrastructure.Extensions;
using Messaging.Http.Extensions;
using Messaging.ServiceBus.Extensions;
using Secrets.KeyVault.Extensions;

var builder = Host.CreateApplicationBuilder(args);

if (!builder.Environment.IsDevelopment())
{
    _ = builder.Services.AddApplicationInsightsTelemetryWorkerService();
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

builder.Services.AddAppConfiguration(builder.Configuration, credential);
builder.Services.AddHostedService<Worker.Worker>();
builder.Services.AddMessagingHttp();
builder.Services.AddMessagingServiceBus(builder.Configuration, credential);
builder.Services.AddSecretsKeyVault(builder.Configuration, credential);
builder.Services.AddWorkerServiceBus(builder.Configuration);

var host = builder.Build();
host.Run();
