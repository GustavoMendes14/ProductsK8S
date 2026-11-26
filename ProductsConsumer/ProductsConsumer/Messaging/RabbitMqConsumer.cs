using System.Text.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace ProductsConsumer.Messaging;

public abstract class RabbitMqConsumer<TMessage>(
    RabbitMqConnectionManager connectionManager,
    IServiceScopeFactory scopeFactory,
    ILogger logger)
    where TMessage : class
{
    protected abstract string QueueName { get; }
    protected abstract string RoutingKey { get; }

    private static readonly JsonSerializerOptions JsonOptions =
        new(JsonSerializerDefaults.Web);

    protected abstract Task ConsumeAsync(
        IServiceProvider services,
        TMessage message,
        CancellationToken cancellationToken);

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        var connection = await connectionManager
            .GetConnectionAsync(cancellationToken);

        await using var channel = await connection.CreateChannelAsync(
            cancellationToken: cancellationToken);

        await channel.QueueDeclareAsync(
            queue: QueueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null,
            cancellationToken: cancellationToken);

        await channel.QueueBindAsync(
            queue: QueueName,
            exchange: "products.events",
            routingKey: RoutingKey,
            cancellationToken: cancellationToken);

        await channel.BasicQosAsync(
            prefetchSize: 0,
            prefetchCount: 1,
            global: false,
            cancellationToken: cancellationToken);

        var consumer = new AsyncEventingBasicConsumer(channel);

        consumer.ReceivedAsync += async (_, ea) =>
        {
            try
            {
                var message = JsonSerializer.Deserialize<TMessage>(
                    ea.Body.Span,
                    JsonOptions)
                    ?? throw new JsonException("Mensagem vazia ou inválida.");

                await using var scope = scopeFactory.CreateAsyncScope();

                await ConsumeAsync(
                    scope.ServiceProvider,
                    message,
                    cancellationToken);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                // Sem ack: o fechamento do canal permite reentrega.
                return;
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "Erro ao processar mensagem da fila {Queue}",
                    QueueName);

                await channel.BasicNackAsync(
                    deliveryTag: ea.DeliveryTag,
                    multiple: false,
                    requeue: true,
                    cancellationToken: cancellationToken);

                return;
            }

            await channel.BasicAckAsync(
                deliveryTag: ea.DeliveryTag,
                multiple: false,
                cancellationToken: cancellationToken);
        };

        await channel.BasicConsumeAsync(
            queue: QueueName,
            autoAck: false,
            consumer: consumer,
            cancellationToken: cancellationToken);

        logger.LogInformation(
            "Consumindo {RoutingKey} na fila {Queue}",
            RoutingKey,
            QueueName);

        try
        {
            await Task.Delay(Timeout.Infinite, cancellationToken);
        }
        catch (OperationCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            // Encerramento normal.
        }
    }
}