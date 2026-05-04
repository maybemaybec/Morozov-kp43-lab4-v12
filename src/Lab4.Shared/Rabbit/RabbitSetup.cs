using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace Lab4.Shared.Rabbit;

public interface IRabbitSetup
{
  void Ensure();
}

public sealed class RabbitSetup : IRabbitSetup
{
  private readonly IRabbitConnFactory _connFactory;
  private readonly RabbitTopology _topology;
  private readonly ILogger<RabbitSetup> _logger;

  public RabbitSetup(
    IRabbitConnFactory connFactory,
    IOptions<RabbitTopology> topology,
    ILogger<RabbitSetup> logger)
  {
    _connFactory = connFactory;
    _topology = topology.Value;
    _logger = logger;
  }

  public void Ensure()
  {
    using var connection = _connFactory.Create();
    using var channel = connection.CreateModel();

    DeclareExchange(channel, _topology.Task1Direct);
    DeclareExchange(channel, _topology.Task2Topic);

    foreach (var binding in _topology.Bindings)
    {
      channel.QueueDeclare(
        queue: binding.QueueName,
        durable: binding.QueueDurable,
        exclusive: binding.QueueExclusive,
        autoDelete: binding.QueueAutoDelete,
        arguments: null);

      channel.QueueBind(
        queue: binding.QueueName,
        exchange: binding.ExchangeName,
        routingKey: binding.RoutingKeyOrPattern);
    }

    _logger.LogInformation(
      "RabbitMQ setup done. Bindings: {BindingCount}.",
      _topology.Bindings.Count);
  }

  private static void DeclareExchange(IModel channel, ExchangeCfg exchange)
  {
    channel.ExchangeDeclare(
      exchange: exchange.Name,
      type: exchange.Type,
      durable: exchange.Durable,
      autoDelete: exchange.AutoDelete,
      arguments: null);
  }
}

