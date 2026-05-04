using System.Text;
using System.Text.Json;
using Lab4.Shared.Messaging;
using Lab4.Shared.Rabbit;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace Lab4.Api.Services;

public interface IPublisher
{
  MessageEnvelope SendTask1(string routingKey, string payload);
  MessageEnvelope SendTask2(string routingKey, string payload);
}

public sealed class Publisher : IPublisher
{
  private readonly IRabbitConnFactory _connFactory;
  private readonly RabbitTopology _topology;

  public Publisher(IRabbitConnFactory connFactory, IOptions<RabbitTopology> topology)
  {
    _connFactory = connFactory;
    _topology = topology.Value;
  }

  public MessageEnvelope SendTask1(string routingKey, string payload)
  {
    return Send(_topology.Task1Direct.Name, routingKey, payload);
  }

  public MessageEnvelope SendTask2(string routingKey, string payload)
  {
    return Send(_topology.Task2Topic.Name, routingKey, payload);
  }

  private MessageEnvelope Send(string exchangeName, string routingKey, string payload)
  {
    var message = new MessageEnvelope(
      Id: Guid.NewGuid(),
      CreatedAtUtc: DateTimeOffset.UtcNow,
      RoutingKey: routingKey,
      Payload: payload);

    using var connection = _connFactory.Create();
    using var channel = connection.CreateModel();

    var json = JsonSerializer.Serialize(message);
    var body = Encoding.UTF8.GetBytes(json);

    var props = channel.CreateBasicProperties();
    props.MessageId = message.Id.ToString();
    props.Timestamp = new AmqpTimestamp(message.CreatedAtUtc.ToUnixTimeSeconds());
    props.ContentType = "application/json";
    props.DeliveryMode = 2;

    channel.BasicPublish(
      exchange: exchangeName,
      routingKey: routingKey,
      basicProperties: props,
      body: body);

    return message;
  }
}

