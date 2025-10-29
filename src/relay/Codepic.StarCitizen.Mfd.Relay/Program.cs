using Codepic.StarCitizen.Mfd.Relay;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);

// Register the background worker that will later orchestrate relay flows
builder.Services.AddHostedService<RelayWorker>();

var host = builder.Build();
await host.RunAsync();
