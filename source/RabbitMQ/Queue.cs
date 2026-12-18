using DotNetCore.Extensions;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace DotNetCore.RabbitMQ;

public abstract class Queue<T>(Connection connection) : IQueue<T>
{
    private static readonly string Name = typeof(T).Name;

    private readonly ConnectionFactory _connectionFactory = new()
    {
        HostName = connection.HostName,
        Port = connection.Port,
        UserName = connection.UserName,
        Password = connection.Password
    };

    public async Task PublishAsync(T obj)
    {
        await using var connection = await _connectionFactory.CreateConnectionAsync().ConfigureAwait(false);

        await using var channel = await connection.CreateChannelAsync().ConfigureAwait(false);

        await QueueDeclareAsync(channel).ConfigureAwait(false);

        await channel.BasicPublishAsync(exchange: string.Empty, routingKey: Name, body: obj.Bytes()).ConfigureAwait(false);
    }

    public async Task SubscribeAsync(Func<T, Task> action)
    {
        await using var connection = await _connectionFactory.CreateConnectionAsync().ConfigureAwait(false);

        await using var channel = await connection.CreateChannelAsync().ConfigureAwait(false);

        await QueueDeclareAsync(channel).ConfigureAwait(false);

        var consumer = new AsyncEventingBasicConsumer(channel);

        consumer.ReceivedAsync += (_, args) => action(args.Body.ToArray().Object<T>());

        await channel.BasicConsumeAsync(queue: Name, autoAck: true, consumer: consumer).ConfigureAwait(false);

        var cancel = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

        Console.CancelKeyPress += (_, args) => { cancel.TrySetResult(); args.Cancel = true; };

        await cancel.Task.ConfigureAwait(false);
    }

    private static Task QueueDeclareAsync(IChannel channel) => channel.QueueDeclareAsync(queue: Name, durable: true, exclusive: false, autoDelete: false);
}
