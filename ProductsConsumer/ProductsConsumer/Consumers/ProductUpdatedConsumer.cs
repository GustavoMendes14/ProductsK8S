using ProductsConsumer.Domain.Messages;
using ProductsConsumer.Messaging;
using ProductsConsumer.Services;

namespace ProductsConsumer.Consumers;

public sealed class ProductUpdatedConsumer(
    RabbitMqConnectionManager connectionManager,
    IServiceScopeFactory scopeFactory,
    ILogger<ProductUpdatedConsumer> logger)
    : RabbitMqConsumer<ProductUpdatedMessage>(
        connectionManager, scopeFactory, logger)
{
    protected override string QueueName => "products.updated";
    protected override string RoutingKey => "product.updated";

    protected override Task ConsumeAsync(
        IServiceProvider services,
        ProductUpdatedMessage message,
        CancellationToken cancellationToken)
    {
        var service = services.GetRequiredService<ProductsService>();

        return service.UpdateAsync(message, cancellationToken);
    }
}