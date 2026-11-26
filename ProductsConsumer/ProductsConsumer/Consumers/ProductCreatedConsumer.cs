using ProductsConsumer.Domain.Messages;
using ProductsConsumer.Messaging;
using ProductsConsumer.Services;

namespace ProductsConsumer.Consumers;

public sealed class ProductCreatedConsumer(
    RabbitMqConnectionManager connectionManager,
    IServiceScopeFactory scopeFactory,
    ILogger<ProductCreatedConsumer> logger)
    : RabbitMqConsumer<ProductCreatedMessage>(
        connectionManager, scopeFactory, logger)
{
    protected override string QueueName => "products.created";
    protected override string RoutingKey => "product.created";

    protected override Task ConsumeAsync(
        IServiceProvider services,
        ProductCreatedMessage message,
        CancellationToken cancellationToken)
    {
        var service = services.GetRequiredService<ProductsService>();

        return service.CreateAsync(message, cancellationToken);
    }
}