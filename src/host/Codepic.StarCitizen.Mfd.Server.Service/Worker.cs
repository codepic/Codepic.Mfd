using Microsoft.AspNetCore.SignalR.Client;
using System.Runtime.CompilerServices;
namespace Codepic.StarCitizen.Mfd.Server.Services;

public class Worker(ILogger<Worker> logger) : BackgroundService
{
    private readonly ILogger<Worker> _logger = logger;
    private HubConnection? _connection;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {

        var connection = new HubConnectionBuilder()
            .WithUrl("https://localhost:7433/hub")
            .WithAutomaticReconnect()
            .Build();

        _connection = connection;

        await connection.StartAsync();

        connection.On<string, string>("ServerMessage", (timestamp, message) =>
        {
            _logger.LogInformation("{timestamp} : {message}", timestamp, message);
        });

        while (!stoppingToken.IsCancellationRequested)
        {
        }
    }
}
