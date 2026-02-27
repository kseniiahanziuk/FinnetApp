namespace EvolutionaryArchitecture.Fitnet.Modules.Offers.Infrastructure.Outbox;

using Application.Outbox;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

public sealed class OutboxBackgroundService(
    IServiceScopeFactory scopeFactory,
    ILogger<OutboxBackgroundService> logger) : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromSeconds(5);

    private static readonly Action<ILogger, Exception?> LogStarted =
        LoggerMessage.Define(
            LogLevel.Information,
            new EventId(1, "OutboxStarted"),
            "Outbox background service started.");

    private static readonly Action<ILogger, Exception?> LogUnhandledError =
        LoggerMessage.Define(
            LogLevel.Error,
            new EventId(2, "OutboxUnhandledError"),
            "Unhandled error in OutboxBackgroundService.");

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        LogStarted(logger, null);

        while (!stoppingToken.IsCancellationRequested)
        {
            await ProcessAsync(stoppingToken);
            await Task.Delay(Interval, stoppingToken);
        }
    }

    private async Task ProcessAsync(CancellationToken cancellationToken)
    {
        try
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var processor = scope.ServiceProvider.GetRequiredService<OutboxProcessor>();
            await processor.ProcessAsync(cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            LogUnhandledError(logger, ex);
        }
    }
}
