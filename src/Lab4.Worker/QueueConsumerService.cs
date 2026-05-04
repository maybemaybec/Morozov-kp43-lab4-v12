using System.Text;
using System.Text.Json;
using Lab4.Shared.Messaging;
using Lab4.Shared.Rabbit;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Lab4.Worker;

public sealed class QueueConsumerService : BackgroundService
{
  private readonly IRabbitConnFactory _connFactory;
  private readonly IRabbitSetup _rabbitSetup;
  private readonly WorkerOptions _options;
  private readonly ILogger<QueueConsumerService> _logger;

  private IConnection? _connection;
  private IModel? _channel;

  public QueueConsumerService(
    IRabbitConnFactory connFactory,
    IRabbitSetup rabbitSetup,
    IOptions<WorkerOptions> options,
    ILogger<QueueConsumerService> logger)
  {
    _connFactory = connFactory;
    _rabbitSetup = rabbitSetup;
    _options = options.Value;
    _logger = logger;
  }

  public override Task StartAsync(CancellationToken cancellationToken)
  {
    _rabbitSetup.Ensure();

    _connection = _connFactory.Create();
    _channel = _connection.CreateModel();

    _channel.BasicQos(prefetchSize: 0, prefetchCount: 10, global: false);

    _logger.LogInformation("Worker started. Queue: {QueueName}", _options.QueueName);
    return base.StartAsync(cancellationToken);
  }

  protected override Task ExecuteAsync(CancellationToken stoppingToken)
  {
    if (_channel is null)
    {
      throw new InvalidOperationException("Channel was not initialized.");
    }

    var consumer = new AsyncEventingBasicConsumer(_channel);
    consumer.Received += async (_, ea) =>
    {
      try
      {
        var json = Encoding.UTF8.GetString(ea.Body.ToArray());
        var message = JsonSerializer.Deserialize<MessageEnvelope>(json);

        if (message is null)
        {
          _logger.LogWarning("Received invalid message (cannot deserialize). Raw: {Raw}", json);
          _channel.BasicAck(ea.DeliveryTag, multiple: false);
          return;
        }

        _logger.LogInformation(
          "Отримано повідомлення. Id={Id} CreatedAtUtc={CreatedAtUtc} RoutingKey={RoutingKey} Payload={Payload}",
          message.Id,
          message.CreatedAtUtc,
          message.RoutingKey,
          message.Payload);

        _channel.BasicAck(ea.DeliveryTag, multiple: false);
        await Task.CompletedTask;
      }
      catch (Exception ex)
      {
        _logger.LogError(ex, "Помилка обробки повідомлення. DeliveryTag={DeliveryTag}", ea.DeliveryTag);
        _channel.BasicNack(ea.DeliveryTag, multiple: false, requeue: true);
        await Task.CompletedTask;
      }
    };

    _channel.BasicConsume(queue: _options.QueueName, autoAck: false, consumer: consumer);

    return Task.Delay(Timeout.Infinite, stoppingToken);
  }

  public override Task StopAsync(CancellationToken cancellationToken)
  {
    try
    {
      _channel?.Close();
      _connection?.Close();
    }
    finally
    {
      _channel?.Dispose();
      _connection?.Dispose();
      _channel = null;
      _connection = null;
    }

    return base.StopAsync(cancellationToken);
  }
}

