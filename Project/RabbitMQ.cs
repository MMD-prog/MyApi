using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

public class RabbitMqPublisher : IDisposable
{
    private IConnection? _connection;
    private bool _disposed;

    protected RabbitMqPublisher() { }

    public RabbitMqPublisher(IOptions<RabbitMqSettings> options)
    {
        var factory = new ConnectionFactory { Uri = new Uri(options.Value.Uri) };
        _connection = factory.CreateConnection();
    }

    public virtual void SendMessage(string queue, object message)
    {
        if (_connection == null)
            throw new InvalidOperationException("RabbitMQ connection is not initialised.");

        using var channel = _connection.CreateModel();
        channel.QueueDeclare(queue, durable: false, exclusive: false, autoDelete: false);

        var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message));
        channel.BasicPublish(exchange: "", routingKey: queue, body: body);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (disposing) _connection?.Dispose();
            _disposed = true;
        }
    }

    public void Dispose() { Dispose(true); GC.SuppressFinalize(this); }
}
