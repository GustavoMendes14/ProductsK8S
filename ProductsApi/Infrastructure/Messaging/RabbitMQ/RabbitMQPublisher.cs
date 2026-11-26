using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using ProductsApi.Infrastructure.Messaging.Interfaces;
using ProductsApi.Infrastructure.Messaging.RabbitMQ;
using RabbitMQ.Client;

namespace ProductsApi.Messaging;

public sealed class RabbitMqPublisher :
    IMessagePublisher, IAsyncDisposable
{
    private readonly RabbitMqConnectionManager _manager;
    private readonly RabbitMqOptions _options;
    private readonly SemaphoreSlim _lock = new(1, 1);

    private IChannel? _channel;

    public RabbitMqPublisher(
        RabbitMqConnectionManager manager,
        IOptions<RabbitMqOptions> options)
    {
        _manager = manager;
        _options = options.Value;
    }

    public async Task PublishAsync<T>(
        T message,
        string routingKey,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(message);

        await _lock.WaitAsync(cancellationToken);

        try
        {
            if (_channel is null || !_channel.IsOpen)
            {
                if (_channel is not null)
                    await _channel.DisposeAsync();

                var connection =
                    await _manager.GetConnectionAsync(cancellationToken);

                var channelOptions = new CreateChannelOptions(
                    publisherConfirmationsEnabled: true,
                    publisherConfirmationTrackingEnabled: true);

                _channel = await connection.CreateChannelAsync(
                    channelOptions,
                    cancellationToken);

                await _channel.ExchangeDeclareAsync(
                    exchange: _options.ExchangeName,
                    type: ExchangeType.Topic,
                    durable: true,
                    cancellationToken: cancellationToken);
            }

            var json = JsonSerializer.Serialize(message);
            var body = Encoding.UTF8.GetBytes(json);

            var properties = new BasicProperties
            {
                Persistent = true,
                ContentType = "application/json",
                Type = typeof(T).Name
            };

            await _channel.BasicPublishAsync(
                exchange: _options.ExchangeName,
                routingKey: routingKey,
                mandatory: true,
                basicProperties: properties,
                body: body,
                cancellationToken: cancellationToken);
        }
        finally
        {
            _lock.Release();
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_channel is not null)
            await _channel.DisposeAsync();

        _lock.Dispose();
    }
}