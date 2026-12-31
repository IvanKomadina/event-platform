namespace EventPlatform.Api.Reservations;

public sealed class HoldExpirationWorker(IServiceScopeFactory scopeFactory, ILogger<HoldExpirationWorker> logger)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(15));
        do
        {
            try
            {
                using var scope = scopeFactory.CreateScope();
                var service = scope.ServiceProvider.GetRequiredService<IHoldService>();
                var count = await service.ExpireAsync(stoppingToken);
                if (count > 0) logger.LogInformation("Expired {Count} reservation holds", count);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Could not expire reservation holds");
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }
}
