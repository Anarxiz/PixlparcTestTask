using System.Text.Json;
using Microsoft.Extensions.Options;
using PixlparcTestTask.Infrastructure;
using RabbitMQ.Client;

namespace PixlparcTestTask.Api.Services;

public sealed class MailQueuePublisher : IAsyncDisposable
{
    private readonly ConnectionFactory _factory;
    private readonly string _queueName;
    private readonly SemaphoreSlim _gate = new(1, 1);

    private IConnection? _connection;
    private IChannel? _channel;

    public MailQueuePublisher(IOptions<RabbitMqOptions> options)
    {
        var settings = options.Value;

        _factory = RabbitMqExtensions.CreateConnectionFactory(settings);

        _queueName = settings.QueueName;
    }

    public async Task PublishAsync(
        SendRegistrationEmail message,
        CancellationToken ct = default)
    {
        await _gate.WaitAsync(ct);

        try
        {
            _connection ??= await _factory.CreateConnectionAsync(
                cancellationToken: ct);

            _channel ??= await _connection.CreateChannelAsync(
                new CreateChannelOptions(
                    publisherConfirmationsEnabled: true,
                    publisherConfirmationTrackingEnabled: true),
                cancellationToken: ct);

            await _channel.DeclareMailQueueAsync(_queueName, ct);

            var properties = new BasicProperties
            {
                ContentType = "application/json",
                Persistent = true
            };

            await _channel.BasicPublishAsync(
                exchange: "",
                routingKey: _queueName,
                mandatory: true,
                basicProperties: properties,
                body: JsonSerializer.SerializeToUtf8Bytes(message),
                cancellationToken: ct);
        }
        finally
        {
            _gate.Release();
        }
    }

    public async ValueTask DisposeAsync()
    {
        try
        {
            if (_channel is not null)
                await _channel.DisposeAsync();
        }
        finally
        {
            try
            {
                if (_connection is not null)
                    await _connection.DisposeAsync();
            }
            finally
            {
                _gate.Dispose();
            }
        }
    }
}
