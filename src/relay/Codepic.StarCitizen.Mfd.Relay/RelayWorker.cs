using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Codepic.StarCitizen.Mfd.Relay;

public sealed class RelayWorker : BackgroundService
{
    private readonly ILogger<RelayWorker> _logger;

    public RelayWorker(ILogger<RelayWorker> logger)
    {
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Relay worker starting exploration loop at {Time}", DateTimeOffset.Now);

        while (!stoppingToken.IsCancellationRequested)
        {
            // Placeholder loop for future relay experiments; swap this for real orchestration.
            await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
        }

        _logger.LogInformation("Relay worker stopping at {Time}", DateTimeOffset.Now);
    }
}
