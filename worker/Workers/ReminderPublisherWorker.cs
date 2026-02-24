using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;
using Shared.Data;

namespace worker.Workers;

public class ReminderPublisherWorker : BackgroundService
{
    private const string QueueName = "task.reminders";

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IConfiguration _config;
    private readonly ILogger<ReminderPublisherWorker> _logger;

    public ReminderPublisherWorker(
        IServiceScopeFactory scopeFactory,
        IConfiguration config,
        ILogger<ReminderPublisherWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _config = config;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("ReminderPublisherWorker started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await PublishOverdueRemindersAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while publishing reminders.");
            }

            await Task.Delay(TimeSpan.FromSeconds(60), stoppingToken);
        }
    }

    private async Task PublishOverdueRemindersAsync()
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var overdueTasks = await db.Tasks
            .Where(t => t.DueDate < DateTime.UtcNow)
            .Select(t => new { t.Id, t.Title })
            .ToListAsync();

        if (overdueTasks.Count == 0) return;

        var factory = BuildConnectionFactory();
        using var connection = factory.CreateConnection();
        using var channel = connection.CreateModel();

        channel.QueueDeclare(
            queue: QueueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null);

        var props = channel.CreateBasicProperties();
        props.Persistent = true;

        foreach (var task in overdueTasks)
        {
            var message = JsonSerializer.Serialize(new { task.Id, task.Title });
            var body = Encoding.UTF8.GetBytes(message);
            channel.BasicPublish(exchange: "", routingKey: QueueName, basicProperties: props, body: body);
            _logger.LogInformation("Published reminder for task {Id}: {Title}", task.Id, task.Title);
        }
    }

    private ConnectionFactory BuildConnectionFactory() => new()
    {
        HostName = _config["RabbitMQ:Host"] ?? "localhost",
        Port = int.TryParse(_config["RabbitMQ:Port"], out var port) ? port : 5672,
        UserName = _config["RabbitMQ:Username"] ?? "guest",
        Password = _config["RabbitMQ:Password"] ?? "guest",
    };
}
