using System.Text;
using System.Text.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace worker.Workers;

public class ReminderConsumerWorker : BackgroundService
{
    private const string QueueName = "task.reminders";

    private readonly IConfiguration _config;
    private readonly ILogger<ReminderConsumerWorker> _logger;

    private IConnection? _connection;
    private IModel? _channel;

    public ReminderConsumerWorker(IConfiguration config, ILogger<ReminderConsumerWorker> logger)
    {
        _config = config;
        _logger = logger;
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        stoppingToken.Register(Dispose);

        try
        {
            var factory = new ConnectionFactory
            {
                HostName = _config["RabbitMQ:Host"] ?? "localhost",
                Port = int.TryParse(_config["RabbitMQ:Port"], out var port) ? port : 5672,
                UserName = _config["RabbitMQ:Username"] ?? "guest",
                Password = _config["RabbitMQ:Password"] ?? "guest",
            };

            _connection = factory.CreateConnection();
            _channel = _connection.CreateModel();

            _channel.QueueDeclare(
                queue: QueueName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null);

            _channel.BasicQos(prefetchSize: 0, prefetchCount: 1, global: false);

            var consumer = new EventingBasicConsumer(_channel);
            consumer.Received += OnMessageReceived;
            _channel.BasicConsume(queue: QueueName, autoAck: false, consumer: consumer);

            _logger.LogInformation("ReminderConsumerWorker listening on queue '{Queue}'.", QueueName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to connect to RabbitMQ. Consumer will not start.");
        }

        return Task.CompletedTask;
    }

    private void OnMessageReceived(object? sender, BasicDeliverEventArgs ea)
    {
        var body = ea.Body.ToArray();
        var json = Encoding.UTF8.GetString(body);

        try
        {
            var msg = JsonSerializer.Deserialize<ReminderMessage>(json);
            if (msg is not null)
                _logger.LogInformation("Hi your Task is due {{Task {Title}}}", msg.Title);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to process reminder message: {Json}", json);
        }
        finally
        {
            _channel?.BasicAck(ea.DeliveryTag, multiple: false);
        }
    }

    public override void Dispose()
    {
        _channel?.Close();
        _connection?.Close();
        base.Dispose();
    }

    private record ReminderMessage(int Id, string Title);
}
