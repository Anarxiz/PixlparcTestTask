using RabbitMQ.Client;

namespace PixlparcTestTask.Infrastructure;

public static class RabbitMqExtensions
{
    public static ConnectionFactory CreateConnectionFactory(this RabbitMqOptions options)
    {
        return new ConnectionFactory
        {
            HostName = options.HostName,
            UserName = options.UserName,
            Password = options.Password
        };
    }

    public static Task<QueueDeclareOk> DeclareMailQueueAsync(
        this IChannel channel,
        string queueName,
        CancellationToken cancellationToken = default)
    {
        return channel.QueueDeclareAsync(
            queue: queueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null,
            cancellationToken: cancellationToken);
    }
}
