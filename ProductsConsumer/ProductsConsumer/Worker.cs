using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ProductsConsumer.Consumers;

namespace ProductsConsumer;

public sealed class Worker(
    ILogger<Worker> logger,
    ProductCreatedConsumer createdConsumer,
    ProductUpdatedConsumer updatedConsumer) : BackgroundService
{
    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        using var cancellation =
            CancellationTokenSource.CreateLinkedTokenSource(stoppingToken);

        logger.LogInformation("Iniciando os consumers de produtos.");

        async Task RunConsumerAsync(
            Func<CancellationToken, Task> run)
        {
            try
            {
                await run(cancellation.Token);
            }
            finally
            {
                // Se um consumer encerrar, encerra o outro também.
                await cancellation.CancelAsync();
            }
        }

        await Task.WhenAll(
            RunConsumerAsync(createdConsumer.RunAsync),
            RunConsumerAsync(updatedConsumer.RunAsync));
    }
}