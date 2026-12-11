using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using PixlparcTestTask.Infrastructure;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text.Json;

namespace PixlparcTestTask.MailSender;

public sealed class MailSenderWorker : BackgroundService
{
    private readonly RabbitMqOptions _settings;

    public MailSenderWorker(IOptions<RabbitMqOptions> options)
    {
        _settings = options.Value;
    }

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        var factory = RabbitMqExtensions.CreateConnectionFactory(_settings);

        await using var connection = await factory.CreateConnectionAsync(
            cancellationToken: ct);
        await using var channel = await connection.CreateChannelAsync(
            cancellationToken: ct);

        await channel.DeclareMailQueueAsync(_settings.QueueName, ct);


        await channel.BasicQosAsync(
            prefetchSize: 0,
            prefetchCount: 1,
            global: false,
            cancellationToken: ct);

        var consumer = new AsyncEventingBasicConsumer(channel);
        consumer.ReceivedAsync += (_, args) => HandleMessageAsync(channel, args);

        var consumerTag = await channel.BasicConsumeAsync(
            queue: _settings.QueueName,
            autoAck: false,
            consumer: consumer,
            cancellationToken: ct);

        Console.WriteLine("Ожидание писем. Для завершения нажмите Ctrl+C.");

        try
        {
            await Task.Delay(Timeout.Infinite, ct);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            // Завершение приложения.
        }
        finally
        {
            if (channel.IsOpen)
                await channel.BasicCancelAsync(consumerTag);
        }
    }

    private static async Task HandleMessageAsync(
        IChannel channel,
        BasicDeliverEventArgs args)
    {
        SendRegistrationEmail message;

        try
        {
            message = JsonSerializer.Deserialize<SendRegistrationEmail>(args.Body.Span)
                ?? throw new JsonException("Пустое сообщение");

            if (string.IsNullOrWhiteSpace(message.Email) ||
                string.IsNullOrWhiteSpace(message.Code))
            {
                throw new JsonException("Не указан email или код");
            }
        }
        catch (JsonException exception)
        {
            Console.Error.WriteLine($"Некорректное задание: {exception.Message}");
            await channel.BasicRejectAsync(args.DeliveryTag, requeue: false);
            return;
        }

        Console.WriteLine(
            $"{DateTime.Now:yyyy.MM.dd HH:mm:ss} {message.Email} код: {message.Code}");

        await channel.BasicAckAsync(args.DeliveryTag, multiple: false);
    }
}
